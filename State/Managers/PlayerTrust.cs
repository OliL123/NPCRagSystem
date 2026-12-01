using NPCRAGSystem.Configuration;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.State.Managers;

// How the player's standing with an NPC changes, decided entirely in code (the model never sets
// trust). Pure functions over the NPC's record, so they're testable without a model.
//   Earned:  familiarity (talking, coming back), capped at TrustRules ceiling
//            story events (an NPC's trust_events, on a player flag), uncapped
//   Lost:    accusations and detected lies
//   Doubt:   a lie against an authored memory adds doubt instead of erasing it (gaslighting)
public static class PlayerTrust
{
	// After an exchange with the player on `day`. Returns the trust gained.
	public static float AddFamiliarity(NpcState npc, int day, TrustRules rules)
	{
		var r = npc.PlayerRelationship;
		var f = rules.Familiarity;
		var gain = 0f;

		if (r.LastMetDay != day)
		{
			// A new day of acquaintance: the daily allowance resets, and coming back counts.
			if (r.LastMetDay != null && day > r.LastMetDay) gain += f.NewDayBonus;
			r.LastMetDay = day;
			r.FamiliarityToday = 0f;
		}

		var exchange = Math.Min(f.PerExchange, Math.Max(0f, f.PerDayMax - r.FamiliarityToday));
		r.FamiliarityToday += exchange;
		gain += exchange;

		// Talking alone never lifts trust past the ceiling (and never lowers it if it's above).
		var room = Math.Max(0f, f.Ceiling - r.TrustPlayer);
		gain = Math.Min(gain, room);
		r.TrustPlayer = Math.Clamp(r.TrustPlayer + gain, 0f, 1f);
		return gain;
	}

	// Story beats: each trust_event whose flag the player holds, applied once. Returns those applied.
	public static List<TrustEvent> ApplyEvents(NpcState npc, IReadOnlySet<string> playerFlags)
	{
		var applied = new List<TrustEvent>();
		if (npc.TrustEvents is not { Count: > 0 }) return applied;
		var r = npc.PlayerRelationship;
		r.TrustEventsApplied ??= new();
		foreach (var e in npc.TrustEvents)
		{
			if (string.IsNullOrWhiteSpace(e.Flag) || !playerFlags.Contains(e.Flag)) continue;
			if (r.TrustEventsApplied.Contains(e.Flag, StringComparer.OrdinalIgnoreCase)) continue;
			r.TrustPlayer = Math.Clamp(r.TrustPlayer + e.Change, 0f, 1f);
			r.TrustEventsApplied.Add(e.Flag);
			applied.Add(e);
		}
		if (r.TrustEventsApplied.Count == 0) r.TrustEventsApplied = null;
		return applied;
	}

	public static void Accused(NpcState npc, float severity, TrustRules rules) =>
		Lower(npc, severity * rules.Penalties.Accusation);

	public static void Lied(NpcState npc, float severity, TrustRules rules) =>
		Lower(npc, severity * rules.Penalties.Contradiction);

	private static void Lower(NpcState npc, float by) =>
		npc.PlayerRelationship.TrustPlayer = Math.Clamp(npc.PlayerRelationship.TrustPlayer - by, 0f, 1f);

	// The player contradicted one of the NPC's own memories. Adds doubt (never deletes), more for
	// a gullible NPC and a trusted player, less for a firmly held memory; core memories are immune.
	// Logs the attempt either way.
	public static DoubtAttempt RaiseDoubt(NpcState npc, NpcMemory memory, float severity, string said,
		int day, TrustRules rules, float doubtThreshold = 0.5f)
	{
		var r = npc.PlayerRelationship;
		var attempt = new DoubtAttempt { Day = day, MemoryId = memory.Id, Memory = memory.Content, Said = said };

		if (memory.Core == true)
		{
			attempt.Outcome = "core: immune";
		}
		else
		{
			var current = CurrentDoubt(memory, day, rules.Gaslighting.FadePerDay);
			var add = rules.Gaslighting.DoubtPerContradiction * Math.Clamp(severity, 0f, 1f)
				* (0.5f + r.Gullibility)          // gullible: up to 1.5x
				* (0.5f + r.TrustPlayer)          // a trusted liar is believed more
				* (1.5f - memory.Certainty);      // certainty 1 halves it; 0.5 takes it in full
			var doubt = Math.Clamp(current + add, 0f, memory.Certainty);
			memory.DoubtSet = doubt;
			memory.DoubtDay = day;
			memory.Doubt = doubt;
			attempt.Outcome = memory.Certainty - doubt < doubtThreshold ? "no longer sure" : "doubt raised";
		}

		attempt.DoubtAfter = memory.Doubt;
		(r.GaslightingLog ??= new()).Add(attempt);
		return attempt;
	}

	// Doubt left on `day`, fading from what was set on DoubtDay.
	public static float CurrentDoubt(NpcMemory m, int day, float fadePerDay)
	{
		if (m.DoubtDay == null) return m.Doubt;
		var days = Math.Max(0, day - m.DoubtDay.Value);
		return Math.Max(0f, m.DoubtSet - fadePerDay * days);
	}

	// Called with the daily decay: recompute every memory's doubt for today.
	public static void FadeDoubts(NpcState npc, int day, float fadePerDay)
	{
		foreach (var m in npc.WorldMemories.Where(m => m.DoubtDay != null))
		{
			m.Doubt = CurrentDoubt(m, day, fadePerDay);
			if (m.Doubt <= 0f) { m.Doubt = 0f; m.DoubtSet = 0f; m.DoubtDay = null; }
		}
	}
}
