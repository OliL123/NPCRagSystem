using System.Text.Json;
using System.Text.Json.Serialization;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// The allowed knowledge tags (Data/World/knowledge_tags.json). Tags are "kind:value"; "npc:<id>"
// and "everyone" are implicit. Unknown tags are rejected by KnowledgeValidator.
public class KnowledgeTagRegistry
{
	public class TagInfo
	{
		[JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
		[JsonPropertyName("standing")] public string? Standing { get; set; }
	}

	private class TagFile
	{
		[JsonPropertyName("tags")] public Dictionary<string, TagInfo> Tags { get; set; } = new();
	}

	private readonly Dictionary<string, TagInfo> _tags;

	public KnowledgeTagRegistry(Dictionary<string, TagInfo> tags)
	{
		_tags = new Dictionary<string, TagInfo>(tags, StringComparer.OrdinalIgnoreCase);
	}

	public static KnowledgeTagRegistry Empty { get; } = new(new Dictionary<string, TagInfo>());

	public static async Task<KnowledgeTagRegistry> LoadAsync(string path)
	{
		if (!File.Exists(path)) return Empty;
		var json = await File.ReadAllTextAsync(path);
		var file = JsonSerializer.Deserialize<TagFile>(json) ?? new TagFile();
		Console.WriteLine($"  Knowledge tags loaded. {file.Tags.Count} tags.");
		return new KnowledgeTagRegistry(file.Tags);
	}

	public IReadOnlyCollection<string> All => _tags.Keys;

	// Implicit tags are valid only in their own form; npc:<id> is checked against real NPC ids
	// by the validator, not here.
	// Subject tags are registered once ("field:medicine") and used with a level: held as
	// "field:medicine:3", asked for as "field:medicine>=2". Levels must be 1–3.
	public bool IsKnown(string tag)
	{
		if (tag.Equals("everyone", StringComparison.OrdinalIgnoreCase)
			|| tag.StartsWith("npc:", StringComparison.OrdinalIgnoreCase))
			return true;
		if (TagMatcher.TryParseHeld(tag, out var field, out var level)
			|| TagMatcher.TryParseRequirement(tag, out field, out level))
			return _tags.ContainsKey(field) && level is >= TagMatcher.MinLevel and <= TagMatcher.MaxLevel;
		return _tags.ContainsKey(tag);
	}

	// The NPC's own standing if authored, else the first class tag's default.
	public string? StandingFor(NpcState npc)
	{
		if (!string.IsNullOrWhiteSpace(npc.Standing)) return npc.Standing;
		foreach (var tag in npc.KnowledgeTags)
			if (tag.StartsWith("class:", StringComparison.OrdinalIgnoreCase)
				&& _tags.TryGetValue(tag, out var info) && !string.IsNullOrWhiteSpace(info.Standing))
				return info.Standing;
		return null;
	}
}
