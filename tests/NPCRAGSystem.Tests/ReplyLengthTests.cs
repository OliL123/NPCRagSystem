using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.RAG.Pipeline;
using NPCRAGSystem.Utils;

namespace NPCRAGSystem.Tests;

public static class ReplyLengthTests
{
	public static NpcState Npc(Action<NpcState>? set = null)
	{
		var n = new NpcState { Id = "test_npc", Name = "Test" };
		set?.Invoke(n);
		return n;
	}

	public static void All()
	{
		T.Run("cap 1 keeps the first sentence", () =>
			T.Eq(SentenceLimiter.Trim("I am. Sicart, at your service.", 1), "I am."));
		T.Run("ellipsis then lowercase is one sentence", () =>
			T.Eq(SentenceLimiter.Trim("Well... maybe. Go on.", 1), "Well... maybe."));
		T.Run("punctuation inside an action beat doesn't count", () =>
			T.Eq(SentenceLimiter.Trim("*glances up. slowly* I am here. Go.", 1), "*glances up. slowly* I am here."));
		T.Run("closing quote stays with its sentence", () =>
			T.Eq(SentenceLimiter.Trim("He said \"no.\" Then left.", 1), "He said \"no.\""));
		T.Run("text within the limit is unchanged", () =>
			T.Eq(SentenceLimiter.Trim("One. Two.", 3), "One. Two."));
		T.Run("a decimal isn't a sentence end", () =>
			T.Eq(SentenceLimiter.Trim("It costs 3.5 marks. Pay up.", 1), "It costs 3.5 marks."));
		T.Run("streaming: a trailing full stop is undecided", () =>
			T.Eq(SentenceLimiter.EndOfSentences("I am.", 1, atEnd: false), -1));
		T.Run("streaming: decided once the next word arrives", () =>
			T.Eq(SentenceLimiter.EndOfSentences("I am. S", 1, atEnd: false), 5));
		T.Run("question and exclamation marks end sentences", () =>
			T.Eq(SentenceLimiter.Trim("Who? Me! Never.", 2), "Who? Me!"));

		T.Run("exhausted NPC: 1 sentence", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Exhaustion = 0.9f)), 1));
		T.Run("furious NPC: 1 sentence", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.EmotionalState.Anger = 0.85f)), 1));
		T.Run("wary NPC: 2 sentences", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.EmotionalState.Suspicion = 0.65f)), 2));
		T.Run("ordinary exchange: 4 sentences", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(), playerLine: "Morning. Any work going today?"), 4));
		T.Run("invited to tell something: room for a speech", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(), playerLine: "Tell me about the night of the fire."), 8));
		T.Run("'why' counts as an invitation", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(), playerLine: "Why did you leave the Collegium?"), 8));
		T.Run("a passion coming up: room for a speech", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.Passions.Add("stonework and old masonry")), playerLine: "Is that masonry original?"), 8));
		T.Run("a passion's common words don't count ('that' isn't a passion)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.Passions.Add("the small dignities that keep people going")),
				playerLine: "My sister has a fever that will not break."), 4));
		T.Run("a passion's real words still count", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.Passions.Add("the soup kitchen and the people who come to it")),
				playerLine: "Is the soup kitchen open today?"), 8));
		T.Run("invited, but exhausted: still 1", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Exhaustion = 0.9f), playerLine: "Tell me about your family."), 1));
		T.Run("invited, but wary: still 2", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.EmotionalState.Suspicion = 0.7f), playerLine: "Tell me about your family."), 2));

		T.Run("drunk: rambles past ordinary (5)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Intoxication = 0.65f)), 5));
		T.Run("very drunk: rambles more (6)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Intoxication = 0.85f)), 6));
		T.Run("drunk and exhausted: exhaustion wins (1)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => { n.PhysicalState.Intoxication = 0.85f; n.PhysicalState.Exhaustion = 0.9f; })), 1));
		T.Run("hungry: short and impatient (2)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Hunger = 0.7f)), 2));
		T.Run("a little tired: slightly shorter (3)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Exhaustion = 0.45f)), 3));
		T.Run("a little unwell: slightly shorter (3)", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.PhysicalState.Illness = 0.45f)), 3));

		T.Run("config: changing a threshold changes the result", () =>
		{
			var strict = new NPCRAGSystem.Configuration.DialogueTuning { OrdinaryMaxSentences = 3, InvitedMaxSentences = 5 };
			T.Eq(PersonaBuilder.MaxSentences(Npc(), playerLine: "Morning.", tuning: strict), 3, "ordinary");
			T.Eq(PersonaBuilder.MaxSentences(Npc(), playerLine: "Tell me about it.", tuning: strict), 5, "invited");
		});
		T.Run("loose lips: an always-anxious NPC isn't loose-lipped at their normal", () =>
		{
			var keld = Npc(n => { n.EmotionalState.Anxiety = 0.7f; n.BaselineEmotionalState = new NpcEmotionalState { Anxiety = 0.7f }; });
			T.True(!PersonaBuilder.LooseLips(keld), "Keld's everyday 0.7 anxiety shouldn't loosen him");
		});
		T.Run("loose lips: the same NPC pushed well above normal is", () =>
		{
			var keld = Npc(n => { n.EmotionalState.Anxiety = 0.9f; n.BaselineEmotionalState = new NpcEmotionalState { Anxiety = 0.7f }; });
			T.True(PersonaBuilder.LooseLips(keld), "0.9 against a 0.7 normal should loosen him");
		});
		T.Run("loose lips: drink counts on its level alone", () =>
			T.True(PersonaBuilder.LooseLips(Npc(n => n.PhysicalState.Intoxication = 0.7f)), "drunk should loosen"));

		T.Run("config: loose-lips threshold is tunable", () =>
		{
			var npc = Npc(n => n.PhysicalState.Intoxication = 0.5f);
			T.True(!PersonaBuilder.LooseLips(npc), "default 0.6 shouldn't fire at 0.5");
			T.True(PersonaBuilder.LooseLips(npc, new NPCRAGSystem.Configuration.DialogueTuning { LooseLipsAt = 0.4f }), "0.4 should fire");
		});

		// ── Talkativeness and varied length (user, 2026-12-02) ──
		T.Run("talkativeness shifts a character's normal length", () =>
		{
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.Talkativeness = 2)), 3, "terse");
			T.Eq(PersonaBuilder.MaxSentences(Npc()), 4, "default");
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.Talkativeness = 5)), 6, "talker");
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => n.Talkativeness = 5), playerLine: "Tell me about your work."), 10, "talker, invited");
		});
		T.Run("states still cut everyone short, whatever their nature", () =>
			T.Eq(PersonaBuilder.MaxSentences(Npc(n => { n.Talkativeness = 5; n.EmotionalState.Anger = 0.9f; })), 1));
		T.Run("each turn's target sits between half the cap and the cap", () =>
		{
			var rng = new Random(7);
			var aims = Enumerable.Range(0, 200).Select(_ => RagPipeline.PickAim(6, rng)).ToHashSet();
			T.True(aims.Min() == 3 && aims.Max() == 6 && aims.Count == 4, string.Join(",", aims.OrderBy(a => a)));
			T.Eq(RagPipeline.PickAim(2), 2, "a cap of 2 stays 2");
		});
	}
}
