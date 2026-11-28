using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.RAG.Pipeline;

namespace NPCRAGSystem.Tests;

// What actually lands in the persona text once the gate has run.
public static class PromptTests
{
	private static NpcState Keld(float trust)
	{
		var n = new NpcState { Id = "keld", Name = "Keld", PersonaBase = "You are Keld, a mason." };
		n.PlayerRelationship.TrustPlayer = trust;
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
		T.Run("stranger: public known, guarded hidden, secret hidden", () =>
		{
			var p = PersonaBuilder.Build(Keld(0.1f));
			T.True(p.Contains("I get hired most mornings."), "public item missing");
			T.True(!p.Contains("Three weeks"), "guarded item leaked to a stranger");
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

		T.Run("rumours are framed as word going round", () =>
		{
			var n = new NpcState { Id = "x", Name = "X" };
			n.WorldMemories.Add(new NpcMemory { Content = "The bridge is cursed.", Nature = MemoryNature.Rumour });
			T.True(PersonaBuilder.Build(n).Contains("Word going round"), "rumour framing missing");
		});
	}
}
