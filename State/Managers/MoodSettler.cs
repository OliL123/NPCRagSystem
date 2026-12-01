using NPCRAGSystem.Configuration;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.State.Managers;

// Feelings drift back toward each NPC's own normal as game time passes (Data/World/moods.json).
// Exponential: after one half-life, half the gap to the baseline is gone. Exact for any step,
// so many small advances and one big one give the same result.
public static class MoodSettler
{
	public static void Settle(IEnumerable<NpcState> npcs, int minutes, MoodRules rules)
	{
		if (minutes <= 0) return;
		var hours = minutes / 60f;
		foreach (var npc in npcs) Settle(npc, hours, rules);
	}

	public static void Settle(NpcState npc, float hours, MoodRules rules)
	{
		var e = npc.EmotionalState;
		var be = npc.BaselineEmotionalState ?? new NpcEmotionalState();
		e.Fear      = Toward(e.Fear,      be.Fear,      hours, rules.Emotional, "fear");
		e.Grief     = Toward(e.Grief,     be.Grief,     hours, rules.Emotional, "grief");
		e.Hope      = Toward(e.Hope,      be.Hope,      hours, rules.Emotional, "hope");
		e.Suspicion = Toward(e.Suspicion, be.Suspicion, hours, rules.Emotional, "suspicion");
		e.Anger     = Toward(e.Anger,     be.Anger,     hours, rules.Emotional, "anger");
		e.Anxiety   = Toward(e.Anxiety,   be.Anxiety,   hours, rules.Emotional, "anxiety");
		e.Disgust   = Toward(e.Disgust,   be.Disgust,   hours, rules.Emotional, "disgust");
		e.Guilt     = Toward(e.Guilt,     be.Guilt,     hours, rules.Emotional, "guilt");

		var p = npc.PhysicalState;
		var bp = npc.BaselinePhysicalState ?? new NpcPhysicalState();
		p.Exhaustion   = Toward(p.Exhaustion,   bp.Exhaustion,   hours, rules.Physical, "exhaustion");
		p.Pain         = Toward(p.Pain,         bp.Pain,         hours, rules.Physical, "pain");
		p.Intoxication = Toward(p.Intoxication, bp.Intoxication, hours, rules.Physical, "intoxication");
		p.Hunger       = Toward(p.Hunger,       bp.Hunger,       hours, rules.Physical, "hunger");
		p.Illness      = Toward(p.Illness,      bp.Illness,      hours, rules.Physical, "illness");
	}

	public static float Toward(float value, float baseline, float hours, IReadOnlyDictionary<string, float> halfLives, string name)
	{
		if (!halfLives.TryGetValue(name, out var halfLife) || halfLife <= 0f) return value;
		var settled = baseline + (value - baseline) * MathF.Pow(0.5f, hours / halfLife);
		// Close enough is home: stop tiny remainders hanging about forever.
		return MathF.Abs(settled - baseline) < 0.005f ? baseline : settled;
	}
}
