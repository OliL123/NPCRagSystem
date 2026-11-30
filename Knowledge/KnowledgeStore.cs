using System.Text.Json;
using System.Text.Json.Serialization;
using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// Shared knowledge that isn't in any one NPC's record: district cards (Data/World/districts.json)
// and the case (Data/World/case/*.json). Every entry is a knowledge item (an NpcMemory with gate
// fields). NPCs' own world_memories stay in their records; KnowledgeGate looks at both.
public class KnowledgeStore
{
	public class District
	{
		[JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
		[JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
		[JsonPropertyName("region")] public string Region { get; set; } = string.Empty;
		[JsonPropertyName("location_ids")] public List<string> LocationIds { get; set; } = new();
		[JsonPropertyName("speech")] public string Speech { get; set; } = string.Empty;
		[JsonPropertyName("on_sight")] public string OnSight { get; set; } = string.Empty;
		[JsonPropertyName("facts")] public List<NpcMemory> Facts { get; set; } = new();
		[JsonPropertyName("customs")] public List<NpcMemory> Customs { get; set; } = new();
		[JsonPropertyName("rumours")] public List<NpcMemory> Rumours { get; set; } = new();
		[JsonPropertyName("tensions")] public List<NpcMemory> Tensions { get; set; } = new();
	}

	private class DistrictFile
	{
		[JsonPropertyName("districts")] public List<District> Districts { get; set; } = new();
	}

	// A dwelling in the world graph (docs/design/world_graph.md, section 3). People whose `home`
	// is the same live together.
	public class Home
	{
		[JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
		// How an NPC would name it: "the Hevrath house in the Outer Ring".
		[JsonPropertyName("label")] public string Label { get; set; } = string.Empty;
		// The location it's in (an id in locations.json).
		[JsonPropertyName("place")] public string Place { get; set; } = string.Empty;
	}

	private class HomeFile
	{
		[JsonPropertyName("homes")] public List<Home> Homes { get; set; } = new();
	}

	public IReadOnlyDictionary<string, Home> Homes { get; private set; } =
		new Dictionary<string, Home>(StringComparer.OrdinalIgnoreCase);

	public KnowledgeStore WithHomes(IEnumerable<Home> homes)
	{
		Homes = homes.ToDictionary(h => h.Id, StringComparer.OrdinalIgnoreCase);
		return this;
	}

	// People who exist only in others' lives (Data/World/offstage_people.json): a grandmother in
	// Lathvel, a dead father. Referenced from relationships by id like any NPC, never placed in the
	// world, so the player can't reach them and they need no full record.
	public IReadOnlyDictionary<string, NpcState> Offstage { get; private set; } =
		new Dictionary<string, NpcState>(StringComparer.OrdinalIgnoreCase);

	public KnowledgeStore WithOffstage(IEnumerable<NpcState> people)
	{
		foreach (var p in people) p.Offstage = true;
		Offstage = people.ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);
		return this;
	}

	// Who knows whose whereabouts (Data/World/familiarity.json).
	public Familiarity Familiarity { get; private set; } = new();

	public KnowledgeStore WithFamiliarity(Familiarity f)
	{
		Familiarity = f;
		return this;
	}

	private class OffstageFile
	{
		[JsonPropertyName("people")] public List<NpcState> People { get; set; } = new();
	}

	private class CaseFile
	{
		[JsonPropertyName("items")] public List<NpcMemory> Items { get; set; } = new();
	}

	public IReadOnlyList<District> Districts { get; }

	// All shared items, with defaults applied: a district item with no known_by belongs to that
	// district; shared items default to "retrieved" delivery.
	public IReadOnlyList<NpcMemory> Items { get; }

	// Which file each item came from, for validator messages.
	public IReadOnlyDictionary<string, string> SourceOf { get; }

	public KnowledgeStore(List<District> districts, List<(NpcMemory Item, string Source)> caseItems)
	{
		var items = new List<NpcMemory>();
		var source = new Dictionary<string, string>();

		foreach (var d in districts)
		{
			void Add(IEnumerable<NpcMemory> list, string defaultNature)
			{
				foreach (var m in list)
				{
					if (m.KnownBy is null || m.KnownBy.Count == 0) m.KnownBy = new() { $"district:{d.Id}" };
					m.Delivery ??= Delivery.Retrieved;
					if (string.IsNullOrEmpty(m.Nature) || m.Nature == MemoryNature.Fact) m.Nature = defaultNature;
					items.Add(m);
					source.TryAdd(m.Id, $"districts.json ({d.Id})");
				}
			}
			Add(d.Facts, MemoryNature.Fact);
			Add(d.Customs, MemoryNature.Fact);
			Add(d.Rumours, MemoryNature.Rumour);
			Add(d.Tensions, MemoryNature.Fact);
		}

		foreach (var (m, file) in caseItems)
		{
			m.Delivery ??= Delivery.Retrieved;
			items.Add(m);
			source.TryAdd(m.Id, file);
		}

		Districts = districts;
		Items = items;
		SourceOf = source;
	}

	public static KnowledgeStore Empty { get; } = new(new(), new());

	public static async Task<KnowledgeStore> LoadAsync(string worldDir)
	{
		var districts = new List<District>();
		var districtsPath = Path.Combine(worldDir, "districts.json");
		if (File.Exists(districtsPath))
		{
			var file = JsonSerializer.Deserialize<DistrictFile>(await File.ReadAllTextAsync(districtsPath));
			districts = file?.Districts ?? new();
		}

		var caseItems = new List<(NpcMemory, string)>();
		var caseDir = Path.Combine(worldDir, "case");
		if (Directory.Exists(caseDir))
		{
			foreach (var path in Directory.GetFiles(caseDir, "*.json").OrderBy(p => p))
			{
				var file = JsonSerializer.Deserialize<CaseFile>(await File.ReadAllTextAsync(path));
				foreach (var item in file?.Items ?? new())
					caseItems.Add((item, $"case/{Path.GetFileName(path)}"));
			}
		}

		var homes = new List<Home>();
		var homesPath = Path.Combine(worldDir, "homes.json");
		if (File.Exists(homesPath))
			homes = JsonSerializer.Deserialize<HomeFile>(await File.ReadAllTextAsync(homesPath))?.Homes ?? new();

		var offstage = new List<NpcState>();
		var offstagePath = Path.Combine(worldDir, "offstage_people.json");
		if (File.Exists(offstagePath))
			offstage = JsonSerializer.Deserialize<OffstageFile>(await File.ReadAllTextAsync(offstagePath))?.People ?? new();

		var store = new KnowledgeStore(districts, caseItems)
			.WithHomes(homes)
			.WithOffstage(offstage)
			.WithFamiliarity(await Familiarity.LoadAsync(Path.Combine(worldDir, "familiarity.json")));
		Console.WriteLine($"  Knowledge loaded. {districts.Count} district card(s), {store.Items.Count} shared item(s), " +
			$"{homes.Count} home(s), {offstage.Count} offstage people.");
		return store;
	}
}
