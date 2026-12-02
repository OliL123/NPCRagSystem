using System.Text.RegularExpressions;
using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// Checks the authored world against the knowledge-gate rules (spec section 9). Errors are things
// that would silently break the game (a typo'd tag means a witness knows nothing; a flag nothing
// can set makes a clue unreachable). Warnings are authoring smells.
public static class KnowledgeValidator
{
	// Flags set directly by game code rather than by an item's reveals_flag.
	public static readonly IReadOnlySet<string> ScriptedFlags =
		new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "gate_north_cleared" };

	public record Report(List<string> Errors, List<string> Warnings)
	{
		public bool Ok => Errors.Count == 0;
	}

	public static Report Validate(
		IReadOnlyList<NpcState> npcs,
		KnowledgeTagRegistry tags,
		KnowledgeStore store,
		Func<string, bool>? locationExists = null,
		Func<string, bool>? accentExists = null,
		LoreManifest? manifest = null,
		IReadOnlyCollection<string>? loreFiles = null)
	{
		var errors = new List<string>();
		var warnings = new List<string>();
		var npcIds = new HashSet<string>(npcs.Select(n => n.Id), StringComparer.OrdinalIgnoreCase);

		bool TagOk(string tag) =>
			tag.StartsWith("npc:", StringComparison.OrdinalIgnoreCase)
				? npcIds.Contains(tag[4..])
				: tags.IsKnown(tag);

		// Flags something can set: scripted ones plus every reveals_flag.
		var settable = new HashSet<string>(ScriptedFlags, StringComparer.OrdinalIgnoreCase);
		foreach (var m in AllItems(npcs, store))
			if (!string.IsNullOrWhiteSpace(m.Item.RevealsFlag)) settable.Add(m.Item.RevealsFlag);

		// NPC tags
		foreach (var npc in npcs)
		{
			if (npc.KnowledgeTags.Count == 0)
				warnings.Add($"{npc.Name} ({npc.Id}) has no knowledge_tags, so only their own memories can reach them.");
			foreach (var t in npc.KnowledgeTags.Where(t => !TagOk(t)))
				errors.Add($"{npc.Name} ({npc.Id}): unknown tag '{t}' in knowledge_tags.");
		}

		// Items
		var seenIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var (item, where, owner) in AllItems(npcs, store))
		{
			var label = $"{where}: '{Short(item)}'";

			if (owner == null)   // shared items need unique, meaningful ids; NPC memory ids are generated
			{
				if (string.IsNullOrWhiteSpace(item.Id)) errors.Add($"{label} has no id.");
				else if (!seenIds.TryAdd(item.Id, where)) errors.Add($"{label}: id '{item.Id}' is also used in {seenIds[item.Id]}.");
			}

			if (!Disclosure.IsValid(item.DisclosureValue))
				errors.Add($"{label}: disclosure '{item.DisclosureValue}' isn't public, guarded or secret.");
			if (!Delivery.IsValid(item.Delivery))
				errors.Add($"{label}: delivery '{item.Delivery}' isn't always or retrieved.");

			foreach (var t in item.KnownBy ?? new())
				if (!TagOk(t)) errors.Add($"{label}: unknown tag '{t}' in known_by.");

			// Shared knowledge nobody can ever say is dead weight (or a mistyped group).
			if (owner == null && item.KnownBy is { Count: > 0 }
				&& !npcs.Any(n => KnowledgeGate.InScope(item, n)))
				warnings.Add($"{label}: no NPC holds any of [{string.Join(", ", item.KnownBy)}], so nobody can say it.");

			foreach (var f in item.RequiresFlags ?? new())
				if (!settable.Contains(f))
					errors.Add($"{label}: requires flag '{f}', but nothing sets it, so it can never be told.");

			if (item.Disclosure != Disclosure.Public && item.TrustRequired <= 0f && (item.RequiresFlags?.Count ?? 0) == 0)
				warnings.Add($"{label}: {item.Disclosure} but needs no trust and no flags, so it behaves as public.");

			if (owner != null && RestatesPersona(item.Content, owner.PersonaBase))
				warnings.Add($"{label}: mostly restates {owner.Name}'s persona (say each fact once).");

			if (!string.IsNullOrWhiteSpace(item.Cover) && item.Disclosure == Disclosure.Public)
				warnings.Add($"{label}: has a cover line but is public, so the cover is never used.");
		}

		// World graph: people (world_graph.md, sections 3 and 8)
		var noPronouns = npcs.Where(n => n.Pronouns == null).ToList();
		if (noPronouns.Count > 0)
			warnings.Add($"{noPronouns.Count} NPC(s) have no pronouns, so they're written about as 'they': " +
				string.Join(", ", noPronouns.Take(8).Select(n => n.Id)) + (noPronouns.Count > 8 ? ", …" : "") + ".");
		foreach (var npc in npcs)
		{
			var who = $"{npc.Name} ({npc.Id})";
			if (!PeopleInLife.Pronoun.IsValid(npc.Pronouns))
				errors.Add($"{who}: pronouns '{npc.Pronouns}' isn't he, she or they.");
			if (npc.Home != null)
			{
				if (!store.Homes.TryGetValue(npc.Home, out var home))
					errors.Add($"{who}: home '{npc.Home}' isn't in homes.json.");
				else if (!string.IsNullOrEmpty(npc.HomeDoor) && !string.Equals(npc.HomeDoor, home.Place, StringComparison.OrdinalIgnoreCase))
					warnings.Add($"{who}: home_door '{npc.HomeDoor}' isn't where their home is ('{home.Place}').");
			}
			if (locationExists != null)
				foreach (var place in (npc.WorksAt ?? new()).Where(p => !locationExists(p)))
					errors.Add($"{who}: works_at '{place}' isn't in locations.json.");
			if (!npc.Alive && (npc.Schedule.Count > 0 || !string.IsNullOrEmpty(npc.HomeDoor)))
				warnings.Add($"{who} is dead but still has a schedule or a home_door.");
			if (npc.Talkativeness is < 1 or > 5)
				errors.Add($"{who}: talkativeness {npc.Talkativeness} isn't 1 to 5.");
			foreach (var ev in npc.TrustEvents ?? new())
			{
				if (!settable.Contains(ev.Flag))
					errors.Add($"{who}: trust event on flag '{ev.Flag}', but nothing sets that flag, so it never happens.");
				if (ev.Change is < -1f or > 1f || ev.Change == 0f)
					errors.Add($"{who}: trust event '{ev.Flag}' changes trust by {ev.Change}; use a non-zero value from -1 to 1.");
			}
		}
		// Public faces
		foreach (var face in npcs.Where(n => n.PublicFace == true))
		{
			if (string.IsNullOrWhiteSpace(face.About))
				warnings.Add($"{face.Name} ({face.Id}) is a public face with no 'about', so others only know them as 'someone everyone round here knows'.");
			foreach (var tag in (face.PublicFaceKnownBy ?? new()).Where(tg => !TagOk(tg)))
				errors.Add($"{face.Name} ({face.Id}): unknown tag '{tag}' in public_face_known_by.");
		}

		// Offstage people
		foreach (var o in store.Offstage.Values)
		{
			var who = $"offstage_people.json ({o.Id})";
			if (npcIds.Contains(o.Id)) errors.Add($"{who}: id is also an NPC's.");
			if (!PeopleInLife.Pronoun.IsValid(o.Pronouns)) errors.Add($"{who}: pronouns '{o.Pronouns}' isn't he, she or they.");
			if (o.Pronouns == null) warnings.Add($"{who}: no pronouns, so written about as 'they'.");
			if (o.Alive && string.IsNullOrWhiteSpace(o.Lives))
				warnings.Add($"{who}: no 'lives', so nobody can say where {o.Name} is.");
		}

		// Familiarity (who knows whose whereabouts)
		var fam = store.Familiarity;
		foreach (var (label, value) in new[] { ("default", fam.Default), ("same_home", fam.SameHome), ("public_face", fam.PublicFace) })
			if (!Familiarity.IsValid(value)) errors.Add($"familiarity.json: {label} '{value}' isn't none, routine or live.");
		var knownKinds = RelationshipTypes.AllWords.Select(RelationshipTypes.KindOf).ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (var (kind, value) in fam.ByKind)
		{
			if (!knownKinds.Contains(kind)) errors.Add($"familiarity.json: '{kind}' isn't a kind of tie.");
			if (!Familiarity.IsValid(value)) errors.Add($"familiarity.json: {kind} '{value}' isn't none, routine or live.");
		}

		foreach (var home in store.Homes.Values)
			if (locationExists != null && !locationExists(home.Place))
				errors.Add($"homes.json ({home.Id}): place '{home.Place}' isn't in locations.json.");

		// District cards
		foreach (var d in store.Districts)
		{
			if (!tags.IsKnown($"district:{d.Id}"))
				errors.Add($"districts.json: district '{d.Id}' has no 'district:{d.Id}' tag in knowledge_tags.json.");
			if (locationExists != null)
				foreach (var loc in d.LocationIds.Where(l => !locationExists(l)))
					errors.Add($"districts.json ({d.Id}): location '{loc}' isn't in locations.json.");
			if (accentExists != null && !string.IsNullOrEmpty(d.Speech) && !accentExists(d.Speech))
				errors.Add($"districts.json ({d.Id}): speech '{d.Speech}' isn't in accents.json.");
		}

		// Relationships (spec section 12c)
		var byId = npcs.ToDictionary(n => n.Id, StringComparer.OrdinalIgnoreCase);
		foreach (var o in store.Offstage.Values) byId.TryAdd(o.Id, o);
		var oneWay = 0;
		foreach (var npc in npcs)
			foreach (var r in npc.Relationships)
			{
				if (!byId.TryGetValue(r.NpcId, out var other))
				{
					errors.Add($"{npc.Name} ({npc.Id}): relationship with unknown NPC '{r.NpcId}'.");
					continue;
				}
				foreach (var t in (r.Types ?? new()).Where(t => !RelationshipTypes.IsKnown(t)))
					errors.Add($"{npc.Name} → {other.Name}: unknown relationship type '{t}'.");
				if (r.Warmth is < -1f or > 1f)
					errors.Add($"{npc.Name} → {other.Name}: warmth {r.Warmth} is outside -1 to 1.");
				if (r.Status is not (null or "current" or "former"))
					errors.Add($"{npc.Name} → {other.Name}: status '{r.Status}' isn't current or former.");
				if (!Disclosure.IsValid(r.DisclosureValue))
					errors.Add($"{npc.Name} → {other.Name}: disclosure '{r.DisclosureValue}' isn't public, guarded or secret.");
				if (!Familiarity.IsValid(r.Whereabouts))
					errors.Add($"{npc.Name} → {other.Name}: whereabouts '{r.Whereabouts}' isn't none, routine or live.");
				if (r.TrustRequired is < 0f or > 1f)
					errors.Add($"{npc.Name} → {other.Name}: trust_required {r.TrustRequired} is outside 0 to 1.");
				if (!string.IsNullOrWhiteSpace(r.Cover) && r.Disclosure == Disclosure.Public)
					warnings.Add($"{npc.Name} → {other.Name}: has a cover line but the tie is public, so it's never used.");

				if (other.Offstage) continue;   // offstage people have no links of their own
				var back = other.Relationships.FirstOrDefault(x => x.NpcId.Equals(npc.Id, StringComparison.OrdinalIgnoreCase));
				if (back == null) { oneWay++; continue; }

				if (r.Disclosure != Disclosure.Public && back.Disclosure == Disclosure.Public && back.Types is { Count: > 0 })
					warnings.Add($"{npc.Name} keeps {other.Name} {r.Disclosure}, but {other.Name}'s record tells anyone.");
				if (r.IsFormer != back.IsFormer && r.Types is { Count: > 0 } && back.Types is { Count: > 0 })
					warnings.Add($"{npc.Name} → {other.Name} is {(r.IsFormer ? "former" : "current")}, but the link back isn't.");

				// Family and household pairs must agree both ways, once both sides have types.
				foreach (var t in r.Types ?? new())
				{
					var reverse = RelationshipTypes.ReverseOf(t);
					if (reverse.Length == 0 || back.Types is not { Count: > 0 }) continue;
					if (!back.Types.Any(bt => RelationshipTypes.KindOf(bt) == reverse))
						errors.Add($"{npc.Name} lists {other.Name} as '{t}', but {other.Name}'s record has no matching {reverse} link back.");
				}
				if (r.Types is { Count: > 0 } && back.Types is not { Count: > 0 })
					warnings.Add($"{npc.Name} → {other.Name} has types, but {other.Name} → {npc.Name} doesn't yet.");
			}
		if (oneWay > 0)
			warnings.Add($"{oneWay} relationship link(s) are one-way (A lists B, B doesn't list A).");

		// Subjects nobody has any level in
		foreach (var field in tags.All.Where(t => t.StartsWith("field:", StringComparison.OrdinalIgnoreCase)))
			if (!npcs.Any(n => TagMatcher.LevelIn(field, n.KnowledgeTags) > 0))
				warnings.Add($"knowledge_tags.json: nobody has a level in '{field}'.");

		// Lore manifest
		if (manifest != null)
			foreach (var (file, entry) in manifest.Files)
			{
				if (loreFiles != null && !loreFiles.Contains(file, StringComparer.OrdinalIgnoreCase))
					errors.Add($"lore_manifest.json: '{file}' isn't in Data/Lore.");
				foreach (var t in entry.KnownBy.Where(t => !TagOk(t)))
					errors.Add($"lore_manifest.json ({file}): unknown tag '{t}'.");
				if (entry.KnownBy.Count > 0 && !npcs.Any(n => TagMatcher.Best(entry.KnownBy, n.EffectiveTags()) == ScopeLevel.Full))
					warnings.Add($"lore_manifest.json: no NPC holds any of [{string.Join(", ", entry.KnownBy)}], so nobody draws on '{file}'.");
			}

		return new Report(errors, warnings);
	}

	public static void Print(Report report, bool includeWarnings = true)
	{
		var colour = Console.ForegroundColor;
		Console.ForegroundColor = report.Ok ? ConsoleColor.DarkGray : ConsoleColor.Red;
		Console.WriteLine($"[validate] {report.Errors.Count} error(s), {report.Warnings.Count} warning(s).");
		foreach (var e in report.Errors) Console.WriteLine($"  ERROR  {e}");
		Console.ForegroundColor = ConsoleColor.DarkYellow;
		if (includeWarnings) foreach (var w in report.Warnings) Console.WriteLine($"  warn   {w}");
		Console.ForegroundColor = colour;
	}

	private static IEnumerable<(NpcMemory Item, string Where, NpcState? Owner)> AllItems(
		IReadOnlyList<NpcState> npcs, KnowledgeStore store)
	{
		foreach (var npc in npcs)
			foreach (var m in npc.WorldMemories)
				yield return (m, $"{npc.Name} ({npc.Id})", npc);
		foreach (var m in store.Items)
			yield return (m, store.SourceOf.TryGetValue(m.Id, out var s) ? s : "shared", null);
	}

	private static string Short(NpcMemory m) =>
		m.Content.Length <= 50 ? m.Content : m.Content[..50] + "…";

	// The review's duplication check: most of a memory's key words already appear in the persona.
	private static readonly HashSet<string> Stop = new(StringComparer.OrdinalIgnoreCase)
	{
		"the","a","an","and","or","but","of","to","in","on","at","for","with","i","you","he","she","it",
		"is","was","are","be","my","your","his","her","that","this","they","them","not","do","does","did",
		"have","has","had","as","so","if","from","by","me","we","our",
	};

	public static bool RestatesPersona(string memory, string persona)
	{
		static HashSet<string> Words(string s) => Regex.Matches(s.ToLowerInvariant(), "[a-z']+")
			.Select(m => m.Value).Where(w => w.Length > 2 && !Stop.Contains(w)).ToHashSet();
		var mw = Words(memory);
		if (mw.Count < 4) return false;
		var pw = Words(persona);
		return mw.Count(pw.Contains) / (float)mw.Count >= 0.6f;
	}
}
