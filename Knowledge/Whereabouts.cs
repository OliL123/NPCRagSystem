using System.Text.Json;
using System.Text.Json.Serialization;
using NPCRAGSystem.Domain;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// How much one person knows of where another is (docs/design/world_graph.md, section 5b).
//   None    — nothing; they'd say they don't know
//   Routine — the other's usual habits ("you'd usually find him at the Lintel in the evenings"),
//             not where they are today: a friend can be honestly wrong when the routine breaks
//   Live    — where they are right now, and until when
public enum WhereDepth { None, Routine, Live }

// The tunable rules (Data/World/familiarity.json): a depth per kind of tie, one for people who
// share a home, one for public faces. A relationship's own "whereabouts" field overrides all of it.
public class Familiarity
{
	[JsonPropertyName("default")] public string Default { get; set; } = "none";
	[JsonPropertyName("same_home")] public string SameHome { get; set; } = "live";
	[JsonPropertyName("public_face")] public string PublicFace { get; set; } = "routine";
	[JsonPropertyName("by_kind")] public Dictionary<string, string> ByKind { get; set; } = new(StringComparer.OrdinalIgnoreCase);

	private class FileShape
	{
		[JsonPropertyName("whereabouts")] public Familiarity Whereabouts { get; set; } = new();
	}


	public static async Task<Familiarity> LoadAsync(string path)
	{
		if (!File.Exists(path)) return new Familiarity();
		var f = JsonSerializer.Deserialize<FileShape>(await File.ReadAllTextAsync(path))?.Whereabouts ?? new();
		// Case-insensitive keys survive deserialisation only if rebuilt.
		f.ByKind = new Dictionary<string, string>(f.ByKind, StringComparer.OrdinalIgnoreCase);
		return f;
	}

	public static bool IsValid(string? depth) => depth is null or "none" or "routine" or "live";

	public static WhereDepth Parse(string? depth) => depth?.ToLowerInvariant() switch
	{
		"live" => WhereDepth.Live,
		"routine" => WhereDepth.Routine,
		_ => WhereDepth.None,
	};

	// The deepest of: the tie's own override, else (sharing a home, its kinds, being a public face).
	public WhereDepth DepthFor(NpcState self, NpcRelationship? rel, NpcState other, bool publicFace)
	{
		if (!other.Alive || other.Offstage) return WhereDepth.None;
		if (rel?.Whereabouts != null) return Parse(rel.Whereabouts);

		var depth = WhereDepth.None;
		void Raise(string? d) { var p = Parse(d); if (p > depth) depth = p; }

		if (!string.IsNullOrEmpty(self.Home) && string.Equals(self.Home, other.Home, StringComparison.OrdinalIgnoreCase))
			Raise(SameHome);
		if (rel != null)
		{
			var kinds = RelationshipTypes.KindsOf(rel).ToList();
			if (kinds.Count == 0) Raise(Default);
			foreach (var k in kinds) Raise(ByKind.TryGetValue(k, out var d) ? d : Default);
		}
		if (publicFace) Raise(PublicFace);
		return depth;
	}
}

// Turns a schedule into a sentence, at a given depth. Code reads the schedule and does the time
// maths; the model only gets the answer.
public static class Whereabouts
{
	public static string? Describe(WhereDepth depth, NpcState other, int hour, int gameDay, Func<string, string?> placeName)
	{
		var pro = PeopleInLife.Pronoun.Of(other);
		switch (depth)
		{
			case WhereDepth.Live:
			{
				if (other.IsAsleepAt(hour)) return $"Right now {pro.Subject} {pro.Be} most likely asleep at home.";
				var dow = WorldContext.DayOfWeekIndex(gameDay);
				var block = other.Schedule.FirstOrDefault(s => s.AppliesToDay(dow) && s.AppliesToHour(hour));
				if (block == null) return $"Right now {pro.Subject} {pro.Be} at home.";
				var place = placeName(block.Location) ?? block.Location;
				return $"Right now {pro.Subject} {pro.Be} at {place}, until about {HourWords(block.EndHour)}.";
			}
			case WhereDepth.Routine:
			{
				var parts = other.Schedule
					.Take(3)
					.Select(s => $"at {placeName(s.Location) ?? s.Location} {DaysWords(s)} from {HourWords(s.StartHour)} until {HourWords(s.EndHour)}")
					.ToList();
				if (parts.Count == 0) return null;
				return $"You'd usually find {pro.Object} " + string.Join("; or ", parts) + ".";
			}
			default:
				return null;
		}
	}

	public static string HourWords(int h)
	{
		h = ((h % 24) + 24) % 24;
		return h switch
		{
			0 => "midnight",
			12 => "noon",
			< 5 => $"{h} at night",
			< 12 => $"{h} in the morning",
			< 18 => $"{h - 12} in the afternoon",
			< 22 => $"{h - 12} in the evening",
			_ => $"{h - 12} at night",
		};
	}

	private static readonly string[] DayNames = { "Sundays", "Mondays", "Tuesdays", "Wednesdays", "Thursdays", "Fridays", "Saturdays" };

	public static string DaysWords(NpcScheduleEntry s)
	{
		if (s.Days.ValueKind == JsonValueKind.String) return s.Days.GetString() == "all" ? "every day" : "";
		if (s.Days.ValueKind != JsonValueKind.Array) return "";
		var days = s.Days.EnumerateArray().Where(e => e.TryGetInt32(out _)).Select(e => e.GetInt32())
			.Where(d => d is >= 0 and <= 6).Distinct().OrderBy(d => d).ToList();
		if (days.Count == 7) return "every day";
		if (days.SequenceEqual(new[] { 1, 2, 3, 4, 5 })) return "on weekdays";
		if (days.SequenceEqual(new[] { 0, 6 })) return "at weekends";
		var names = days.Select(d => DayNames[d]).ToList();
		return "on " + (names.Count == 1 ? names[0] : string.Join(", ", names.Take(names.Count - 1)) + " and " + names[^1]);
	}
}
