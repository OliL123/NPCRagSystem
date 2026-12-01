using System.Text.Json.Serialization;

namespace NPCRAGSystem.Domain.Npc;

public class NpcPlayerRelationship
{
	[JsonPropertyName("trust_player")]
	public float TrustPlayer { get; set; }

	[JsonPropertyName("care_player")]
	public float CarePlayer { get; set; }

	[JsonPropertyName("gullibility")]
	public float Gullibility { get; set; }

	[JsonPropertyName("infatuation_player")]
	public float InfatuationPlayer { get; set; }

	// Tracked via semantic clustering — persisted between sessions
	[JsonPropertyName("player_erratic_behaviour")]
	public float PlayerErraticBehaviour { get; set; }

	// ── Earned trust (Configuration/TrustRules.cs, Data/World/trust.json) ─────────────
	// The last game day the player talked with this NPC, and how much trust talking has added
	// that day (familiarity is capped per day).
	[JsonPropertyName("last_met_day")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? LastMetDay { get; set; }

	[JsonPropertyName("familiarity_today")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public float FamiliarityToday { get; set; }

	// The NPC's trust_events already applied (by flag), so each happens once.
	[JsonPropertyName("trust_events_applied")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<string>? TrustEventsApplied { get; set; }

	// Every attempt to talk this NPC out of something they know, for the dev 'stats' view and,
	// later, for the world catching the player out and for marking testimony as tainted.
	[JsonPropertyName("gaslighting_log")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<DoubtAttempt>? GaslightingLog { get; set; }
}

public class DoubtAttempt
{
	[JsonPropertyName("day")] public int Day { get; set; }
	[JsonPropertyName("memory_id")] public string MemoryId { get; set; } = string.Empty;
	[JsonPropertyName("memory")] public string Memory { get; set; } = string.Empty;
	[JsonPropertyName("said")] public string Said { get; set; } = string.Empty;
	// "doubt raised", "core: immune", "already no longer sure"
	[JsonPropertyName("outcome")] public string Outcome { get; set; } = string.Empty;
	[JsonPropertyName("doubt_after")] public float DoubtAfter { get; set; }
}

// A story beat that changes how much an NPC trusts the player: when the player gains Flag, trust
// changes by Change (no familiarity ceiling). Authored on the NPC's record.
public class TrustEvent
{
	[JsonPropertyName("flag")] public string Flag { get; set; } = string.Empty;
	[JsonPropertyName("change")] public float Change { get; set; }
	[JsonPropertyName("note")] public string? Note { get; set; }
}