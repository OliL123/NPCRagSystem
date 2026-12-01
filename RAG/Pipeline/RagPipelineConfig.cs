using NPCRAGSystem.Interfaces.Core;
using NPCRAGSystem.Interfaces.Retrieval;
using NPCRAGSystem.Interfaces.Classification;
using NPCRAGSystem.RAG.Retrieval;
using NPCRAGSystem.Interfaces.Core.NPC;
using NPCRAGSystem.Services;
using NPCRAGSystem.Configuration;

namespace NPCRAGSystem.RAG.Pipeline;

public class RagPipelineConfig
{
	public SystemConfig SystemConfig { get; init; } = new();
	public OutputConfig OutputConfig { get; init; } = new();
	public IEmbeddingService EmbeddingService { get; init; } = null!;
	public ILlmService Llm { get; init; } = null!;
	public IVectorLoreData LoreData { get; init; } = null!;
	public IComplexityClassifier ComplexityClassifier { get; init; } = null!;
	public ITopicClassifier TopicClassifier { get; init; } = null!;
	public IBM25Index Bm25 { get; init; } = null!;
	public IReranker Reranker { get; init; } = null!;
	public IChunkCompressor ChunkCompressor { get; init; } = null!;
	public IHyDEGenerator HyDE { get; init; } = null!;
	public IMMRSelector MMR { get; init; } = null!;
	public IEntityRegistry EntityRegistry { get; init; } = null!;
	public INpcRegistry NpcRegistry { get; init; } = null!;
	public INpcMemoryManager NpcMemoryManager { get; init; } = null!;
	public IConversationTracker ConversationTracker { get; init; } = null!;
	public IWorkingMemoryManager WorkingMemoryManager { get; init; } = null!;
	public IConversationMemoryCreator ConversationMemoryCreator { get; init; } = null!;
	public IEpisodicMemoryCreator EpisodicMemoryCreator { get; init; } = null!;
	public IMemoryConsolidator MemoryConsolidator { get; init; } = null!;
	public IGameState GameState { get; init; } = null!;
	public ILocationRegistry LocationRegistry { get; init; } = null!;
	public IScarTissueCompressor ScarTissueCompressor { get; init; } = null!;
	public ISelfCritiqueService SelfCritiqueService { get; init; } = null!;
	public IPlayerState? PlayerState { get; init; }
	public ClaimDetector? ClaimDetector { get; init; }
	public int TopNumChunk { get; init; } = 5;

	// Optional fine-tuning data capture. PrimaryModelName labels each logged turn with
	// the model that generated it.
	public TrainingDataLogger? TrainingLogger { get; init; }
	public string PrimaryModelName { get; init; } = "model";

	// Knowledge gate: allowed tags, and shared knowledge (district cards, the case).
	public NPCRAGSystem.Knowledge.KnowledgeTagRegistry KnowledgeTags { get; init; } =
		NPCRAGSystem.Knowledge.KnowledgeTagRegistry.Empty;
	public NPCRAGSystem.Knowledge.KnowledgeStore KnowledgeStore { get; init; } =
		NPCRAGSystem.Knowledge.KnowledgeStore.Empty;
	// Who could know each lore file; retrieval only searches files the speaker is in scope for.
	public NPCRAGSystem.Knowledge.LoreManifest LoreManifest { get; init; } =
		NPCRAGSystem.Knowledge.LoreManifest.Empty;

	// Relation words and example questions for deciding who comes into the prompt (people_topics.json).
	public NPCRAGSystem.Knowledge.PeopleTopics PeopleTopics { get; init; } =
		NPCRAGSystem.Knowledge.PeopleTopics.Empty;

	// Where the player sees the game: the console by default.
	public NPCRAGSystem.Game.IO.IGameView View { get; init; } = NPCRAGSystem.Game.IO.ConsoleGameView.Instance;

	// How trust is earned and lost, and how far lies shake what NPCs know (Data/World/trust.json).
	public TrustRules TrustRules { get; init; } = TrustRules.Default;
	// Lore file names on disk, so the validator can flag manifest entries for missing files.
	public IReadOnlyCollection<string> LoreFiles { get; init; } = Array.Empty<string>();
}