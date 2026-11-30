using System.Text;
using System.Text.RegularExpressions;
using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// Builds the [PEOPLE IN YOUR LIFE] block from the world graph (docs/design/world_graph.md,
// section 5). Nobody is always in it: a person comes in when the conversation needs them, and
// every sentence about them (age, where they live, he/she, late, former) is a lookup, not a guess.
public static class PeopleInLife
{
	// Why someone is in the prompt this turn.
	public enum Why { Named, Aimed, General, Carried }

	// PublicFace: the NPC knows of them as a public face (an innkeeper, a gate guard). A public face
	// with no personal tie has a bare relationship with no types.
	public sealed record Person(NpcRelationship Rel, NpcState Other, Why Why, bool PublicFace = false);

	// What this turn gives us to decide with.
	//   RecentText  — the player's line plus the last two exchanges (for names)
	//   PlayerLine  — the player's line alone (for relation words)
	//   GeneralByMeaning — the pipeline's meaning check said this line is about family
	//   Carried     — ids brought in last turn by a signal, kept for one more turn
	public sealed record Signals(
		string RecentText,
		string PlayerLine = "",
		bool GeneralByMeaning = false,
		IReadOnlySet<string>? Carried = null);

	// publicFaces: the public faces this NPC knows of (KnowsOf), brought in when named.
	public static List<Person> InPlay(NpcState npc, Func<string, NpcState?> lookup, Signals s, PeopleTopics topics,
		IEnumerable<NpcState>? publicFaces = null)
	{
		var faces = (publicFaces ?? Enumerable.Empty<NpcState>())
			.Where(f => !f.Id.Equals(npc.Id, StringComparison.OrdinalIgnoreCase))
			.ToDictionary(f => f.Id, StringComparer.OrdinalIgnoreCase);
		var result = InPlayTies(npc, lookup, s, topics)
			.Select(p => faces.ContainsKey(p.Other.Id) ? p with { PublicFace = true } : p)
			.ToList();
		var have = result.Select(p => p.Other.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (var face in faces.Values.Where(f => !have.Contains(f.Id)))
		{
			Why? why = Mentioned(face, s.RecentText) ? Why.Named
				: s.Carried?.Contains(face.Id) == true ? Why.Carried
				: null;
			if (why != null) result.Add(new Person(new NpcRelationship { NpcId = face.Id }, face, why.Value, PublicFace: true));
		}
		return result;
	}

	// Does this NPC know of that public face? Anyone holding one of the face's public_face_known_by
	// tags, or by default one of the face's own district tags.
	public static bool KnowsOf(NpcState self, NpcState face)
	{
		if (face.PublicFace != true || face.Offstage) return false;
		var by = face.PublicFaceKnownBy is { Count: > 0 }
			? face.PublicFaceKnownBy
			: face.KnowledgeTags.Where(t => t.StartsWith("district:", StringComparison.OrdinalIgnoreCase)).ToList();
		var mine = self.EffectiveTags();
		return by.Any(mine.Contains);
	}

	private static List<Person> InPlayTies(NpcState npc, Func<string, NpcState?> lookup, Signals s, PeopleTopics topics)
	{
		var aimed = topics.AimedKinds(s.PlayerLine);
		var general = s.GeneralByMeaning || topics.AsksGenerally(s.PlayerLine);
		var generalKinds = general ? topics.GeneralKinds() : new HashSet<string>();

		var result = new List<Person>();
		foreach (var r in npc.Relationships)
		{
			var other = lookup(r.NpcId);
			if (other == null) continue;
			var kinds = RelationshipTypes.KindsOf(r).ToList();
			var isPublic = r.Disclosure == Disclosure.Public;

			Why? why =
				Mentioned(other, s.RecentText) ? Why.Named
				: kinds.Any(aimed.Contains) ? Why.Aimed
				// A general question never brings in a guarded or secret tie.
				: isPublic && kinds.Any(generalKinds.Contains) ? Why.General
				: s.Carried?.Contains(other.Id) == true ? Why.Carried
				: null;
			if (why != null) result.Add(new Person(r, other, why.Value));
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

	// ── Whether the player may know the tie ─────────────────────────────────────
	public enum TieView { Open, HoldingBack, Hidden }

	// How an NPC treats one tie with this player. Works like the knowledge gate: public or trusted
	// → open; guarded and nearly trusted (or loose lips) → held back; otherwise hidden.
	public sealed record TieContext(
		float Trust,
		bool LooseLips = false,
		float NearMargin = 0.15f,
		float GuardedTrust = 0.4f,
		float SecretTrust = 0.85f,
		Func<string, KnowledgeStore.Home?>? Home = null,
		// Where this person can be found, at the depth the NPC knows (Familiarity + Whereabouts).
		Func<Person, string?>? WhereaboutsOf = null);

	public static TieView View(NpcRelationship r, TieContext c)
	{
		var disclosure = r.Disclosure;
		if (disclosure == Disclosure.Public) return TieView.Open;
		var required = r.TrustRequired ?? (disclosure == Disclosure.Secret ? c.SecretTrust : c.GuardedTrust);
		if (c.Trust >= required) return TieView.Open;
		if (disclosure == Disclosure.Guarded && (c.Trust >= required - c.NearMargin || c.LooseLips))
			return TieView.HoldingBack;
		return TieView.Hidden;
	}

	// Notes of the people in play, as knowledge items for the gate. A hidden tie's notes stay out:
	// they're about the relationship itself.
	public static IEnumerable<NpcMemory> Notes(IEnumerable<Person> people, TieContext c) =>
		people.Where(p => View(p.Rel, c) != TieView.Hidden).SelectMany(p => p.Rel.Notes ?? new());

	// The kinds of tie in the prompt, for the reply check.
	public static HashSet<string> KindsShown(IEnumerable<Person> people, TieContext c) =>
		people.Where(p => View(p.Rel, c) != TieView.Hidden)
			.SelectMany(p => RelationshipTypes.KindsOf(p.Rel))
			.ToHashSet(StringComparer.OrdinalIgnoreCase);

	// ── Rendering ────────────────────────────────────────────────────────────────
	public static string Render(NpcState self, IEnumerable<Person> people, TieContext c)
	{
		var sb = new StringBuilder();
		var list = people.ToList();

		// Where the NPC lives comes first: without it, "lives with you" has nothing to anchor to, and
		// the model placed Keld's whole family at the one address it was given (his wife's).
		var myHome = self.Home != null ? c.Home?.Invoke(self.Home) : null;
		if (myHome != null && list.Any(p => RelationshipTypes.IsClose(p.Rel) && View(p.Rel, c) != TieView.Hidden))
			sb.Append($"- You live at {myHome.Label}.\n");

		// Counts are done here, not by the model: given four children listed, it said "two boys, two girls".
		var children = list.Where(p => RelationshipTypes.KindsOf(p.Rel).Contains("child") && View(p.Rel, c) != TieView.Hidden).ToList();
		if (children.Count >= 2)
			sb.Append($"- You have {Count(children.Count)} children: {ChildSummary(children)}.\n");

		// Household first, then everyone else, in the order they're recorded.
		foreach (var p in list.OrderBy(p => SharesHome(self, p.Other) ? 0 : 1))
		{
			var line = Line(self, p, c);
			if (line != null) sb.Append(line).Append('\n');
		}
		return sb.ToString();
	}

	private static string? Line(NpcState self, Person p, TieContext c)
	{
		var (r, other) = (p.Rel, p.Other);
		var pro = Pronoun.Of(other);

		switch (View(r, c))
		{
			case TieView.Hidden:
				// Say what they say instead. Without a cover line, only someone the player named is
				// mentioned at all, and with nothing about what they are to the NPC.
				var asked = p.Why == Why.Named
					? $"If {other.FirstName()} comes up"
					: $"If you're asked about a {(r.Types?.FirstOrDefault() ?? "person").Replace('_', ' ')}";
				if (!string.IsNullOrWhiteSpace(r.Cover))
					return $"- {asked}, you say something like: \"{r.Cover.Trim()}\" Say no more than that.";
				return p.Why == Why.Named
					? $"- {other.Name}: you know {pro.Object}, but what {pro.Subject} is to you is private, and you won't discuss it with this person."
					: null;

			case TieView.HoldingBack:
				return $"- {Who(other, r)}, {Describe(r, other)}. {Feeling(r, other)} " +
				       $"You'd rather not tell this person what {pro.Subject} {pro.Be} to you yet.";

			default:
				var parts = new List<string> { $"- {Who(other, r)}, {Describe(r, other, p.PublicFace)}." };
				var where = Where(self, r, other, c);
				if (where.Length > 0) parts.Add(where);
				// A public face you've no tie with: no feelings to report.
				if (r.Types is { Count: > 0 }) parts.Add(Feeling(r, other));
				var found = c.WhereaboutsOf?.Invoke(p);
				if (!string.IsNullOrWhiteSpace(found)) parts.Add(found);
				return string.Join(" ", parts.Where(x => x.Length > 0));
		}
	}

	private static string FirstName(this NpcState n) =>
		n.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? n.Name;

	// Close ties carry an age: you know how old your daughter is.
	private static string Who(NpcState other, NpcRelationship r) =>
		RelationshipTypes.IsClose(r) && other.Age is > 0 && other.Alive ? $"{other.Name} ({other.Age})" : other.Name;

	private static string Describe(NpcRelationship r, NpcState other, bool publicFace = false)
	{
		var about = string.IsNullOrWhiteSpace(other.About) ? "" : other.About.Trim();
		if (r.Types is not { Count: > 0 })
			return about.Length > 0 ? about : publicFace ? "someone everyone round here knows" : "someone you know";
		var prefix = !other.Alive ? "late " : r.IsFormer ? "former " : "";
		var parts = r.Types.Select(t => t.ToLowerInvariant() switch
		{
			"answers_to" => r.IsFormer ? "someone you used to answer to" : "someone you answer to",
			"regular" => $"a {prefix}regular of yours",
			"contact" => $"a {prefix}contact of yours",
			"client" => $"a {prefix}client of yours",
			"household" => r.IsFormer ? "once of your household" : "of your household",
			"kin" => "your kin",
			"protege" => $"your {prefix}protégé",
			var w => $"your {prefix}{w}",
		});
		return string.Join(" and ", parts) + (about.Length > 0 ? $", {about}" : "");
	}

	// Where a close relation lives, from the graph: with you, or at their home.
	private static string Where(NpcState self, NpcRelationship r, NpcState other, TieContext c)
	{
		if (!RelationshipTypes.IsClose(r)) return "";
		var pro = Pronoun.Of(other);
		if (!other.Alive) return $"{pro.SubjectCap} {pro.Has} died.";
		if (string.IsNullOrEmpty(other.Home))
			return string.IsNullOrWhiteSpace(other.Lives) ? "" : $"{pro.SubjectCap} {pro.Live} {other.Lives.Trim().TrimEnd('.')}.";
		if (SharesHome(self, other))
			return $"{pro.SubjectCap} {pro.Live} with you.";
		var home = c.Home?.Invoke(other.Home);
		return home != null && home.Label.Length > 0 ? $"{pro.SubjectCap} {pro.Live} away from you, at {home.Label}." : "";
	}

	private static string Count(int n) => n switch
	{
		1 => "one", 2 => "two", 3 => "three", 4 => "four", 5 => "five",
		6 => "six", 7 => "seven", 8 => "eight", 9 => "nine", 10 => "ten", _ => n.ToString(),
	};

	// "three sons (Emrek, Solem and Brek) and a daughter (Leni)", from the type words.
	private static string ChildSummary(List<Person> children)
	{
		string Word(Person p) => p.Rel.Types!.FirstOrDefault(t => RelationshipTypes.KindOf(t) == "child")!.ToLowerInvariant();
		string Names(IEnumerable<Person> g)
		{
			var n = g.Select(p => p.Other.FirstName()).ToList();
			return n.Count == 1 ? n[0] : string.Join(", ", n.Take(n.Count - 1)) + " and " + n[^1];
		}
		var groups = children.GroupBy(Word).Select(g =>
			g.Count() == 1 ? $"a {g.Key} ({Names(g)})" : $"{Count(g.Count())} {g.Key}s ({Names(g)})").ToList();
		return groups.Count == 1 ? groups[0] : string.Join(", ", groups.Take(groups.Count - 1)) + " and " + groups[^1];
	}

	private static bool SharesHome(NpcState self, NpcState other) =>
		!string.IsNullOrEmpty(self.Home) && string.Equals(other.Home, self.Home, StringComparison.OrdinalIgnoreCase);

	private static string Feeling(NpcRelationship r, NpcState other)
	{
		var o = Pronoun.Of(other).Object;
		var warmth = r.Warmth switch
		{
			null => null,
			>= 0.7f => $"You care for {o} deeply",
			>= 0.3f => $"You're fond of {o}",
			> -0.3f => null,
			> -0.7f => $"You don't like {o}",
			_ => $"You can't stand {o}",
		};
		if (!other.Alive) return warmth == null ? "" : warmth + ".";
		var trust = r.Trust switch
		{
			>= 0.8f => $"trust {o} completely",
			>= 0.5f => $"trust {o}",
			>= 0.2f => $"are wary of {o}",
			_ => $"don't trust {o}",
		};
		return warmth == null ? $"You {trust}." : $"{warmth} and {trust}.";
	}

	// he / she / they, from the person's record. Unset → they.
	public sealed record Pronoun(string Subject, string Object, string Be, string Live, string Has)
	{
		public string SubjectCap => char.ToUpperInvariant(Subject[0]) + Subject[1..];

		private static readonly Pronoun He = new("he", "him", "is", "lives", "has");
		private static readonly Pronoun She = new("she", "her", "is", "lives", "has");
		private static readonly Pronoun They = new("they", "them", "are", "live", "have");

		public static Pronoun Of(NpcState n) => n.Pronouns?.Trim().ToLowerInvariant() switch
		{
			"he" => He,
			"she" => She,
			_ => They,
		};

		public static bool IsValid(string? value) => value is null or "he" or "she" or "they";
	}
}
