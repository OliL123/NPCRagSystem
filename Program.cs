using NPCRAGSystem.Ingestion;
using NPCRAGSystem.Domain;
using NPCRAGSystem.Services;
using NPCRAGSystem.RAG.Retrieval;
using NPCRAGSystem.RAG.Classification;
using NPCRAGSystem.RAG.Pipeline;
using NPCRAGSystem.State.Managers;
using NPCRAGSystem.State.Repositories;
using NPCRAGSystem;
using NPCRAGSystem.Configuration;
using NPCRAGSystem.Game;
using NPCRAGSystem.Interfaces.Core;

// ── Config ────────────────────────────────────────────────────────────────────
// Where Ollama runs. Default: this machine. A tester can point the game at a host PC instead
// (e.g. over Tailscale): the "--ollama <url>" launch arg, else NPCRAG_OLLAMA_URL, else
// "ollama_url" in Data/settings.json.
var settingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "settings.json");
var OLLAMA_URL = NPCRAGSystem.Configuration.ModelEndpoint.Resolve(args, settingsPath);
if (OLLAMA_URL != NPCRAGSystem.Configuration.ModelEndpoint.Default)
    Console.WriteLine($"Model server: {OLLAMA_URL}");
const string EMBEDDING_MODEL = "nomic-embed-text";
const string CHAT_MODEL = "llama3.1:8b";

var lorePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Lore");
// Data/ splits by purpose: World = live-loaded authored world (npcs, locations, accents,
// entities); Classifier = the complexity-classifier example set; SaveTemplate = the pristine
// starting state copied into a fresh save slot.
var worldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "World");
var classifierPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Classifier");
var saveTemplatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "SaveTemplate");

// Regional speech registers — referenced by NpcState.Accent, injected by PersonaBuilder.
NPCRAGSystem.Utils.AccentRegistry.Load(Path.Combine(worldPath, "accents.json"));

// The front end. Everything the player sees or types goes through this: the console, or with
// "--serve [port]" a front end in another process (Unity) connected over a local socket
// (docs/design/engine_protocol.md). Port 0 or none picks a free port; it's printed on stdout.
NPCRAGSystem.Game.IO.IGameView view = NPCRAGSystem.Game.IO.ConsoleGameView.Instance;
NPCRAGSystem.Game.IO.NetworkGameView? netView = null;
var serveAt = Array.FindIndex(args, a => a.Equals("--serve", StringComparison.OrdinalIgnoreCase));
if (serveAt >= 0)
{
    var port = serveAt + 1 < args.Length && int.TryParse(args[serveAt + 1], out var p) ? p : 0;
    netView = await NPCRAGSystem.Game.IO.NetworkGameView.ListenAsync(port,
        actual => Console.WriteLine($"[serve] listening on 127.0.0.1:{actual}"));
    Console.WriteLine("[serve] front end connected.");
    view = netView;
}
NPCRAGSystem.Utils.ConsoleEx.View = view;

var systemConfig = new SystemConfig();
var outputConfig = new OutputConfig();

// Developer mode — unlocks the wm/debug/advance/compare commands. Off for normal players;
// flip it with the "--dev" launch arg or NPCRAG_DEV=1 for testing / shared builds.
if (args.Contains("--dev", StringComparer.OrdinalIgnoreCase)
    || Environment.GetEnvironmentVariable("NPCRAG_DEV") == "1")
{
    systemConfig.DevMode = true;    // unlock the dev command set
    systemConfig.SkipIntro = true;  // skip the intro for fast iteration
}

// ── Startup ───────────────────────────────────────────────────────────────────
// Render em-dashes / smart quotes (in authored prose and model output) correctly,
// instead of the console best-fitting them to '-' or '?'.
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== NPC RAG System ===\n");

var http = new HttpClient { Timeout = TimeSpan.FromSeconds(600) };
// Headless (serving), nobody can answer the picker, so the model must be known up front.
var forcedModel = NPCRAGSystem.Configuration.ModelEndpoint.ForcedModel(args, settingsPath)
    ?? (netView != null && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("NPCRAG_MODEL")) ? "hermes-npc:latest" : null);
var (selectedModel, critiqueModel, compareModels) = await ModelPicker.PickAsync(http, OLLAMA_URL, CHAT_MODEL, systemConfig, forcedModel);

