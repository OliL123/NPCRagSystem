using NPCRAGSystem.Configuration;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.RAG.Pipeline;
using NPCRAGSystem.State.Managers;
using NPCRAGSystem.State.Repositories;

namespace NPCRAGSystem.Tests;

// Moods settling back to normal, and gossip travelling at the speed of community.
public static class MoodGossipTests
{
	private static bool Near(float a, float b) => Math.Abs(a - b) < 0.002f;

	public static void All()
	{
		var rules = new MoodRules();   // defaults = moods.json
		NpcState Angry() => new()
		{
			Id = "keld", Name = "Keld",
			EmotionalState = new NpcEmotionalState { Anger = 0.9f, Anxiety = 0.7f, Grief = 0.8f },
			BaselineEmotionalState = new NpcEmotionalState { Anger = 0.1f, Anxiety = 0.7f, Grief = 0.0f },
			PhysicalState = new NpcPhysicalState { Intoxication = 0.8f, Hunger = 0.6f },
			BaselinePhysicalState = new NpcPhysicalState(),
		};

		T.Run("after one half-life, half the gap to normal is gone", () =>
		{
			var n = Angry();
			MoodSettler.Settle(n, 3f, rules);   // anger half-life 3h
			T.True(Near(n.EmotionalState.Anger, 0.5f), $"anger {n.EmotionalState.Anger}");
		});
		T.Run("anger cools in hours, grief takes days", () =>
		{
			var n = Angry();
			MoodSettler.Settle(n, 12f, rules);
			T.True(n.EmotionalState.Anger < 0.16f, $"anger {n.EmotionalState.Anger}");
			T.True(n.EmotionalState.Grief > 0.75f, $"grief {n.EmotionalState.Grief}");
		});
		T.Run("an NPC's normal is their own: anxious Keld stays anxious", () =>
		{
			var n = Angry();
			MoodSettler.Settle(n, 100f, rules);
			T.True(Near(n.EmotionalState.Anxiety, 0.7f), $"anxiety {n.EmotionalState.Anxiety}");
		});
		T.Run("drink wears off; hunger doesn't settle on its own", () =>
		{
			var n = Angry();
			MoodSettler.Settle(n, 6f, rules);
			T.True(Near(n.PhysicalState.Intoxication, 0.2f), $"intoxication {n.PhysicalState.Intoxication}");
			T.True(Near(n.PhysicalState.Hunger, 0.6f), $"hunger {n.PhysicalState.Hunger}");
		});
		T.Run("many small steps land where one big one does", () =>
		{
			var a = Angry(); var b = Angry();
			for (var i = 0; i < 60; i++) MoodSettler.Settle(new[] { a }, 3, rules);   // 60 × 3 min
			MoodSettler.Settle(new[] { b }, 180, rules);
			T.True(Near(a.EmotionalState.Anger, b.EmotionalState.Anger), $"{a.EmotionalState.Anger} vs {b.EmotionalState.Anger}");
		});
		T.Run("feelings also rise back to a cheerful normal", () =>
		{
			var n = new NpcState { EmotionalState = new NpcEmotionalState { Hope = 0.1f },
				BaselineEmotionalState = new NpcEmotionalState { Hope = 0.7f } };
			MoodSettler.Settle(n, 24f, rules);
			T.True(Near(n.EmotionalState.Hope, 0.4f), $"hope {n.EmotionalState.Hope}");
		});

		// ── Gossip ──
		var g = new GossipRules();
		NpcState In(params string[] districts) => new() { Id = Guid.NewGuid().ToString("N")[..6], Name = "x",
			KnowledgeTags = districts.Select(d => "district:" + d).ToList() };
		T.Run("word spreads at once within a district", () =>
			T.Eq(GossipService.DelayDays(In("outer_ring"), In("outer_ring", "mid_city"), true, g), 0));
		T.Run("the rest of the city hears a day later", () =>
			T.Eq(GossipService.DelayDays(In("outer_ring"), In("inner_ward"), true, g), 1));
		T.Run("another town hears later still", () =>
			T.Eq(GossipService.DelayDays(In("carvallen"), In("outer_ring"), false, g), 2));
		T.Run("without district tags the town is the community", () =>
			T.Eq(GossipService.DelayDays(In(), In("inner_ward"), true, g), 0));

		T.Run("queued gossip arrives when it falls due, as attributed hearsay", () =>
		{
			var dir = Path.Combine(Path.GetTempPath(), "npcrag_gossip_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(dir);
			try
			{
				File.WriteAllText(Path.Combine(dir, "npcs.json"),
					"{\"npcs\":[{\"id\":\"rulvra\",\"name\":\"Rulvra\",\"knowledge_tags\":[\"district:inner_ward\"]}]}");
				var registry = NpcRegistry.LoadAsync(dir).GetAwaiter().GetResult();
				var store = PendingGossipStore.LoadAsync(Path.Combine(dir, "pending.json")).GetAwaiter().GetResult();
				store.EnqueueRangeAsync(new[] { new PendingGossip
				{
					TargetNpcId = "rulvra", Content = "A stranger was asking Keld about the bridge.",
					Fidelity = 0.5f, Credibility = 0.6f, Nature = MemoryNature.Rumour,
					SourceName = "Keld", CreatedDay = 1, DeliverableAfterDay = 2,
				} }).GetAwaiter().GetResult();
				var service = new GossipService(null!, registry, new NpcMemoryManager(registry), null!, store);

				T.Eq(service.DeliverDueAsync(1).GetAwaiter().GetResult(), 0, "delivered too early");
				T.Eq(service.DeliverDueAsync(2).GetAwaiter().GetResult(), 1, "not delivered when due");
				var heard = registry.GetNpc("rulvra")!.OrphanMemories.Concat(registry.GetNpc("rulvra")!.SuspectMemories).ToList();
				T.True(heard.Any(m => m.Source == "Keld" && m.Content.Contains("bridge")), "hearsay missing or unattributed");
				T.Eq(store.Count, 0, "queue not emptied");
			}
			finally { Directory.Delete(dir, true); }
		});
	}
}
