using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.RAG.Pipeline;

namespace NPCRAGSystem.Tests;

// What actually lands in the persona text once the gate has run.
public static class PromptTests
{
	private static NpcState Keld(float trust, bool loose = false)
	{
		var n = new NpcState { Id = "keld", Name = "Keld", PersonaBase = "You are Keld, a mason." };
		n.PlayerRelationship.TrustPlayer = trust;
		if (loose) n.PhysicalState.Intoxication = 0.7f;
		n.WorldMemories.Add(new NpcMemory { Content = "I get hired most mornings." });
		n.WorldMemories.Add(new NpcMemory
		{
			Content = "Three weeks once without work, and the children small.",
			DisclosureValue = Disclosure.Guarded, TrustRequired = 0.4f,
		});
		n.WorldMemories.Add(new NpcMemory
		{
			Content = "I saw who went off the bridge.",
			DisclosureValue = Disclosure.Secret, TrustRequired = 0.9f,
		});
		return n;
	}

	public static void All()
	{
		T.Run("stranger: public known, guarded held back (not denied), secret hidden", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.1f));
			T.True(p.Contains("I get hired most mornings."), "public item missing");
			var held = p.IndexOf("[WHAT YOU'RE HOLDING BACK", StringComparison.Ordinal);
			T.True(held >= 0 && p.IndexOf("Three weeks", StringComparison.Ordinal) > held, "guarded item should be held back, not hidden or known");
			T.True(!p.Contains("bridge"), "secret leaked");
		});

		T.Run("nearly trusted: guarded item shown as held back", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.3f));
			var held = p.IndexOf("[WHAT YOU'RE HOLDING BACK", StringComparison.Ordinal);
			T.True(held >= 0, "no holding-back block");
			T.True(p.IndexOf("Three weeks", StringComparison.Ordinal) > held, "guarded item not under holding back");
			T.True(!p.Contains("bridge"), "secret leaked as held back");
		});

		T.Run("trusted: guarded item known, secret still hidden", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.5f));
			T.True(!p.Contains("HOLDING BACK"), "nothing should be held back");
			T.True(p.Contains("Three weeks"), "guarded item should be known");
			T.True(!p.Contains("bridge"), "secret leaked");
		});

		T.Run("the 'not listed, so you don't know it' rule is always there", () =>
		{
			var p = PersonaBuilder.Build(new NpcState { Id = "x", Name = "X" });
			T.True(p.Contains("you don't know it"), "rule missing");
		});

		T.Run("standing line follows the not-knowing rule", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.1f), standing: "You're working folk.");
			T.True(p.Contains("you don't know it") && p.Contains("You're working folk."), "standing missing");
		});

		T.Run("a clue being asked about is marked to be told", () =>
		{
			var n = new NpcState { Id = "leni", Name = "Leni", KnowledgeTags = new() { "district:outer_ring" } };
			var clue = new NpcMemory
			{
				Id = "rail", Content = "The east rail was already broken that night.",
				KnownBy = new() { "district:outer_ring" }, RevealsFlag = "rail.found",
			};
			var gate = KnowledgeGate.Run(new GateContext(n, new HashSet<string>(), 0f, false), new[] { clue }, _ => 0.9f, revealMin: 0.8f);
			var p = PersonaBuilder.Build(n, knowledge: gate);
			T.True(p.Contains("you'll tell them:) The east rail"), "reveal marker missing");
		});

		T.Run("a discovery is recorded once", () =>
		{
			var path = Path.Combine(Path.GetTempPath(), $"npcrag_test_{Guid.NewGuid():N}.json");
			try
			{
				var ps = new NPCRAGSystem.State.Managers.PlayerStateManager(path, new NPCRAGSystem.Domain.PlayerState());
				T.True(ps.RecordDiscoveryAsync("rail.found", "The rail was broken.", "Leni", 2).Result, "first record");
				T.True(!ps.RecordDiscoveryAsync("rail.found", "The rail was broken.", "Leni", 3).Result, "second record should be refused");
				T.Eq(ps.Journal.Count, 1, "journal entries");
				T.True(ps.Flags.Contains("rail.found"), "flag set");
			}
			finally { if (File.Exists(path)) File.Delete(path); }
		});

		// ── Rule-overlap cleanup ──
		T.Run("mood lines carry feeling, not length (code enforces length)", () =>
		{
			var n = new NpcState { Id = "x", Name = "X" };
			n.PhysicalState.Exhaustion = 0.9f; n.EmotionalState.Anger = 0.85f; n.EmotionalState.Grief = 0.85f;
			var block = PersonaBuilder.BuildCurrentState(n);
			foreach (var phrase in new[] { "few words", "keep it short", "chatty", "say much", "shorter than usual", "how much you say" })
				T.True(!block.Contains(phrase, StringComparison.OrdinalIgnoreCase), $"mood block still says '{phrase}'");
		});
		T.Run("trust lines describe familiarity only; privacy lives in the rules", () =>
		{
			var n = new NpcState { Id = "x", Name = "X" };
			n.PlayerRelationship.TrustPlayer = 0.1f;
			T.True(!PersonaBuilder.BuildCurrentState(n).Contains("private"), "trust line still mentions privacy");
		});
		T.Run("loose lips: holding-back header admits the guard is slipping", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.3f, loose: true));
			T.True(p.Contains("your guard is slipping"), "slipping header missing");
			T.True(!p.Contains("don't hint at the details"), "contradicting header still present");
		});
		T.Run("sober: holding back means admitting it plainly, never denying", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.3f));
			T.True(p.Contains("don't deny it") && p.Contains("leave the details out"), "normal header missing");
		});
		T.Run("one out-of-world line covers AIs and nonsense", () =>
			T.True(PersonaBuilder.CoreVoice.Contains("AIs") && PersonaBuilder.CoreVoice.Contains("nonsense"), "merged line missing"));

		T.Run("rumours are framed as word going round", () =>
		{
			var n = new NpcState { Id = "x", Name = "X" };
			n.WorldMemories.Add(new NpcMemory { Content = "The bridge is cursed.", Nature = MemoryNature.Rumour });
			T.True(PersonaBuilder.Build(n).Contains("Word going round"), "rumour framing missing");
		});
	}
}
