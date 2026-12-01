using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPCRAGSystem.Configuration;

// How long word takes to travel between people (Data/World/gossip.json).
public class GossipRules
{
	// People who share a district (a community) hear it straight away.
	[JsonPropertyName("same_district_days")] public int SameDistrictDays { get; set; } = 0;
	// The rest of the same town hears it after this many days.
	[JsonPropertyName("same_town_days")] public int SameTownDays { get; set; } = 1;
	// Another town (Carvallen, Lathvel) after this many.
	[JsonPropertyName("other_town_days")] public int OtherTownDays { get; set; } = 2;

	public static async Task<GossipRules> LoadAsync(string path) =>
		File.Exists(path)
			? JsonSerializer.Deserialize<GossipRules>(await File.ReadAllTextAsync(path)) ?? new GossipRules()
			: new GossipRules();
}
