using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace NPCRAGSystem.Knowledge;

// What a player's line is about, in terms of relationships (Data/Classifier/people_topics.json;
// docs/design/world_graph.md, section 5). Word matching lives here; the meaning check needs
// embeddings, so the pipeline runs it with GeneralExamples / OtherExamples.
public class PeopleTopics
{
	public class Group
	{
		[JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
		// General groups ("family") only ever bring in public ties.
		[JsonPropertyName("general")] public bool General { get; set; }
		[JsonPropertyName("kinds")] public List<string> Kinds { get; set; } = new();
		[JsonPropertyName("words")] public List<string> Words { get; set; } = new();
	}

	private class TopicFile
	{
		[JsonPropertyName("groups")] public List<Group> Groups { get; set; } = new();
		[JsonPropertyName("general_examples")] public List<string> GeneralExamples { get; set; } = new();
		[JsonPropertyName("other_examples")] public List<string> OtherExamples { get; set; } = new();
	}

	public IReadOnlyList<Group> Groups { get; }
	public IReadOnlyList<string> GeneralExamples { get; }
	public IReadOnlyList<string> OtherExamples { get; }

	private readonly List<(Group Group, Regex Pattern, Regex MyPattern)> _compiled;

	public PeopleTopics(List<Group> groups, List<string>? generalExamples = null, List<string>? otherExamples = null)
	{
		Groups = groups;
		GeneralExamples = generalExamples ?? new();
		OtherExamples = otherExamples ?? new();
		_compiled = groups.Where(g => g.Words.Count > 0).Select(g =>
		{
			var alternatives = string.Join("|", g.Words.Select(w => Regex.Escape(w.Trim()).Replace("\\ ", "\\s+")));
			return (g,
				new Regex($@"\b(?:{alternatives})\b", RegexOptions.IgnoreCase | RegexOptions.Compiled),
				new Regex($@"\bmy\s+(?:{alternatives})\b", RegexOptions.IgnoreCase | RegexOptions.Compiled));
		}).ToList();
	}

	public static PeopleTopics Empty { get; } = new(new());

	public static async Task<PeopleTopics> LoadAsync(string path)
	{
		if (!File.Exists(path)) return Empty;
		var file = JsonSerializer.Deserialize<TopicFile>(await File.ReadAllTextAsync(path)) ?? new();
		return new PeopleTopics(file.Groups, file.GeneralExamples, file.OtherExamples);
	}

	// Kinds of tie the text is aimed at ("your wife" → spouse, partner). General groups excluded.
	public HashSet<string> AimedKinds(string text) => KindsWhere(text, g => !g.General, mine: false);

	// Does the text ask about family in general ("got family?", "anyone at home?")?
	public bool AsksGenerally(string text) =>
		!string.IsNullOrWhiteSpace(text) && _compiled.Any(c => c.Group.General && c.Pattern.IsMatch(text));

	// Ties a reply talks about as the NPC's own ("my son", "my boss"), for the miss check: one set of
	// kinds per word group matched ("my wife" → {spouse, partner}; either one being shown is fine).
	public List<(string Word, HashSet<string> Kinds)> OwnTiesMentioned(string reply)
	{
		var found = new List<(string, HashSet<string>)>();
		if (string.IsNullOrWhiteSpace(reply)) return found;
		foreach (var (g, _, myPattern) in _compiled)
		{
			if (g.General) continue;
			var m = myPattern.Match(reply);
			if (m.Success) found.Add((m.Value, g.Kinds.ToHashSet(StringComparer.OrdinalIgnoreCase)));
		}
		return found;
	}

	// The kinds a general question covers.
	public HashSet<string> GeneralKinds() =>
		Groups.Where(g => g.General).SelectMany(g => g.Kinds).ToHashSet(StringComparer.OrdinalIgnoreCase);

	private HashSet<string> KindsWhere(string text, Func<Group, bool> which, bool mine)
	{
		var kinds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(text)) return kinds;
		foreach (var (g, pattern, myPattern) in _compiled)
			if (which(g) && (mine ? myPattern : pattern).IsMatch(text))
				kinds.UnionWith(g.Kinds);
		return kinds;
	}
}
