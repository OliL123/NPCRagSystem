using System.Text.Json;
using System.Text.Json.Serialization;
using NPCRAGSystem.Domain;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// Who could know each lore file (Data/Lore/lore_manifest.json). Lore stays as prose; the manifest
// gives each file a known_by scope that every chunk inherits, so retrieval can pre-filter to what
// the speaking NPC could know. Files not listed are known by everyone.
public class LoreManifest
{
	public class FileEntry
	{
		[JsonPropertyName("known_by")] public List<string> KnownBy { get; set; } = new();
		[JsonPropertyName("note")] public string? Note { get; set; }
	}

	private class ManifestFile
	{
		[JsonPropertyName("files")] public Dictionary<string, FileEntry> Files { get; set; } = new();
	}

	private readonly Dictionary<string, FileEntry> _files;

	public LoreManifest(Dictionary<string, FileEntry> files)
	{
		_files = new Dictionary<string, FileEntry>(files, StringComparer.OrdinalIgnoreCase);
	}

	public static LoreManifest Empty { get; } = new(new());

	public IReadOnlyDictionary<string, FileEntry> Files => _files;

	public static async Task<LoreManifest> LoadAsync(string lorePath)
	{
		var path = Path.Combine(lorePath, "lore_manifest.json");
		if (!File.Exists(path)) return Empty;
		var file = JsonSerializer.Deserialize<ManifestFile>(await File.ReadAllTextAsync(path)) ?? new();
		Console.WriteLine($"  Lore manifest loaded. {file.Files.Count} scoped file(s).");
		return new LoreManifest(file.Files);
	}

	// May this NPC draw on this chunk?
	public bool Allows(DocumentChunk chunk, NpcState npc)
	{
		if (!_files.TryGetValue(chunk.SourceTxtFile, out var entry) || entry.KnownBy.Count == 0)
			return true;
		// Lore prose needs the full level: there's no gist of a whole document.
		return TagMatcher.Best(entry.KnownBy, npc.EffectiveTags()) == ScopeLevel.Full;
	}
}
