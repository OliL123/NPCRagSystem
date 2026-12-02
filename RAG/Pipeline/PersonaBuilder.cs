using System.Text;
using NPCRAGSystem.RAG.Retrieval;
using NPCRAGSystem.Configuration;
using NPCRAGSystem.Domain;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.Utils;

namespace NPCRAGSystem.RAG.Pipeline;

public static class PersonaBuilder
{
	// Caps on how many player-derived memories of each kind get injected once relevance
	// ranking is active — keeps prompts focused and bounded as memory accumulates.
	private const int OrphanCap   = 6;
	private const int EpisodicCap = 3;
	private const int SuspectCap  = 3;

	// Player-memory fidelity bands: above Clear it's stated plainly, between Faint and Clear
	// it's offered as a hazy recollection, at or below Faint it's left out (scar-tissue
	// compression gathers those up).
	private const float ClearMemoryFloor = 0.5f;
	private const float FaintMemoryFloor = 0.3f;

	// ── Relative-time phrasing ───────────────────────────────────────────────
	// A memory authored with a {when}/{When} token gets the literal recency filled in
	// at render time from the game clock, so "last night" becomes "three nights ago" as
	// days pass instead of going stale. Anchor: a pre-game seed is treated as the night
	// before the game began (day 1 → "last night"); a dated (day-N) memory counts from
	// its own day. {When} is capitalised for sentence starts.
	private static string ExpandRecency(string content, string timestamp, WorldContext? world)
	{
		if (content.IndexOf("{when}", StringComparison.Ordinal) < 0
			&& content.IndexOf("{When}", StringComparison.Ordinal) < 0)
			return content;

		int nightsAgo;
		if (world == null)
			nightsAgo = 1;
		else if (timestamp == "pre-game")
			nightsAgo = world.GameDay;
		else if (int.TryParse(timestamp.Replace("day-", ""), out var eventDay))
			nightsAgo = world.GameDay - eventDay;
		else
			nightsAgo = 1;

		var phrase = NightsAgoPhrase(nightsAgo);
		return content
			.Replace("{When}", char.ToUpperInvariant(phrase[0]) + phrase[1..], StringComparison.Ordinal)
			.Replace("{when}", phrase, StringComparison.Ordinal);
	}

	private static string NightsAgoPhrase(int nightsAgo) => nightsAgo switch
	{
		<= 1            => "last night",
		2               => "two nights ago",
		3               => "three nights ago",
		4               => "four nights ago",
		5               => "five nights ago",
		6               => "six nights ago",
		>= 7 and <= 10  => "about a week ago",
		>= 11 and <= 20 => "a couple of weeks ago",
		_               => "a while back",
	};

	// ── Entry point ─────────────────────────────────────────────────────────

