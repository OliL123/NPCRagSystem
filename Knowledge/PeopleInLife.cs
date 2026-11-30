using System.Text;
using System.Text.RegularExpressions;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// Builds the [PEOPLE IN YOUR LIFE] block (docs/design/knowledge_gate.md, section 12c): family and
// household always; anyone else only when they've come up by name. Without it the model was never
// told who an NPC's family is, and Keld, asked about his, invented a son.
public static class PeopleInLife
{
	// The relationships in play this turn, paired with the other person's record.
	// recentText = the player's line plus the last couple of turns, to catch people being talked about.
	public static List<(NpcRelationship Rel, NpcState Other)> InPlay(
		NpcState npc, Func<string, NpcState?> lookup, string recentText)
	{
		var result = new List<(NpcRelationship, NpcState)>();
		foreach (var r in npc.Relationships)
		{
			var other = lookup(r.NpcId);
			if (other == null) continue;
			if (RelationshipTypes.IsClose(r) || Mentioned(other, recentText))
				result.Add((r, other));
		}
		return result;
	}

	// Named in the text, by their first name, as a whole word.
	public static bool Mentioned(NpcState other, string text)
	{
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(other.Name)) return false;
		var first = other.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
		return Regex.IsMatch(text, $@"\b{Regex.Escape(first)}\b", RegexOptions.IgnoreCase);
	}

	// Their relationship notes, as knowledge items for the gate (always candidates while in play).
	public static IEnumerable<NpcMemory> Notes(IEnumerable<(NpcRelationship Rel, NpcState Other)> inPlay) =>
		inPlay.SelectMany(p => p.Rel.Notes ?? new());

	public static string Render(IEnumerable<(NpcRelationship Rel, NpcState Other)> inPlay)
	{
		var sb = new StringBuilder();
		foreach (var (r, other) in inPlay)
		{
			var close = RelationshipTypes.IsClose(r);
			var age = close && other.Age is > 0 ? $" ({other.Age})" : "";
			var what = Describe(r.Types);
			sb.Append($"- {other.Name}{age}{(what.Length > 0 ? ": " + what : "")}. {Feeling(r)}\n");
		}
		return sb.ToString();
	}

	private static string Describe(List<string>? types)
	{
		if (types is not { Count: > 0 }) return "";
		var parts = types.Select(t => t.ToLowerInvariant() switch
		{
			"answers_to" => "someone you answer to",
			"regular" => "a regular of yours",
			"contact" => "a contact of yours",
			"household" => "of your household",
			"kin" => "your kin",
			var w => $"your {w}",
		});
		return string.Join(" and ", parts);
	}

	private static string Feeling(NpcRelationship r)
	{
		var trust = r.Trust switch
		{
			>= 0.8f => "trust them completely",
			>= 0.5f => "trust them",
			>= 0.2f => "are wary of them",
			_ => "don't trust them",
		};
		var warmth = r.Warmth switch
		{
			null => null,
			>= 0.7f => "You care for them deeply",
			>= 0.3f => "You're fond of them",
			> -0.3f => null,
			> -0.7f => "You don't like them",
			_ => "You can't stand them",
		};
		return warmth == null ? $"You {trust}." : $"{warmth} and {trust}.";
	}
}