// ── Save slot ───────────────────────────────────────────────────────────────────
// Data/SaveTemplate + Data/World hold the pristine authored starting state; the live game
// lives in Data/Saves/auto, seeded from them. Continuing keeps an in-progress game across rebuilds.
var saveDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Saves", "auto");
var continueGame = false;
if (SaveSlot.Exists(saveDir))
{
    view.Write("Continue saved game? [Y/n] ");
    var answer = view.ReadLine()?.Trim().ToLowerInvariant();
    continueGame = string.IsNullOrEmpty(answer) || answer is "y" or "yes";
}
if (!continueGame)
{
    SaveSlot.Reset(worldPath, saveTemplatePath, saveDir);
    view.Line("New game started.\n");
}
else
{
    view.Line("Continuing saved game.\n");
}

var npcsDir = Path.Combine(saveDir, "npcs");

RagPipeline? pipeline = null;
NpcRegistry? npcRegistry = null;
NpcMemoryManager? npcMemoryManager = null;
ConversationTracker? conversationTracker = null;
WorkingMemoryManager? workingMemoryManager = null;
GameStateManager? gameStateManager = null;
LocationRegistry? locationRegistry = null;
EpisodicMemoryCreator? episodicCreator = null;
MemoryConsolidator? memoryConsolidator = null;
PlayerStateManager? playerStateManager = null;
GossipService? gossipService = null;
List<(string name, ILlmService llm)> compareLlms = new();