	// queryEmbedding + memoryEmbeddings enable relevance ranking of player-derived
	// memories against the current query. When omitted (e.g. silence/name-reveal), the
	// previous fidelity-only behaviour applies.
	public static string Build(
		NpcState npc,
		string? playerName = null,
		WorldContext? world = null,
		float[]? queryEmbedding = null,
		IReadOnlyDictionary<string, float[]>? memoryEmbeddings = null,
		Action<string>? log = null,
		string? playerAppearance = null,
		GateResult? knowledge = null,
		string? standing = null)
	{
		// Rank a memory list by relevance to the query and keep the top `cap`. Falls back
		// to the original list (order preserved) when no embeddings are available. Generic
		// over the memory type — `idOf` pulls the embedding-cache key from each item.
		List<T> RankCap<T>(List<T> mems, int cap, string label, Func<T, string> idOf)
		{
			if (queryEmbedding == null || memoryEmbeddings == null || mems.Count <= cap)
				return mems;
			var ranked = mems
				.OrderByDescending(m => memoryEmbeddings.TryGetValue(idOf(m), out var e)
					? VectorMath.CosineSimilarity(queryEmbedding, e) : -1f)
				.Take(cap)
				.ToList();
			log?.Invoke($"[memory] relevance-ranked {label}: {mems.Count} → {ranked.Count}");
			return ranked;
		}

		// TODO: Handle IsDetained, TrustCap, TraumaFloorFear when game engine integration begins
		// IsDetained — completely different persona, NPC held at DetainedLocation by DetainingFaction
		// TrustCap — trust never exceeds this after trauma
		// TraumaFloorFear — fear never drops below this after trauma
		var persona = new StringBuilder();
		persona.Append(npc.PersonaBase);

		// Voice — regional speech register (from accents.json) + any per-character quirk.
		var voice = AccentRegistry.GetVoice(npc.Accent);
		if (!string.IsNullOrWhiteSpace(voice) || !string.IsNullOrWhiteSpace(npc.SpeechQuirk))
		{
			persona.Append("\n\n");
			if (!string.IsNullOrWhiteSpace(voice)) persona.Append($"You speak in {voice}");
			if (!string.IsNullOrWhiteSpace(npc.SpeechQuirk)) persona.Append($" {npc.SpeechQuirk}");
		}

		if (world != null)
		{
			persona.Append(
				$"\n\nCurrent moment: It is {world.TimeLabel} ({world.Hour:D2}:{world.Minute:D2})" +
				$" on {world.DayOfWeek}, {world.Season}." +
				$" The weather: {world.Weather}." +
				(string.IsNullOrWhiteSpace(world.LocationName) ? "" : $" You are at {world.LocationName}.") +
				$" Be aware of this — it may affect what you are thinking about, what you mention naturally in passing, or how you feel about the day.");
		}

		// Transient emotional/physical/relationship state is no longer baked into the
		// persona body. It is built separately by BuildCurrentState and appended at the
		// END of the system prompt, where it lands with far more force on smaller models
		// than when buried mid-persona behind the formatting rules and memory dumps.

		// Passions — topics this NPC becomes noticeably more animated about
		if (npc.Passions.Count > 0)
		{
			persona.Append($" You become noticeably more animated and expansive when talking about: " +
						   $"{string.Join(", ", npc.Passions)}.");
		}

		// ── Authored knowledge, through the knowledge gate ──
		// What the NPC knows about their world and life arrives already decided by KnowledgeGate:
		// known, held back, or doubted. Anything the gate hid isn't here, so the model can't leak it.
		var gate = knowledge ?? DefaultGate(npc);
		if (!string.IsNullOrWhiteSpace(gate.People))
			// The header asks for context with names: "Dunmar's there too" means nothing to a stranger.
			persona.Append("\n\n[PEOPLE IN YOUR LIFE. When you mention one of them to someone who doesn't know them, " +
				"say who they are to you (\"my brother Dunmar\", not just \"Dunmar\").]\n").Append(gate.People.TrimEnd());
		AppendKnowledge(persona, gate, world, standing);

		// Mid-fidelity memories (0.3–0.5) used to be included by a random roll each turn, so a fact
		// could be known on one line and gone the next. Now they're always included (relevance
		// ranking still caps the count) and rendered as vague recollections below — a fading
		// memory blurs instead of flickering.
		var orphanMemories = RankCap(npc.OrphanMemories
			.Where(m => m.Fidelity > FaintMemoryFloor)
			.ToList(), OrphanCap, "orphan", m => m.Id);

		var episodicMemories = RankCap(npc.EpisodicMemories
			.Where(m => m.Fidelity > 0.4f)
			.ToList(), EpisodicCap, "episodic", m => m.Id);

		var suspectMemories = RankCap(npc.SuspectMemories.ToList(), SuspectCap, "suspect", m => m.Id);

		if (orphanMemories.Count > 0)
		{
			// Split by nature so the LLM gets appropriate epistemic framing
			var accusations  = orphanMemories.Where(m => m.Nature == MemoryNature.Accusation).ToList();
			var jokes        = orphanMemories.Where(m => m.Nature == MemoryNature.Joke).ToList();
			var claims       = orphanMemories.Where(m => m.Nature == MemoryNature.Claim).ToList();
			var rumours      = orphanMemories.Where(m => m.Nature == MemoryNature.Rumour).ToList();
			var other        = orphanMemories.Where(m => m.Nature != MemoryNature.Accusation
			                                          && m.Nature != MemoryNature.Joke
			                                          && m.Nature != MemoryNature.Claim
			                                          && m.Nature != MemoryNature.Rumour).ToList();
			var clear = other.Where(m => m.Fidelity > ClearMemoryFloor).ToList();
			var faint = other.Where(m => m.Fidelity <= ClearMemoryFloor).ToList();

			if (clear.Count > 0)
			{
				persona.Append("\n\nThings you remember about this particular traveller:\n");
				foreach (var m in clear)
					persona.Append($"- {m.Content}\n");
			}

			if (faint.Count > 0)
			{
				persona.Append("\n\nThings you only vaguely remember about this traveller — the details have gone hazy, so don't state them with confidence:\n");
				foreach (var m in faint)
					persona.Append($"- {m.Content}\n");
			}

			// Hearsay — never presented as first-hand. Without this an NPC who had never met the
			// traveller would talk as if they had.
			if (rumours.Count > 0)
			{
				persona.Append("\n\nThings you've heard about this traveller from other people — hearsay, not something you saw yourself. If it comes up, say who told you:\n");
				foreach (var m in rumours)
					persona.Append(string.IsNullOrWhiteSpace(m.Source)
						? $"- Someone said: {m.Content}\n"
						: $"- {m.Source} told you: {m.Content}\n");
			}

			if (claims.Count > 0)
			{
				persona.Append("\n\nThings this traveller has told you — though you're not entirely certain how true they are:\n");
				foreach (var m in claims)
					persona.Append($"- {m.Content}\n");
			}

			if (jokes.Count > 0)
			{
				persona.Append("\n\nThings this traveller said that were clearly not serious — bravado or humour:\n");
				foreach (var m in jokes)
					persona.Append($"- {m.Content}\n");
			}

			if (accusations.Count > 0)
			{
				persona.Append("\n\nThings this traveller has accused you of:\n");
				foreach (var m in accusations)
					persona.Append($"- {m.Content}\n");
			}
		}

		if (episodicMemories.Count > 0)
		{
			persona.Append("\n\nThings you remember about past encounters with this traveller:\n");
			foreach (var memory in episodicMemories)
				persona.Append($"- {memory.Content}\n");
		}

		if (suspectMemories.Count > 0)
		{
			persona.Append("\n\nThings this traveller has said that you find hard to believe:\n");
			foreach (var memory in suspectMemories)
				persona.Append($"- {memory.Content}\n");
		}

		// Player name — injected as a known fact so the NPC uses it naturally
		if (!string.IsNullOrEmpty(playerName))
		{
			persona.Append($"\n\nThe traveller's name is {playerName}. Use it occasionally but not obsessively.");
		}

		// Player appearance — what the NPC can physically see. Grounds appearance
		// reactions so they aren't confabulated, and bounds them to what's given.
		if (!string.IsNullOrEmpty(playerAppearance))
		{
			persona.Append($"\n\nOn sight you can see {playerAppearance}. You may react to how they look, but only within that; do not invent further details of their appearance.");
		}

		// The behaviour rules that used to be appended here for every NPC (non-sequiturs, first
		// person, permission to stay quiet) now live in RagPipeline's situational rule set, included
		// only when they apply — see BuildRules.
		return persona.ToString();
	}

