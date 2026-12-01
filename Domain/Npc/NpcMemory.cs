using System.Text.Json.Serialization;

namespace NPCRAGSystem.Domain.Npc;

public class NpcMemory
{
	// Generated on creation — used for episodic linking
	[JsonPropertyName("id")]
	public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];

	[JsonPropertyName("content")]
	public string Content { get; set; } = string.Empty;

	[JsonPropertyName("fidelity")]
	public float Fidelity { get; set; } = 1.0f;

	// Fidelity at creation — decay is computed absolutely from this anchor and
	// the timestamp, so repeated decay passes are idempotent and self-healing.
	// 0 means "not yet set"; backfilled to current Fidelity on load/insert.
	[JsonPropertyName("initial_fidelity")]
	public float InitialFidelity { get; set; } = 0f;

	[JsonPropertyName("decay_weight")]
	public float DecayWeight { get; set; } = 1.0f;

	[JsonPropertyName("trauma_tagged")]
	public bool TraumaTagged { get; set; } = false;

	[JsonPropertyName("timestamp")]
	public string Timestamp { get; set; } = string.Empty;

	// How believable the NPC found this information when it was formed (0–1).
	// Derived from trust, suspicion, gullibility etc. at the moment of memory creation.
	[JsonPropertyName("credibility")]
	public float Credibility { get; set; } = 1.0f;

	// The epistemic nature of this memory — see MemoryNature for valid values.
	[JsonPropertyName("nature")]
	public string Nature { get; set; } = MemoryNature.Fact;

	// Who this came from, for hearsay (gossip). Null for things the NPC saw or was told
	// directly. Lets the prompt say "Coll says…" instead of presenting a rumour as first-hand.
	[JsonPropertyName("source")]
	public string? Source { get; set; } = null;

	// Set when claimed by an episodic memory
	[JsonPropertyName("episode_id")]
	public string? EpisodeId { get; set; } = null;

	// ── Knowledge gate fields (docs/design/knowledge_gate.md) ───────────────────────────
	// Authored knowledge — an NPC's world_memories, district card facts, case clues — passes
	// through KnowledgeGate before it can reach a prompt. All optional: an item without them
	// behaves as before (public, always shown to its owner). Left out of saved files when unset.

	// Who could know this: tags like "district:outer_ring", "group:bridge_witnesses". An NPC
	// qualifies if they hold any of them. Null/empty = only the NPC whose record it's in.
	[JsonPropertyName("known_by")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<string>? KnownBy { get; set; }

	// "always" (a candidate every turn) or "retrieved" (only when relevant to what was said).
	// Null = always for an NPC's own memories, retrieved for district/case items.
	[JsonPropertyName("delivery")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Delivery { get; set; }

	// "public", "guarded" or "secret". Null = public.
	[JsonPropertyName("disclosure")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? DisclosureValue { get; set; }

	[JsonIgnore]
	public string Disclosure => DisclosureValue ?? Knowledge.Disclosure.Public;

	// Trust in the player needed before a guarded/secret item is told.
	[JsonPropertyName("trust_required")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public float TrustRequired { get; set; }

	// Player flags (clues found, story beats) that must all be set first.
	[JsonPropertyName("requires_flags")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<string>? RequiresFlags { get; set; }

	// How firmly the NPC holds this, 0–1 (null = 1). Firmer memories take less doubt from a lie;
	// once Certainty − Doubt falls below DoubtThreshold the NPC is "no longer sure" of it.
	[JsonPropertyName("certainty")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public float? CertaintyValue { get; set; }

	[JsonIgnore]
	public float Certainty => CertaintyValue ?? 1f;

	// Something nobody could talk them out of (they have children; their husband is alive).
	// A contradiction makes them suspicious of the player but never doubtful of this.
	[JsonPropertyName("core")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public bool? Core { get; set; }

	// Doubt from the player's lies (gaslighting), subtracted from Certainty. Fades over days:
	// DoubtSet was its value on DoubtDay, and the current Doubt is worked out from them.
	[JsonPropertyName("doubt")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public float Doubt { get; set; }

	[JsonPropertyName("doubt_set")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public float DoubtSet { get; set; }

	[JsonPropertyName("doubt_day")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? DoubtDay { get; set; }

	// For rumours: is it actually true? "true", "false" or "partial". Never shown to the model;
	// it lets the world stay consistent about its own lies.
	[JsonPropertyName("truth")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Truth { get; set; }

	// What someone who only half-knows this would say (one level short in its subject). Optional;
	// without it they get the full text framed as something they barely grasp.
	[JsonPropertyName("gist")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Gist { get; set; }

	// When the NPC tells the player this, the player gains this flag (a clue found).
	[JsonPropertyName("reveals_flag")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? RevealsFlag { get; set; }

	// What the NPC says instead, when trust hides this from the player (world_graph.md, section 6).
	// Authored by hand. Without it, a hidden item is simply absent and the model may fill the gap.
	[JsonPropertyName("cover")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Cover { get; set; }
}