try
{
    // ── Services & Data Loading ───────────────────────────────────────────────
    var embeddingService = new OllamaEmbeddingService(http, EMBEDDING_MODEL, OLLAMA_URL);

    var entityRegistry = await EntityRegistry.LoadAsync(
        Path.Combine(worldPath, "entities.json"));

    // NPC state, game state, player state and queued gossip live in the save slot.
    // Authored world content (locations, accents, entities) lives in Data/World; the
    // classifier example set in Data/Classifier.
    npcRegistry = await NpcRegistry.LoadAsync(npcsDir);

    var trustRules = await NPCRAGSystem.Configuration.TrustRules.LoadAsync(Path.Combine(worldPath, "trust.json"));
    npcMemoryManager = new NpcMemoryManager(npcRegistry) { DoubtFadePerDay = trustRules.Gaslighting.FadePerDay };
    conversationTracker = new ConversationTracker(npcRegistry, systemConfig.ConversationHistoryWindow);
    workingMemoryManager = new WorkingMemoryManager(npcRegistry, systemConfig.LogMemory);

    var gameStatePath = Path.Combine(saveDir, "game_state.json");
    gameStateManager = await GameStateManager.LoadAsync(gameStatePath, npcMemoryManager);

    var locationsPath = Path.Combine(worldPath, "locations.json");
    locationRegistry = await LocationRegistry.LoadAsync(locationsPath, npcRegistry);

    var playerStatePath = Path.Combine(saveDir, "player_state.json");
    playerStateManager = await PlayerStateManager.LoadAsync(playerStatePath);

    var debugPath = Path.Combine(saveDir, "debug_npc.json");
    if (File.Exists(debugPath))
        await npcRegistry.MergeAsync(debugPath);

    // Knowledge gate: allowed tags and shared knowledge (district cards, the case).
    var knowledgeTags = await NPCRAGSystem.Knowledge.KnowledgeTagRegistry.LoadAsync(
        Path.Combine(worldPath, "knowledge_tags.json"));
    var knowledgeStore = await NPCRAGSystem.Knowledge.KnowledgeStore.LoadAsync(worldPath);
    var loreManifest = await NPCRAGSystem.Knowledge.LoreManifest.LoadAsync(lorePath);

    var pendingGossipStore = await PendingGossipStore.LoadAsync(
        Path.Combine(saveDir, "pending_gossip.json"));

    var complexityClassifier = await ComplexityClassifier.CreateAsync(
        embeddingService,
        Path.Combine(classifierPath, "examples.json"));

    // ── Pipeline Services ─────────────────────────────────────────────────────
    var sampling = new LlmSamplingOptions(
        systemConfig.Temperature, systemConfig.TopP, systemConfig.RepeatPenalty, systemConfig.RepeatLastN);

    // Captures dialogue turns to JSONL for fine-tuning (tag them in-game with 'tag …').
    // Deliberately OUTSIDE the save slot: starting a New Game runs SaveSlot.Reset, which
    // Directory.Delete's the whole save dir — that would wipe collected training data. Keeping
    // it under Data/training (persistent across games and rebuilds) decouples the two. Archive
    // to ml/finetune/logs when a batch is done.
    var trainingLogger = systemConfig.LogTrainingData
        ? new TrainingDataLogger(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "training", "training_log.jsonl"))
        : null;

    var ctx = systemConfig.ContextLength;
    var maxReply = systemConfig.MaxReplyTokens;
    var llm = new OllamaLlmService(http, selectedModel, OLLAMA_URL, sampling, ctx, maxReply);
    compareLlms = compareModels
        .Select(m => (name: m, llm: (ILlmService)new OllamaLlmService(http, m, OLLAMA_URL, sampling, ctx, maxReply)))
        .ToList();
    var critiqueLlm = critiqueModel != null
        ? new OllamaLlmService(http, critiqueModel, OLLAMA_URL, sampling, ctx, maxReply)
        : llm;

    // Bookkeeping calls (memory, gossip, claim detection, HyDE) — the dialogue model unless a
    // separate utility model is configured. Their JSON is schema-enforced either way.
    ILlmService utilityLlm = string.IsNullOrWhiteSpace(systemConfig.UtilityModel)
        ? llm
        : new OllamaLlmService(http, systemConfig.UtilityModel, OLLAMA_URL, sampling, ctx, maxReply);
    var loreData = new InMemoryLoreData();
    var topicClassifier = new TopicClassifier(entityRegistry);
    var bm25 = new BM25Index();
    // LLM-judge reranker — uses the smaller critique model when one was selected.
    // Disabled by default via SystemConfig.UseReranker.
    var crossEncoder = new LlmRerankerService(critiqueLlm);
    var reranker = new Reranker(crossEncoder, bm25);
    var chunkCompressor = new ChunkCompressor(bm25);
    var hyde = new HyDEGenerator(utilityLlm, embeddingService);
    var mmr = new MMRSelector();
    var conversationMemory = new ConversationMemoryCreator(utilityLlm);
    episodicCreator = new EpisodicMemoryCreator(utilityLlm);
    memoryConsolidator = new MemoryConsolidator(utilityLlm);
    var scarTissueCompressor = new ScarTissueCompressor(utilityLlm);
    var selfCritiqueService = new SelfCritiqueService(critiqueLlm);
    gossipService = new GossipService(utilityLlm, npcRegistry, npcMemoryManager, locationRegistry, pendingGossipStore);

    // Time passing: moods drift back to normal, and word that has travelled far enough arrives.
    gossipService.Rules = await NPCRAGSystem.Configuration.GossipRules.LoadAsync(Path.Combine(worldPath, "gossip.json"));
    var moodRules = await NPCRAGSystem.Configuration.MoodRules.LoadAsync(Path.Combine(worldPath, "moods.json"));
    var timeGossip = gossipService; var timeNpcs = npcRegistry; var timeState = gameStateManager;
    gameStateManager.OnTimePassed = async (minutes, dayChanged) =>
    {
        MoodSettler.Settle(timeNpcs.GetAllNpcs(), minutes, moodRules);
        if (dayChanged) await timeGossip.DeliverDueAsync(timeState.CurrentDay, systemConfig.LogGossip);
    };
    await gossipService.DeliverDueAsync(gameStateManager.CurrentDay, systemConfig.LogGossip);
    var claimDetector = new ClaimDetector(utilityLlm);

    // ── Ingestion ─────────────────────────────────────────────────────────────
    Console.WriteLine("Loading documents...");

    var loader = new DocumentLoader();
    var chunker = new TextChunker();
    var allChunks = new List<DocumentChunk>();

    var cachePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Cache", "embedding_cache.json");
    Directory.CreateDirectory(Path.GetDirectoryName(cachePath)!);
    // Cache key includes a task-prefix version so the switch to search_document/search_query
    // prefixes invalidates any pre-existing cache and forces a one-time re-embed.
    var embeddingCacheKey = $"{EMBEDDING_MODEL}+taskprefix-v1";
    var cached = await ChunkEmbeddingCache.TryLoadAsync(cachePath, lorePath, embeddingCacheKey);

    // Everything is embedded and cached; excluded files are only left out of the search indexes,
    // so un-excluding one needs no re-embed.
    bool Searchable(DocumentChunk c) => !systemConfig.ExcludedLoreFiles.Contains(c.SourceTxtFile);

    if (cached != null)
    {
        allChunks = cached;

        foreach (var chunk in allChunks.Where(Searchable))
        {
            loreData.Add(chunk);
            bm25.IndexChunk(chunk);
        }

        bm25.Build();
        Console.WriteLine($"Ready. {loreData.Count} chunks loaded from cache" +
            (loreData.Count < allChunks.Count ? $" ({allChunks.Count - loreData.Count} excluded)" : "") + ".\n");
    }
    else
    {
        var documents = loader.LoadFromDirectory(lorePath, systemConfig.StripMarkdown);

        foreach (var (fileName, content) in documents)
        {
            var textChunks = chunker.Chunk(content);
            for (int i = 0; i < textChunks.Count; i++)
            {
                allChunks.Add(new DocumentChunk
                {
                    ID = $"{fileName}_{i}",
                    SourceTxtFile = fileName,
                    ChunkContent = textChunks[i],
                    ChunkIndex = i
                });
            }
        }

        Console.WriteLine($"\nEmbedding {allChunks.Count} chunks...");

        for (int i = 0; i < allChunks.Count; i++)
        {
            allChunks[i].Tags = entityRegistry.GetTopicsForText(allChunks[i].ChunkContent);
            var contextualised = $"Document: {allChunks[i].SourceTxtFile}\n\n{allChunks[i].ChunkContent}";
            allChunks[i].Embedding = await embeddingService.GetEmbeddingAsync(contextualised, isDocument: true);
            if (Searchable(allChunks[i]))
            {
                loreData.Add(allChunks[i]);
                bm25.IndexChunk(allChunks[i]);
            }
            Console.Write(i % 10 == 9 ? $" {i + 1}\n" : ".");
        }

        bm25.Build();
        Console.WriteLine($"\n\nReady. {loreData.Count} chunks indexed.\n");

        await ChunkEmbeddingCache.SaveAsync(allChunks, cachePath, lorePath, embeddingCacheKey);
    }

    // ── Pipeline Construction ─────────────────────────────────────────────────
    pipeline = new RagPipeline(new RagPipelineConfig
    {
        EmbeddingService = embeddingService,
        Llm = llm,
        LoreData = loreData,
        ComplexityClassifier = complexityClassifier,
        TopicClassifier = topicClassifier,
        Bm25 = bm25,
        Reranker = reranker,
        ChunkCompressor = chunkCompressor,
        HyDE = hyde,
        MMR = mmr,
        EntityRegistry = entityRegistry,
        NpcRegistry = npcRegistry,
        NpcMemoryManager = npcMemoryManager,
        ConversationTracker = conversationTracker,
        WorkingMemoryManager = workingMemoryManager,
        ConversationMemoryCreator = conversationMemory,
        EpisodicMemoryCreator = episodicCreator,
        MemoryConsolidator = memoryConsolidator,
        GameState = gameStateManager,
        LocationRegistry = locationRegistry,
        ScarTissueCompressor = scarTissueCompressor,
        SelfCritiqueService = selfCritiqueService,
        PlayerState = playerStateManager,
        ClaimDetector = claimDetector,
        SystemConfig = systemConfig,
        OutputConfig = outputConfig,
        TrainingLogger = trainingLogger,
        PrimaryModelName = selectedModel,
        KnowledgeTags = knowledgeTags,
        KnowledgeStore = knowledgeStore,
        LoreManifest = loreManifest,
        PeopleTopics = await NPCRAGSystem.Knowledge.PeopleTopics.LoadAsync(Path.Combine(classifierPath, "people_topics.json")),
        View = view,
        TrustRules = trustRules,
        LoreFiles = Directory.GetFiles(lorePath, "*.txt", SearchOption.AllDirectories).Select(Path.GetFileName).ToList()!
    });

    // Dev builds check the authored world on every start, so a broken tag or an unreachable
    // clue shows up immediately instead of as a witness who silently knows nothing.
    if (systemConfig.DevMode)
        NPCRAGSystem.Knowledge.KnowledgeValidator.Print(pipeline.ValidateKnowledge(), includeWarnings: false);
}
catch (HttpRequestException)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\nCould not reach Ollama.");
    Console.WriteLine("Make sure Ollama is running: ollama serve");
    Console.ResetColor();
    Console.WriteLine("\nPress any key to exit.");
    Console.ReadKey();
    return;
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\nStartup failed: {ex.Message}");
    Console.ResetColor();
    if (netView != null)
    {
        // Headless: tell the front end and exit; nobody can press a key here.
        netView.Line(NPCRAGSystem.Game.IO.Style.Error, $"Startup failed: {ex.Message}");
        netView.Bye();
        netView.Dispose();
        return;
    }
    Console.WriteLine("\nPress any key to exit.");
    Console.ReadKey();
    return;
}

// ── Main loop ─────────────────────────────────────────────────────────────────
await new GameLoop(
    pipeline!,
    npcRegistry!,
    npcMemoryManager!,
    conversationTracker!,
    workingMemoryManager!,
    gameStateManager!,
    locationRegistry!,
    episodicCreator!,
    memoryConsolidator!,
    playerStateManager!,
    systemConfig,
    gossipService!,
    primaryModelName: selectedModel,
    compareLlms: compareLlms,
    view: view
).RunAsync();

// Tell a connected front end the game is over, then hang up.
if (netView != null)
{
    netView.Bye();
    netView.Dispose();
}