	// ── Knowledge blocks ─────────────────────────────────────────────────────
	// Renders the gate's verdict. The "not listed" rule is always present: it's what turns "don't
	// invent" into something checkable, because there's now a real list for "not listed" to mean.
	private static void AppendKnowledge(StringBuilder persona, GateResult gate, WorldContext? world, string? standing)
	{
		string Line(NpcMemory m)
		{
			var text = ExpandRecency(m.Content, m.Timestamp, world);
			return m.Nature == MemoryNature.Rumour ? $"- Word going round (not something you've seen yourself): {text}" : $"- {text}";
		}

		var known = gate.Known.Where(m => m.Fidelity > 0.5f).ToList();
		if (known.Count > 0)
		{
			persona.Append("\n\n[WHAT YOU KNOW]\n");
			foreach (var m in known)
			{
				// A clue the player is asking about, which the NPC is willing to share: say so plainly,
				// or small models hedge it away.
				if (gate.Reveals.Contains(m))
					persona.Append("- (They're asking about this, and you'll tell them:) ")
						.Append(ExpandRecency(m.Content, m.Timestamp, world)).Append('\n');
				else
					persona.Append(Line(m)).Append('\n');
			}
		}

		// Half-knowledge: one level short in a subject. The gist if one was written, else the full text.
		if (gate.Hazy.Count > 0)
		{
			persona.Append("\n\n[WHAT YOU ONLY HALF-KNOW. You've picked these up somewhere but don't properly " +
				"understand them. Give the gist at most, say you're not sure, and don't add detail.]\n");
			foreach (var m in gate.Hazy)
				persona.Append("- ").Append(ExpandRecency(m.Gist ?? m.Content, m.Timestamp, world)).Append('\n');
		}

		persona.Append("\nIf you're asked about something that isn't covered here and isn't ordinary for someone " +
			"like you, you don't know it. Say so in your own way, as the person you are. Never make up names, " +
			"places, dates or events.");
		if (!string.IsNullOrWhiteSpace(standing))
			persona.Append($" {standing}");

		if (gate.Guarded.Count > 0)
		{
			// With loose lips the mood block says "your discretion is slipping"; the header used to
			// contradict it with "don't hint at the details". Now the two agree.
			persona.Append(gate.LooseLips
				? "\n\n[WHAT YOU'RE HOLDING BACK. You'd rather not say these, but your guard is slipping and " +
				  "part of one might come out before you can stop it.]\n"
				: "\n\n[WHAT YOU'RE HOLDING BACK. You won't go into these with this person yet. If one comes " +
				  "up, don't deny it or say anything that isn't true: admit how things are in a few plain " +
				  "words and leave the details out.]\n");
			foreach (var m in gate.Guarded) persona.Append(Line(m)).Append('\n');
		}

		// Hidden by trust, with an authored cover: the deflection is given, so the model has
		// something true to the character to say instead of inventing details.
		if (gate.Covers.Count > 0)
		{
			persona.Append("\n\n[IF THESE COME UP. There are things you won't tell this person. If one comes up, " +
				"this is what you say instead, in your own words, and no more.]\n");
			foreach (var m in gate.Covers) persona.Append("- ").Append(m.Cover!.Trim()).Append('\n');
		}

		if (gate.Doubted.Count > 0)
		{
			persona.Append("\n\n[WHAT YOU'RE NO LONGER SURE OF. You believed these, but the traveller has you " +
				"second-guessing them.]\n");
			foreach (var m in gate.Doubted) persona.Append(Line(m)).Append('\n');
		}
	}

