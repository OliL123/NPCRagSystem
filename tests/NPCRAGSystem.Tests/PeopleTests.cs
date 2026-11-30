using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.RAG.Pipeline;

namespace NPCRAGSystem.Tests;

// Relationships and the [PEOPLE IN YOUR LIFE] block (spec section 12c).
public static class PeopleTests
{
	private static Dictionary<string, NpcState> Family()
	{
		var keld = new NpcState { Id = "keld", Name = "Keld", Age = 42 };
		var rulvra = new NpcState { Id = "rulvra", Name = "Rulvra", Age = 45 };
		var leni = new NpcState { Id = "leni", Name = "Leni", Age = 15 };
		var raimon = new NpcState { Id = "raimon", Name = "Raimon", Age = 38 };
		keld.Relationships.Add(new NpcRelationship
		{
			NpcId = "rulvra", Types = new() { "wife" }, Warmth = 0.9f, Trust = 0.95f,
			Notes = new() { new NpcMemory { Content = "Rulvra is a nanny at House Corruthis.", DisclosureValue = Disclosure.Guarded, TrustRequired = 0.4f } },
		});
		keld.Relationships.Add(new NpcRelationship { NpcId = "leni", Types = new() { "daughter" }, Warmth = 0.95f, Trust = 0.92f });
		keld.Relationships.Add(new NpcRelationship { NpcId = "raimon", Types = new() { "contact" }, Warmth = -0.4f, Trust = 0.3f });
		rulvra.Relationships.Add(new NpcRelationship { NpcId = "keld", Types = new() { "husband" }, Trust = 0.9f });
		leni.Relationships.Add(new NpcRelationship { NpcId = "keld", Types = new() { "father" }, Trust = 0.9f });
		return new() { ["keld"] = keld, ["rulvra"] = rulvra, ["leni"] = leni, ["raimon"] = raimon };
	}

	private static List<(NpcRelationship, NpcState)> InPlay(Dictionary<string, NpcState> f, string text) =>
		PeopleInLife.InPlay(f["keld"], id => f.GetValueOrDefault(id), text);

	public static void All()
	{
		T.Run("family is always in play; others only when named", () =>
		{
			var f = Family();
			T.Eq(string.Join(",", InPlay(f, "Morning.").Select(p => p.Item2.Name)), "Rulvra,Leni");
			T.Eq(string.Join(",", InPlay(f, "Seen Raimon about?").Select(p => p.Item2.Name)), "Rulvra,Leni,Raimon");
		});
		T.Run("names match as whole words only", () =>
		{
			var f = Family();
			T.True(!InPlay(f, "Raimondo's stall").Any(p => p.Item2.Name == "Raimon"), "partial name matched");
		});
		T.Run("family lines carry age, type and feeling", () =>
		{
			var block = PeopleInLife.Render(InPlay(Family(), ""));
			T.True(block.Contains("Leni (15): your daughter. You care for them deeply and trust them completely."), block);
		});
		T.Run("dislike is said plainly; no age for non-family", () =>
		{
			var block = PeopleInLife.Render(InPlay(Family(), "Raimon"));
			T.True(block.Contains("Raimon: a contact of yours. You don't like them and are wary of them."), block);
		});
		T.Run("relationship notes go through the gate (guarded hidden from a stranger)", () =>
		{
			var f = Family();
			var people = InPlay(f, "");
			var stranger = KnowledgeGate.Run(new GateContext(f["keld"], new HashSet<string>(), 0.1f, false),
				Array.Empty<NpcMemory>(), _ => null, ownExtras: PeopleInLife.Notes(people));
			var friend = KnowledgeGate.Run(new GateContext(f["keld"], new HashSet<string>(), 0.6f, false),
				Array.Empty<NpcMemory>(), _ => null, ownExtras: PeopleInLife.Notes(people));
			T.Eq(stranger.Known.Count, 0, "stranger sees the note");
			T.Eq(friend.Known.Count, 1, "friend should see the note");
		});
		T.Run("the people block reaches the persona", () =>
		{
			var f = Family();
			var gate = KnowledgeGate.Run(new GateContext(f["keld"], new HashSet<string>(), 0.1f, false), Array.Empty<NpcMemory>(), _ => null);
			gate.People = PeopleInLife.Render(InPlay(f, ""));
			var p = PersonaBuilder.Build(f["keld"], knowledge: gate);
			T.True(p.Contains("[PEOPLE IN YOUR LIFE]") && p.Contains("Rulvra (45): your wife"), "people block missing");
		});

		// ── Validator ──
		var tags = new KnowledgeTagRegistry(new());
		T.Run("matching family pairs pass", () =>
		{
			var r = KnowledgeValidator.Validate(Family().Values.ToList(), tags, KnowledgeStore.Empty);
			T.True(!r.Errors.Any(e => e.Contains("matching")), string.Join(" | ", r.Errors));
		});
		T.Run("a mismatched family pair is an error", () =>
		{
			var f = Family();
			f["rulvra"].Relationships[0].Types = new() { "sister" };
			var r = KnowledgeValidator.Validate(f.Values.ToList(), tags, KnowledgeStore.Empty);
			T.True(r.Errors.Any(e => e.Contains("Rulvra") && e.Contains("wife")), "expected a mismatch error");
		});
		T.Run("an unknown relationship word is an error", () =>
		{
			var f = Family();
			f["keld"].Relationships[0].Types = new() { "missus" };
			var r = KnowledgeValidator.Validate(f.Values.ToList(), tags, KnowledgeStore.Empty);
			T.True(r.Errors.Any(e => e.Contains("missus")), "expected an unknown-type error");
		});
		T.Run("one-way links are counted as a warning", () =>
		{
			var r = KnowledgeValidator.Validate(Family().Values.ToList(), tags, KnowledgeStore.Empty);
			T.True(r.Warnings.Any(w => w.Contains("one-way")), "expected a one-way warning (Keld → Raimon)");
		});
	}
}
