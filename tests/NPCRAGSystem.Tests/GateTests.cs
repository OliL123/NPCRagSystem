using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;

namespace NPCRAGSystem.Tests;

public static class GateTests
{
	private static NpcState Npc(params string[] tags) => new()
	{
		Id = "leni", Name = "Leni", KnowledgeTags = tags.ToList(),
	};

	private static GateContext Ctx(NpcState npc, float trust = 0f, bool loose = false, params string[] flags) =>
		new(npc, new HashSet<string>(flags), trust, loose);

	private static NpcMemory Item(string id, Action<NpcMemory>? set = null)
	{
		var m = new NpcMemory { Id = id, Content = id };
		set?.Invoke(m);
		return m;
	}

	private static GateOutcome One(NpcMemory item, GateContext ctx) =>
		KnowledgeGate.Evaluate(item, ctx, out _);

	// Run with one own memory and score everything as highly relevant.
	private static GateResult RunShared(GateContext ctx, params NpcMemory[] shared) =>
		KnowledgeGate.Run(ctx, shared, _ => 1f);

	public static void All()
	{
		// ── Scope ──
		T.Run("shared item in scope via a district tag", () =>
			T.True(KnowledgeGate.InScope(Item("a", m => m.KnownBy = new() { "district:outer_ring" }), Npc("district:outer_ring")), "in scope"));
		T.Run("shared item out of scope for another district", () =>
			T.True(!KnowledgeGate.InScope(Item("a", m => m.KnownBy = new() { "district:inner_ward" }), Npc("district:outer_ring")), "out of scope"));
		T.Run("npc:<id> scopes to exactly that person", () =>
			T.True(KnowledgeGate.InScope(Item("a", m => m.KnownBy = new() { "npc:leni" }), Npc()), "own id"));
		T.Run("'everyone' reaches anyone", () =>
			T.True(KnowledgeGate.InScope(Item("a", m => m.KnownBy = new() { "everyone" }), Npc()), "everyone"));
		T.Run("out-of-scope shared items never reach the prompt", () =>
		{
			var r = RunShared(Ctx(Npc("district:outer_ring")), Item("ward", m => m.KnownBy = new() { "district:inner_ward" }));
			T.Eq(r.Known.Count + r.Guarded.Count + r.Doubted.Count, 0, "visible items");
		});

		// ── Disclosure ──
		T.Run("public: known to anyone", () =>
			T.Eq(One(Item("a"), Ctx(Npc())), GateOutcome.Known));
		T.Run("guarded, trusted: known", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Guarded; m.TrustRequired = 0.4f; }), Ctx(Npc(), trust: 0.5f)), GateOutcome.Known));
		T.Run("guarded, trust just short: held back", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Guarded; m.TrustRequired = 0.4f; }), Ctx(Npc(), trust: 0.3f)), GateOutcome.Guarded));
		// Held back, not hidden: a real person doesn't deny what they won't go into (user, 2026-12-02).
		T.Run("guarded, trust far short: held back, never hidden", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Guarded; m.TrustRequired = 0.4f; }), Ctx(Npc(), trust: 0.1f)), GateOutcome.Guarded));
		T.Run("guarded with a cover line, trust short: the cover instead", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Guarded; m.TrustRequired = 0.4f; m.Cover = "Had a bad patch."; }), Ctx(Npc(), trust: 0.1f)), GateOutcome.Hidden));
		T.Run("guarded, far short but loose lips: held back", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Guarded; m.TrustRequired = 0.4f; }), Ctx(Npc(), trust: 0.1f, loose: true)), GateOutcome.Guarded));
		T.Run("secret, trust short: hidden, never 'held back'", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Secret; m.TrustRequired = 0.9f; }), Ctx(Npc(), trust: 0.85f, loose: true)), GateOutcome.Hidden));
		T.Run("secret, trusted: known", () =>
			T.Eq(One(Item("a", m => { m.DisclosureValue = Disclosure.Secret; m.TrustRequired = 0.9f; }), Ctx(Npc(), trust: 0.95f)), GateOutcome.Known));

		// ── Flags ──
		T.Run("missing flag hides even a public item", () =>
			T.Eq(One(Item("a", m => m.RequiresFlags = new() { "rail.found" }), Ctx(Npc())), GateOutcome.Hidden));
		T.Run("held flag lets it through", () =>
			T.Eq(One(Item("a", m => m.RequiresFlags = new() { "rail.found" }), Ctx(Npc(), 0f, false, "rail.found")), GateOutcome.Known));
		T.Run("the scandal truth stays hidden before the finale, whatever the trust", () =>
		{
			var truth = Item("player.scandal.truth", m =>
			{
				m.DisclosureValue = Disclosure.Secret; m.TrustRequired = 0.9f;
				m.RequiresFlags = new() { "finale.confrontation" };
			});
			T.Eq(One(truth, Ctx(Npc(), trust: 1f, loose: true)), GateOutcome.Hidden, "before finale");
			T.Eq(One(truth, Ctx(Npc(), 1f, false, "finale.confrontation")), GateOutcome.Known, "at finale");
		});

		// ── Doubt ──
		T.Run("enough gaslighting doubt makes an item doubted", () =>
			T.Eq(One(Item("a", m => { m.CertaintyValue = 0.6f; m.Doubt = 0.3f; }), Ctx(Npc())), GateOutcome.Doubted));
		T.Run("a certain item shrugs off the same doubt", () =>
			T.Eq(One(Item("a", m => { m.CertaintyValue = 1f; m.Doubt = 0.3f; }), Ctx(Npc())), GateOutcome.Known));

		// ── Relevance and delivery ──
		T.Run("own memories are always candidates", () =>
		{
			var npc = Npc(); npc.WorldMemories.Add(Item("mine"));
			var r = KnowledgeGate.Run(Ctx(npc), Array.Empty<NpcMemory>(), _ => null);
			T.Eq(r.Known.Count, 1, "known");
		});
		T.Run("retrieved items need relevance", () =>
		{
			var shared = Item("fish", m => m.KnownBy = new() { "everyone" });
			var r = KnowledgeGate.Run(Ctx(Npc()), new[] { shared }, _ => null);
			T.Eq(r.Known.Count, 0, "known");
		});
		T.Run("only the top N retrieved items compete", () =>
		{
			var shared = Enumerable.Range(0, 6).Select(i => Item($"f{i}", m => m.KnownBy = new() { "everyone" })).ToArray();
			var r = KnowledgeGate.Run(Ctx(Npc()), shared, m => float.Parse(m.Id[1..]), retrievedCap: 2);
			T.Eq(string.Join(",", r.Known.Select(k => k.Id)), "f5,f4");
		});

		// ── Discovery ──
		T.Run("a clue is revealed when it's what the player asked about", () =>
		{
			var clue = Item("rail", m => { m.KnownBy = new() { "everyone" }; m.RevealsFlag = "rail.found"; });
			var r = KnowledgeGate.Run(Ctx(Npc()), new[] { clue }, _ => 0.9f, revealMin: 0.8f);
			T.Eq(r.Reveals.Count, 1, "reveals");
		});
		T.Run("not revealed when only loosely related", () =>
		{
			var clue = Item("rail", m => { m.KnownBy = new() { "everyone" }; m.RevealsFlag = "rail.found"; });
			var r = KnowledgeGate.Run(Ctx(Npc()), new[] { clue }, _ => 0.5f, revealMin: 0.8f);
			T.Eq(r.Reveals.Count, 0, "reveals");
		});
		T.Run("not revealed twice", () =>
		{
			var clue = Item("rail", m => { m.KnownBy = new() { "everyone" }; m.RevealsFlag = "rail.found"; });
			var r = KnowledgeGate.Run(Ctx(Npc(), 0f, false, "rail.found"), new[] { clue }, _ => 0.9f, revealMin: 0.8f);
			T.Eq(r.Reveals.Count, 0, "reveals");
		});
		T.Run("a guarded clue isn't revealed while held back", () =>
		{
			var clue = Item("rail", m =>
			{
				m.KnownBy = new() { "everyone" }; m.RevealsFlag = "rail.found";
				m.DisclosureValue = Disclosure.Guarded; m.TrustRequired = 0.4f;
			});
			var r = KnowledgeGate.Run(Ctx(Npc(), trust: 0.3f), new[] { clue }, _ => 0.9f, revealMin: 0.8f);
			T.Eq(r.Reveals.Count, 0, "reveals");
			T.Eq(r.Guarded.Count, 1, "guarded");
		});
	}
}