	// Used when the caller didn't run the gate (no query, no player flags): the NPC's own
	// always-on memories only, judged on current trust and mood. Anything needing a flag stays hidden.
	public static GateResult DefaultGate(NpcState npc, DialogueTuning? tuning = null)
	{
		var t = tuning ?? DialogueTuning.Default;
		return KnowledgeGate.Run(
			new GateContext(npc, new HashSet<string>(), npc.PlayerRelationship.TrustPlayer, LooseLips(npc, t),
				t.GuardedNearMargin, t.DoubtThreshold),
			Array.Empty<NpcMemory>(),
			_ => null);
	}

	// Heightened states loosen the tongue (DialogueTuning.LooseLipsAt). A feeling only counts when it's
	// high AND above this NPC's own normal: Keld's everyday anxiety is 0.7, and judging raw values left
	// him (and five others) permanently loose-lipped, so his guarded memories showed to any stranger.
	// Drink has no "normal" and counts on its level alone.
	public static bool LooseLips(NpcState npc, DialogueTuning? tuning = null)
	{
		var t = tuning ?? DialogueTuning.Default;
		var e = npc.EmotionalState;
		var b = npc.BaselineEmotionalState;
		bool Heightened(float now, float normal) => now >= t.LooseLipsAt && now - normal >= t.LooseLipsAboveNormal;
		return npc.PhysicalState.Intoxication >= t.LooseLipsAt
			|| Heightened(e.Anger, b?.Anger ?? 0f) || Heightened(e.Anxiety, b?.Anxiety ?? 0f)
			|| Heightened(e.Fear, b?.Fear ?? 0f) || Heightened(e.Grief, b?.Grief ?? 0f);
	}

	// The one rule every prompt needs, for the short special-case prompts (opener, silence, name
	// reveal) that don't get the full situational rule set.
	public const string CoreVoice = "Speak only as yourself, in the first person. " + OutsideWorldRule;

	// Merges the old "AIs mean nothing to you" line and the separate nonsense rule into one.
	public const string OutsideWorldRule =
		"Anything from outside your world (AIs, games and the like), or that makes no sense here, you treat as nonsense and carry on.";

	// True when the NPC has nothing on record about the player at all.
	public static bool HasNeverMetPlayer(NpcState npc) =>
		npc.OrphanMemories.Count == 0 && npc.EpisodicMemories.Count == 0 && npc.SuspectMemories.Count == 0;

