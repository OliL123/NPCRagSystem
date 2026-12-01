using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPCRAGSystem.Configuration;

// How trust is earned and lost, and how far a lie can shake what an NPC knows
// (Data/World/trust.json). All decided in code from what the player does; the model never sets
// trust. Tune here, not in code.
public class TrustRules
{
	public class FamiliarityRules
	{
		// Each exchange with an NPC.
		[JsonPropertyName("per_exchange")] public float PerExchange { get; set; } = 0.01f;
		// Most that talking can add in one game day, with one NPC.
		[JsonPropertyName("per_day_max")] public float PerDayMax { get; set; } = 0.05f;
		// Coming back to talk on a later day.
		[JsonPropertyName("new_day_bonus")] public float NewDayBonus { get; set; } = 0.03f;
		// Talking alone never takes trust above this: a friendly acquaintance, not a confidant.
		// Deeper trust comes from story events (an NPC's trust_events).
		[JsonPropertyName("ceiling")] public float Ceiling { get; set; } = 0.45f;
	}

	public class PenaltyRules
	{
		// Trust lost per point of severity when the player accuses the NPC.
		[JsonPropertyName("accusation")] public float Accusation { get; set; } = 0.15f;
		// Trust lost per point of severity when the player says something the NPC knows is false.
		[JsonPropertyName("contradiction")] public float Contradiction { get; set; } = 0.05f;
	}

	public class GaslightingRules
	{
		// Doubt added to a memory per point of severity, before the NPC's gullibility, their trust
		// in the player and the memory's own certainty are applied.
		[JsonPropertyName("doubt_per_contradiction")] public float DoubtPerContradiction { get; set; } = 0.35f;
		// Doubt fades by this much each day: left alone, the NPC comes back to what they knew.
		[JsonPropertyName("fade_per_day")] public float FadePerDay { get; set; } = 0.1f;
	}

	[JsonPropertyName("familiarity")] public FamiliarityRules Familiarity { get; set; } = new();
	[JsonPropertyName("penalties")] public PenaltyRules Penalties { get; set; } = new();
	[JsonPropertyName("gaslighting")] public GaslightingRules Gaslighting { get; set; } = new();

	public static TrustRules Default { get; } = new();

	public static async Task<TrustRules> LoadAsync(string path)
	{
		if (!File.Exists(path)) return new TrustRules();
		return JsonSerializer.Deserialize<TrustRules>(await File.ReadAllTextAsync(path)) ?? new TrustRules();
	}
}
