using NPCRAGSystem.Configuration;
using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.State.Managers;

namespace NPCRAGSystem.Tests;

// Earned trust and gaslighting (State/Managers/PlayerTrust.cs; Data/World/trust.json).
public static class TrustTests
{
	private static readonly TrustRules Rules = new();   // the defaults, same as trust.json

	private static NpcState Npc(float trust = 0.1f, float gullibility = 0.5f) =>
		new() { Id = "keld", Name = "Keld",
			PlayerRelationship = new NpcPlayerRelationship { TrustPlayer = trust, Gullibility = gullibility } };

	private static bool Near(float a, float b) => Math.Abs(a - b) < 0.0001f;

	public static void All()
	{
		// ── Familiarity ──
		T.Run("each exchange earns a little trust, up to a daily limit", () =>
		{
			var n = Npc(0.1f);
			for (var i = 0; i < 10; i++) PlayerTrust.AddFamiliarity(n, 1, Rules);
			T.True(Near(n.PlayerRelationship.TrustPlayer, 0.15f), $"trust {n.PlayerRelationship.TrustPlayer}");
		});
		T.Run("coming back on a later day earns a bonus and a fresh allowance", () =>
		{
			var n = Npc(0.1f);
			PlayerTrust.AddFamiliarity(n, 1, Rules);
			var gained = PlayerTrust.AddFamiliarity(n, 3, Rules);
			T.True(Near(gained, 0.04f), $"gained {gained}");   // 0.03 bonus + 0.01 exchange
		});
		T.Run("talking alone stops at the ceiling and never lowers higher trust", () =>
		{
			var n = Npc(0.44f);
			PlayerTrust.AddFamiliarity(n, 1, Rules);
			PlayerTrust.AddFamiliarity(n, 1, Rules);
			T.True(Near(n.PlayerRelationship.TrustPlayer, 0.45f), $"trust {n.PlayerRelationship.TrustPlayer}");
			var high = Npc(0.8f);
			PlayerTrust.AddFamiliarity(high, 1, Rules);
			T.True(Near(high.PlayerRelationship.TrustPlayer, 0.8f), $"trust {high.PlayerRelationship.TrustPlayer}");
		});

		// ── Story events ──
		T.Run("a story event changes trust once, past the ceiling", () =>
		{
			var n = Npc(0.45f);
			n.TrustEvents = new() { new TrustEvent { Flag = "found_leni", Change = 0.3f, Note = "brought Leni home" } };
			var flags = new HashSet<string> { "found_leni" };
			T.Eq(PlayerTrust.ApplyEvents(n, flags).Count, 1);
			T.Eq(PlayerTrust.ApplyEvents(n, flags).Count, 0, "applied twice");
			T.True(Near(n.PlayerRelationship.TrustPlayer, 0.75f), $"trust {n.PlayerRelationship.TrustPlayer}");
		});
		T.Run("an event waits for its flag", () =>
		{
			var n = Npc(0.2f);
			n.TrustEvents = new() { new TrustEvent { Flag = "found_leni", Change = 0.3f } };
			T.Eq(PlayerTrust.ApplyEvents(n, new HashSet<string>()).Count, 0);
			T.True(Near(n.PlayerRelationship.TrustPlayer, 0.2f), "trust moved without the flag");
		});
		T.Run("accusing and lying cost trust", () =>
		{
			var n = Npc(0.5f);
			PlayerTrust.Accused(n, 1f, Rules);
			PlayerTrust.Lied(n, 1f, Rules);
			T.True(Near(n.PlayerRelationship.TrustPlayer, 0.30f), $"trust {n.PlayerRelationship.TrustPlayer}");
		});

		// ── Gaslighting ──
		NpcMemory Kids() => new() { Id = "m1", Content = "I have three sons and a daughter.",
			DisclosureValue = Disclosure.Public, Delivery = Delivery.Always };

		T.Run("a lie adds doubt and never erases the memory", () =>
		{
			var n = Npc(0.5f); var m = Kids(); n.WorldMemories.Add(m);
			var a = PlayerTrust.RaiseDoubt(n, m, 1f, "You've only got the one boy.", 1, Rules);
			T.True(n.WorldMemories.Contains(m), "memory was removed");
			// 0.35 × 1 × (0.5+0.5) × (0.5+0.5) × (1.5−1) = 0.175
			T.True(Near(m.Doubt, 0.175f), $"doubt {m.Doubt}");
			T.Eq(a.Outcome, "doubt raised");
			T.Eq(n.PlayerRelationship.GaslightingLog!.Count, 1);
		});
		T.Run("repeated lies build until they're no longer sure, and the gate says so", () =>
		{
			var n = Npc(0.5f); var m = Kids(); n.WorldMemories.Add(m);
			string last = "";
			for (var i = 0; i < 3; i++) last = PlayerTrust.RaiseDoubt(n, m, 1f, "One boy.", 1, Rules).Outcome;
			T.Eq(last, "no longer sure");
			var gate = KnowledgeGate.Run(new GateContext(n, new HashSet<string>(), 0.5f, false), Array.Empty<NpcMemory>(), _ => null);
			T.Eq(gate.Doubted.Count, 1);
			T.Eq(gate.Known.Count, 0);
		});
		T.Run("a gullible NPC and a trusted liar move faster; a shaky memory gives way sooner", () =>
		{
			var easy = Npc(0.9f, gullibility: 0.9f); var m1 = Kids(); m1.CertaintyValue = 0.7f; easy.WorldMemories.Add(m1);
			var hard = Npc(0.1f, gullibility: 0.1f); var m2 = Kids(); hard.WorldMemories.Add(m2);
			PlayerTrust.RaiseDoubt(easy, m1, 1f, "x", 1, Rules);
			PlayerTrust.RaiseDoubt(hard, m2, 1f, "x", 1, Rules);
			T.True(m1.Doubt > 4 * m2.Doubt, $"easy {m1.Doubt} vs hard {m2.Doubt}");
		});
		T.Run("core memories are immune, but the attempt is logged", () =>
		{
			var n = Npc(0.9f, gullibility: 1f); var m = Kids(); m.Core = true; n.WorldMemories.Add(m);
			var a = PlayerTrust.RaiseDoubt(n, m, 1f, "You have no children.", 1, Rules);
			T.Eq(m.Doubt, 0f);
			T.Eq(a.Outcome, "core: immune");
		});
		T.Run("doubt fades day by day until it's gone", () =>
		{
			var n = Npc(0.5f); var m = Kids(); n.WorldMemories.Add(m);
			PlayerTrust.RaiseDoubt(n, m, 1f, "x", 1, Rules);   // 0.175
			PlayerTrust.FadeDoubts(n, 2, Rules.Gaslighting.FadePerDay);
			T.True(Near(m.Doubt, 0.075f), $"after a day {m.Doubt}");
			PlayerTrust.FadeDoubts(n, 5, Rules.Gaslighting.FadePerDay);
			T.Eq(m.Doubt, 0f);
			T.Eq(m.DoubtDay, (int?)null);
		});
		T.Run("fading is worked out from the day, so recomputing it twice changes nothing", () =>
		{
			var n = Npc(0.5f); var m = Kids(); n.WorldMemories.Add(m);
			PlayerTrust.RaiseDoubt(n, m, 1f, "x", 1, Rules);
			PlayerTrust.FadeDoubts(n, 2, Rules.Gaslighting.FadePerDay);
			PlayerTrust.FadeDoubts(n, 2, Rules.Gaslighting.FadePerDay);
			T.True(Near(m.Doubt, 0.075f), $"doubt {m.Doubt}");
		});

		// ── Validator ──
		T.Run("a trust event on a flag nothing sets is an error", () =>
		{
			var n = Npc(); n.TrustEvents = new() { new TrustEvent { Flag = "never_set", Change = 0.2f } };
			var r = KnowledgeValidator.Validate(new[] { n }, new KnowledgeTagRegistry(new()), KnowledgeStore.Empty);
			T.True(r.Errors.Any(e => e.Contains("never_set")), string.Join(" | ", r.Errors));
		});
	}
}