	// ── Current-state block ──────────────────────────────────────────────────
	// The NPC's transient emotional / physical / relationship state, rendered as an
	// emphatic, clearly-labelled block meant to be placed at the END of the system
	// prompt. Recency + a strong header make small models actually act on it, instead
	// of letting it wash out in the middle of a long persona. Returns "" when the NPC
	// is at a flat baseline with nothing worth saying.
	public static string BuildCurrentState(NpcState npc, WorldContext? world = null, DialogueTuning? tuning = null)
	{
		var e = npc.EmotionalState;
		var p = npc.PhysicalState;
		var r = npc.PlayerRelationship;
		var b = npc.BaselineEmotionalState;

		// (text, salience). Salience ranks how much each feeling stands out, so the dominant
		// one leads and a flat list never buries the headline (a maxed fear was getting lost
		// among "faint brightness" etc.).
		var items = new List<(string text, float salience)>();

		// Emotions: salience = how far ABOVE this NPC's baseline they are now. An emotion at
		// or below baseline is just the character's usual manner (already in the persona), so
		// it's dropped — a wary farmer's standing suspicion shouldn't compete with sudden terror.
		void AddEmotion(string state, float current, float baseline)
		{
			var deviation = current - baseline;
			if (deviation < 0.15f) return;
			var text = GetModifier(state, current);   // wording reflects the actual intensity
			if (text != null) items.Add((text, deviation));
		}
		AddEmotion("fear", e.Fear, b?.Fear ?? 0f);
		AddEmotion("grief", e.Grief, b?.Grief ?? 0f);
		AddEmotion("hope", e.Hope, b?.Hope ?? 0f);
		AddEmotion("suspicion", e.Suspicion, b?.Suspicion ?? 0f);
		AddEmotion("anger", e.Anger, b?.Anger ?? 0f);
		AddEmotion("anxiety", e.Anxiety, b?.Anxiety ?? 0f);
		AddEmotion("disgust", e.Disgust, b?.Disgust ?? 0f);
		AddEmotion("guilt", e.Guilt, b?.Guilt ?? 0f);

		// Physical & relationship have no baseline snapshot — rank by absolute intensity
		// (a resting body sits at 0; an unmet stranger sits at low trust).
		void AddAbsolute(string state, float current)
		{
			var text = GetModifier(state, current);
			if (text != null) items.Add((text, current));
		}
		AddAbsolute("exhaustion", p.Exhaustion);
		AddAbsolute("pain", p.Pain);
		AddAbsolute("intoxication", p.Intoxication);
		AddAbsolute("hunger", p.Hunger);
		AddAbsolute("illness", p.Illness);
		AddAbsolute("trust_player", r.TrustPlayer);
		AddAbsolute("care_player", r.CarePlayer);
		AddAbsolute("gullibility", r.Gullibility);
		AddAbsolute("infatuation_player", r.InfatuationPlayer);
		AddAbsolute("player_erratic_behaviour", r.PlayerErraticBehaviour);

		// Heightened states loosen the tongue — anger/anxiety/fear/grief or drink make an
		// NPC liable to say something they'd normally keep to themselves.
		var looseLips = LooseLips(npc, tuning);

		// Busy disposition — if the NPC's current schedule block marks them mid-task, they should
		// not drop everything to chat. NOT a hard gate: a genuinely quick question gets a quick
		// answer, idle chatter is brushed off, and urgent/important input or high trust breaks
		// through. Leads the block below (first point = strongest) so it actually shapes the reply.
		string? busyLine = null;
		var activity = CurrentActivity(npc, world);
		if (activity != null)
		{
			busyLine = $"You are busy {activity} right now. If they want more than a quick word, tell them "
				+ "plainly to find you later; only set the work aside for something urgent or important, or for "
				+ "someone you already trust";
		}

		if (items.Count == 0 && !looseLips && busyLine == null)
			return string.Empty;

		// Strongest-standout first, so the model leads on what actually changed.
		var ranked = items.OrderByDescending(i => i.salience).ToList();

		var sb = new StringBuilder();
		sb.Append("[HOW YOU FEEL RIGHT NOW — this overrides your usual manner. Let it drive your tone " +
				  "and how willing you are to engage. The first point matters most:]");
		if (busyLine != null) sb.Append($"\n- {busyLine}.");
		foreach (var (text, _) in ranked)
			sb.Append($"\n- {text}.");
		if (looseLips)
			sb.Append("\n- Your usual discretion is slipping — you may let something slip that you would normally keep to yourself.");

		return sb.ToString();
	}

