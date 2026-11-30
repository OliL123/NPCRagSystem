namespace NPCRAGSystem.Knowledge;

// How well someone could know an item: not at all, by half (one level short in a subject), or fully.
public enum ScopeLevel { None = 0, Hazy = 1, Full = 2 }

// Matches an item's known_by requirements against the tags an NPC holds.
//
// Plain tags match exactly ("district:outer_ring", "group:prophets").
// Subject tags carry a level (docs/design/knowledge_gate.md, section 12b):
//   held by an NPC:     field:medicine:3      (1 everyday, 2 trained, 3 expert)
//   asked for by items: field:medicine>=2     (or field:medicine, meaning >=1)
// At or above the level: Full. Exactly one level short (and at least level 1): Hazy. Else None.
public static class TagMatcher
{
	public const int MinLevel = 1;
	public const int MaxLevel = 3;

	// "field:medicine:3" → ("field:medicine", 3)
	public static bool TryParseHeld(string tag, out string field, out int level)
	{
		field = ""; level = 0;
		if (!tag.StartsWith("field:", StringComparison.OrdinalIgnoreCase)) return false;
		var i = tag.LastIndexOf(':');
		if (i <= "field:".Length - 1 || !int.TryParse(tag[(i + 1)..], out level)) return false;
		field = tag[..i];
		return true;
	}

	// "field:medicine>=2" → ("field:medicine", 2); "field:medicine" → ("field:medicine", 1)
	public static bool TryParseRequirement(string req, out string field, out int min)
	{
		field = ""; min = 0;
		if (!req.StartsWith("field:", StringComparison.OrdinalIgnoreCase)) return false;
		var i = req.IndexOf(">=", StringComparison.Ordinal);
		if (i < 0)
		{
			if (req.Count(c => c == ':') != 1) return false;   // "field:x:3" is a held tag, not a requirement
			field = req; min = MinLevel;
			return true;
		}
		field = req[..i];
		return int.TryParse(req[(i + 2)..], out min);
	}

	// The NPC's level in a subject (0 if they hold none). Highest wins if listed twice.
	public static int LevelIn(string field, IEnumerable<string> held)
	{
		var best = 0;
		foreach (var t in held)
			if (TryParseHeld(t, out var f, out var lvl) && f.Equals(field, StringComparison.OrdinalIgnoreCase))
				best = Math.Max(best, lvl);
		return best;
	}

	public static ScopeLevel Match(string requirement, IReadOnlySet<string> held)
	{
		if (TryParseRequirement(requirement, out var field, out var min))
		{
			var level = LevelIn(field, held);
			if (level >= min) return ScopeLevel.Full;
			if (level >= MinLevel && level == min - 1) return ScopeLevel.Hazy;
			return ScopeLevel.None;
		}
		return held.Contains(requirement) ? ScopeLevel.Full : ScopeLevel.None;
	}

	// Best match across a known_by list: one full match is enough.
	public static ScopeLevel Best(IEnumerable<string> requirements, IReadOnlySet<string> held)
	{
		var best = ScopeLevel.None;
		foreach (var r in requirements)
		{
			var m = Match(r, held);
			if (m > best) best = m;
			if (best == ScopeLevel.Full) break;
		}
		return best;
	}
}
