using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPCRAGSystem.Configuration;

// How fast feelings and passing physical states drift back to each NPC's own normal
// (Data/World/moods.json). Half-lives in game hours: after one half-life, half the distance to
// the baseline is gone. 0 or missing = doesn't settle on its own.
public class MoodRules
{
	[JsonPropertyName("emotional_half_life_hours")]
	public Dictionary<string, float> Emotional { get; set; } = new(StringComparer.OrdinalIgnoreCase)
	{
		["anger"] = 3, ["fear"] = 4, ["disgust"] = 6, ["anxiety"] = 8,
		["hope"] = 24, ["suspicion"] = 48, ["guilt"] = 72, ["grief"] = 168,
	};

	[JsonPropertyName("physical_half_life_hours")]
	public Dictionary<string, float> Physical { get; set; } = new(StringComparer.OrdinalIgnoreCase)
	{
		["intoxication"] = 3, ["pain"] = 48,
	};

	public static MoodRules Default { get; } = new();

	public static readonly string[] EmotionNames = { "fear", "grief", "hope", "suspicion", "anger", "anxiety", "disgust", "guilt" };
	public static readonly string[] PhysicalNames = { "exhaustion", "pain", "intoxication", "hunger", "illness" };

	public static async Task<MoodRules> LoadAsync(string path)
	{
		if (!File.Exists(path)) return new MoodRules();
		var r = JsonSerializer.Deserialize<MoodRules>(await File.ReadAllTextAsync(path)) ?? new MoodRules();
		r.Emotional = new Dictionary<string, float>(r.Emotional, StringComparer.OrdinalIgnoreCase);
		r.Physical = new Dictionary<string, float>(r.Physical, StringComparer.OrdinalIgnoreCase);
		return r;
	}
}