	// ── Reply length ────────────────────────────────────────────────────────
	// The most sentences this NPC may say this turn, decided by code from their state rather
	// than left to the model (which underplays tiredness and anger, and lets replies snowball).
	// Enforced as a hard cut while streaming; also stated in the prompt so the model aims for it.
	public static int MaxSentences(NpcState npc, WorldContext? world = null, string? playerLine = null,
		DialogueTuning? tuning = null)
	{
		var t = tuning ?? DialogueTuning.Default;
		if (npc.Nonverbal) return t.NonverbalMaxSentences;

		var e = npc.EmotionalState;
		var p = npc.PhysicalState;
		var r = npc.PlayerRelationship;

		// Their nature shifts their normal lengths: a terse man's ordinary is 2, a talker's 6.
		// The state-driven limits below (overwhelmed, mid-task, on edge) apply to everyone alike.
		var talk = Math.Clamp(npc.Talkativeness ?? 3, 1, 5) - 3;
		int Own(int cap) => Math.Max(1, cap + talk);

		// Strongest state that makes someone say as little as possible.
		var overwhelm = new[] { p.Exhaustion, e.Anger, e.Grief, e.Fear, p.Pain, p.Illness, e.Disgust }.Max();

		if (overwhelm >= t.OverwhelmedAt) return t.OverwhelmedMaxSentences;     // exhausted, furious, terrified…
		if (CurrentActivity(npc, world) != null) return t.OnEdgeMaxSentences;  // mid-task
		if (overwhelm >= t.StrainedAt || e.Suspicion >= t.WaryAt || e.Anxiety >= t.AnxiousAt
			|| r.PlayerErraticBehaviour >= t.ErraticPlayerAt || p.Hunger >= t.HungryAt)
			return t.OnEdgeMaxSentences;                                       // wary, on edge, hungry

		// Good dialogue is mostly short lines and the occasional speech. A real invitation to tell
		// something, or one of their passions coming up, earns room for one. (The history trim keeps
		// this from snowballing: a long reply in history is what made every reply grow before.)
		if (playerLine != null && (InvitesTelling(playerLine) || MentionsPassion(npc, playerLine)))
			return Own(t.InvitedMaxSentences);

		// Drink loosens the tongue: a drunk rambles past what they'd normally say.
		if (p.Intoxication >= t.VeryDrunkAt) return Own(t.VeryDrunkMaxSentences);
		if (p.Intoxication >= t.DrunkAt) return Own(t.DrunkMaxSentences);

		// Tired, sore, unwell or peckish at a low level: a little shorter than usual.
		if (new[] { p.Exhaustion, p.Pain, p.Illness, p.Hunger }.Max() >= t.MildlyWornAt)
			return Own(t.MildlyWornMaxSentences);

		return Own(t.OrdinaryMaxSentences);
	}

	// "Tell me about…", "what happened…", "why…": the player is asking to be told something.
	private static readonly System.Text.RegularExpressions.Regex Invitation = new(
		@"\b(tell me|what happened|why|how did|how do you|explain|what was it like|what's the story|what do you know about)\b",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

	public static bool InvitesTelling(string line) => Invitation.IsMatch(line);

	// A passion comes up when one of its meaningful words is in the player's line, as a whole word.
	// Common words don't count: Sagart's passion "the small dignities that keep people going" used to
	// match any line containing "that" and hand him the long-speech allowance.
	private static readonly HashSet<string> PassionStopWords = new(StringComparer.OrdinalIgnoreCase)
	{
		"that", "this", "with", "from", "they", "them", "their", "there", "these", "those", "what",
		"when", "where", "which", "who", "whom", "about", "into", "over", "under", "than", "then",
		"keep", "keeps", "going", "people", "person", "thing", "things", "small", "other", "come",
		"comes", "make", "makes", "good", "much", "more", "most", "some", "your", "yours",
	};

	private static bool MentionsPassion(NpcState npc, string line)
	{
		var said = System.Text.RegularExpressions.Regex.Matches(line.ToLowerInvariant(), "[a-z']+")
			.Select(m => m.Value).ToHashSet();
		return npc.Passions.Any(p => System.Text.RegularExpressions.Regex.Matches(p.ToLowerInvariant(), "[a-z']+")
			.Select(m => m.Value)
			.Any(w => w.Length > 3 && !PassionStopWords.Contains(w) && said.Contains(w)));
	}

	// What the NPC's current schedule block says they're busy doing, or null if they're free.
	private static string? CurrentActivity(NpcState npc, WorldContext? world)
	{
		if (world == null) return null;
		var dow = WorldContext.DayOfWeekIndex(world.GameDay);
		var block = npc.Schedule.FirstOrDefault(s => s.AppliesToHour(world.Hour) && s.AppliesToDay(dow));
		return block != null && !string.IsNullOrWhiteSpace(block.Activity) ? block.Activity : null;
	}

	// ── Modifier lookup ─────────────────────────────────────────────────────

	private static string? GetModifier(string state, float value)
	{
		return (state, value) switch
		{
			// Fear
			("fear", >= 0.8f) => "You are terrified. You're rattled and want this over: uneven words, glancing away, nothing composed about you",
			("fear", >= 0.6f) => "You are frightened and on edge — wary, clipped, quick to want out of the conversation",
			("fear", >= 0.4f) => "You are uneasy and watchful",
			("fear", >= 0.2f) => "There is a faint unease about you",
			("fear", _) => null,

			// Grief
			("grief", >= 0.8f) => "You are consumed by grief. You can barely engage: flat and distant, with nothing cheerful in you",
			("grief", >= 0.6f) => "You are carrying heavy grief. You're subdued and slow, and it bleeds into everything",
			("grief", >= 0.4f) => "There is a sadness about you today that you cannot quite shake",
			("grief", >= 0.2f) => "Something weighs on you quietly",
			("grief", _) => null,

			// Anger
			("anger", >= 0.8f) => "You are furious: cold and clipped, nothing softened, no friendly questions, no help offered",
			("anger", >= 0.6f) => "You are angry and barely hiding it: sharp and impatient, no pleasantries",
			("anger", >= 0.4f) => "You are irritable and quick to snap",
			("anger", >= 0.2f) => "You are mildly annoyed and it shows at the edges",
			("anger", _) => null,

			// Suspicion
			("suspicion", >= 0.8f) => "You are sure this person cannot be trusted: guarded, probing and cold, with nothing friendly in it",
			("suspicion", >= 0.6f) => "You are deeply suspicious: wary, testing what they say rather than answering openly",
			("suspicion", >= 0.4f) => "Something about this person makes you wary",
			("suspicion", >= 0.2f) => "You have a faint wariness about this person you cannot quite explain",
			("suspicion", _) => null,

			// Hope
			("hope", >= 0.8f) => "You feel genuinely hopeful — more open and warmer than usual",
			("hope", >= 0.6f) => "You are in better spirits than usual and it shows",
			("hope", >= 0.4f) => "You feel cautiously optimistic today",
			("hope", >= 0.2f) => "There is a faint brightness about you",
			("hope", _) => null,

			// Anxiety
			("anxiety", >= 0.8f) => "You are deeply anxious — hesitant and nervy, you stumble and over-qualify; you do not sound smooth or confident",
			("anxiety", >= 0.6f) => "You are anxious — careful and uncertain with your words, not relaxed",
			("anxiety", >= 0.4f) => "There is an undercurrent of nervousness to you today",
			("anxiety", >= 0.2f) => "You are mildly on edge about something you would rather not discuss",
			("anxiety", _) => null,

			// Disgust
			("disgust", >= 0.8f) => "You find this person repellent: curt and dismissive, you want them gone, nothing warm or accommodating",
			("disgust", >= 0.6f) => "You are visibly uncomfortable with this person — cool, distant, keeping them at arm's length",
			("disgust", >= 0.4f) => "Something about this person bothers you and your responses are cooler than usual",
			("disgust", >= 0.2f) => "There is something about this person you find mildly off-putting",
			("disgust", _) => null,

			// Guilt
			("guilt", >= 0.8f) => "You are wracked with guilt about something — you speak carefully, as if everything might be a confession",
			("guilt", >= 0.6f) => "You carry significant guilt and it makes you more forthcoming than you normally would be",
			("guilt", >= 0.4f) => "Something weighs on your conscience and makes you slightly easier to read than usual",
			("guilt", >= 0.2f) => "There is a faint guilt about something you would rather not examine",
			("guilt", _) => null,

			// Exhaustion
			("exhaustion", >= 0.8f) => "You are exhausted, with no energy left to be pleasant",
			("exhaustion", >= 0.6f) => "You are very tired: slow and quiet, and you can't be bothered",
			("exhaustion", >= 0.4f) => "You are tired today and it shows",
			("exhaustion", >= 0.2f) => "You are a little worn out but managing",
			("exhaustion", _) => null,

			// Pain
			("pain", >= 0.8f) => "You are in serious pain and struggling to concentrate: distracted, and more honest than you'd normally be",
			("pain", >= 0.6f) => "You are in considerable pain and it bleeds into how you speak; you're less guarded than usual",
			("pain", >= 0.4f) => "You are in some pain today and it makes you less patient than usual",
			("pain", >= 0.2f) => "There is a dull ache about you that you are trying to ignore",
			("pain", _) => null,

			// Intoxication
			("intoxication", >= 0.8f) => "You are very drunk. Your speech is looser, you ramble, you say things you normally wouldn't, you find everything slightly funnier than it is, and your usual caution has completely abandoned you",
			("intoxication", >= 0.6f) => "You are noticeably drunk — your guard is lower and your tongue is looser",
			("intoxication", >= 0.4f) => "You have had a few drinks and are more relaxed and talkative than usual",
			("intoxication", >= 0.2f) => "You have had one drink and are just slightly more at ease",
			("intoxication", _) => null,

			// Hunger
			("hunger", >= 0.8f) => "You are very hungry and it is affecting your concentration and patience",
			("hunger", >= 0.6f) => "You are hungry and impatient because of it",
			("hunger", >= 0.4f) => "You have not eaten properly today and it is beginning to show",
			("hunger", >= 0.2f) => "There is a faint distraction about you — you could do with a meal",
			("hunger", _) => null,

			// Illness
			("illness", >= 0.8f) => "You are quite ill — struggling to focus, slower than usual, less guarded because you lack the energy",
			("illness", >= 0.6f) => "You are unwell and it shows — less sharp, more willing to end conversations quickly",
			("illness", >= 0.4f) => "You are feeling under the weather and not quite yourself today",
			("illness", >= 0.2f) => "There is a faint unwellness about you that you are pushing through",
			("illness", _) => null,

			// Trust player
			("trust_player", >= 0.8f) => "You trust this person deeply — you speak more openly than you normally would with anyone",
			("trust_player", >= 0.6f) => "You have come to trust this person and are noticeably warmer and more forthcoming",
			("trust_player", >= 0.4f) => "You have a cautious trust for this person — more willing to engage than with most strangers",
			// The two low bands used to say "keep your guard up and give nothing of yourself away",
			// which flattened every NPC into the same evasive stranger. Privacy now comes from the
			// knowledge gate; this only sets how familiar the person feels.
			("trust_player", >= 0.2f) => "You've come across this person but don't know them well",
			("trust_player", _) => "You don't know this person yet",

			// Care for player
			("care_player", >= 0.8f) => "You genuinely care about this person's wellbeing and it shows in everything you say",
			("care_player", >= 0.6f) => "You have come to care about this person and are more protective than usual",
			("care_player", >= 0.4f) => "You find yourself more concerned for this person than you expected",
			("care_player", >= 0.2f) => "There is a faint warmth toward this person you did not expect to feel",
			("care_player", _) => null,

			// Gullibility
			("gullibility", >= 0.8f) => "You are very trusting right now and take what people say largely at face value",
			("gullibility", >= 0.6f) => "You are more credulous than usual and find it hard to doubt what you are told",
			("gullibility", >= 0.4f) => "You are somewhat open to what people tell you",
			("gullibility", _) => null,

			// Infatuation
			("infatuation_player", >= 0.8f) => "You are smitten with this person — you find it almost impossible to refuse them anything",
			("infatuation_player", >= 0.6f) => "You find this person charming and are more willing to please than usual",
			("infatuation_player", >= 0.4f) => "You find this person somewhat appealing and are friendlier than you would normally be",
			("infatuation_player", >= 0.2f) => "There is something about this person you find mildly interesting",
			("infatuation_player", _) => null,

			// Erratic behaviour
			("player_erratic_behaviour", >= 0.8f) => "You are convinced this person is deeply unstable, and you don't take anything they say seriously",
			("player_erratic_behaviour", >= 0.6f) => "You have serious doubts about this person's sanity and treat them with caution",
			("player_erratic_behaviour", >= 0.4f) => "Something about this person seems off and you are more guarded than usual",
			("player_erratic_behaviour", >= 0.2f) => "This person has said one or two odd things — you are paying closer attention than normal",
			("player_erratic_behaviour", _) => null,

			_ => null
		};
	}
}