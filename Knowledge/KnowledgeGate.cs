using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

public enum GateOutcome
{
	Hidden,    // never reaches the prompt
	Known,     // the NPC knows it and will say it
	Guarded,   // the NPC knows it but is holding it back from this person, for now
	Doubted,   // the NPC knew it, but has been talked into doubting it (gaslighting)
	Hazy,      // the NPC half-knows it: one level short in the subject it needs
}

// Everything the gate needs about this moment. Built fresh every turn.
public sealed record GateContext(
	NpcState Npc,
	IReadOnlySet<string> PlayerFlags,
	float Trust,
	bool LooseLips,
	float NearMargin = 0.15f,      // DialogueTuning.GuardedNearMargin
	float DoubtThreshold = 0.5f);  // DialogueTuning.DoubtThreshold

// The gate's verdict for one turn. Known/Guarded/Doubted/Hazy go to the prompt; Reveals are Known
// items whose reveals_flag the player gains this turn (a clue found).
public sealed class GateResult
{
	public List<NpcMemory> Known { get; } = new();
	public List<NpcMemory> Guarded { get; } = new();
	public List<NpcMemory> Doubted { get; } = new();
	public List<NpcMemory> Hazy { get; } = new();

	// Hidden from this player by trust, but with an authored cover line: what they say instead
	// (docs/design/world_graph.md, section 6). Only the cover reaches the prompt.
	public List<NpcMemory> Covers { get; } = new();

	// The rendered [PEOPLE IN YOUR LIFE] lines for this turn (PeopleInLife).
	public string People { get; set; } = "";
	public List<NpcMemory> Reveals { get; } = new();

	// Whether the NPC's tongue was loose this turn (affects how held-back items are framed).
	public bool LooseLips { get; init; }

	// Why each candidate ended where it did, for the debug log.
	public List<(NpcMemory Item, GateOutcome Outcome, string Reason)> Trace { get; } = new();

	public static GateResult Empty { get; } = new();
}

// Decides what authored knowledge may reach an NPC's prompt (docs/design/knowledge_gate.md,
// section 5). Code decides access; the model only voices what survives. Order:
//   1 scope  2 relevance  3 flags  4 disclosure  5 doubt
public static class KnowledgeGate
{
	// How well could this NPC know this shared item: fully, by half (one level short in a subject),
	// or not at all? An NPC's own world_memories are always fully in scope for them; this is for
	// items outside their record.
	public static ScopeLevel Scope(NpcMemory item, NpcState npc)
	{
		if (item.KnownBy is not { Count: > 0 }) return ScopeLevel.None;
		return TagMatcher.Best(item.KnownBy, npc.EffectiveTags());
	}

	// Could this NPC know it at all, even by half?
	public static bool InScope(NpcMemory item, NpcState npc) => Scope(item, npc) != ScopeLevel.None;

	// Steps 3–5 for one item that has already passed scope and relevance.
	public static GateOutcome Evaluate(NpcMemory item, GateContext ctx, out string reason) =>
		Evaluate(item, ctx, out reason, out _);

	// hiddenByTrust: hidden only because the player isn't trusted enough (not for a missing flag).
	public static GateOutcome Evaluate(NpcMemory item, GateContext ctx, out string reason, out bool hiddenByTrust)
	{
		hiddenByTrust = false;
		// 3. Flags: every required clue/story beat must be held. Never partially visible.
		var missing = (item.RequiresFlags ?? new()).Where(f => !ctx.PlayerFlags.Contains(f)).ToList();
		if (missing.Count > 0)
		{
			reason = $"needs flag(s) {string.Join(", ", missing)}";
			return GateOutcome.Hidden;
		}

		// 4. Disclosure.
		GateOutcome outcome;
		switch (item.Disclosure)
		{
			case Disclosure.Secret:
				if (ctx.Trust >= item.TrustRequired) { outcome = GateOutcome.Known; reason = "secret, trusted"; }
				else
				{
					// Secrets are never shown as "holding back": small models give those away.
					reason = $"secret, trust {ctx.Trust:F2} < {item.TrustRequired:F2}";
					hiddenByTrust = true;
					return GateOutcome.Hidden;
				}
				break;

			case Disclosure.Guarded:
				// Not trusted enough: held back, never hidden. A real person who won't go into
				// something still doesn't deny it; with nothing in the prompt the model filled the gap
				// with the opposite of the truth (user, 2026-12-02). An authored cover line replaces
				// the content instead, unless their guard is slipping.
				if (ctx.Trust >= item.TrustRequired) { outcome = GateOutcome.Known; reason = "guarded, trusted"; }
				else if (ctx.LooseLips) { outcome = GateOutcome.Guarded; reason = "guarded, loose lips"; }
				else if (!string.IsNullOrWhiteSpace(item.Cover))
				{
					reason = $"guarded, trust {ctx.Trust:F2} < {item.TrustRequired:F2}, cover given";
					hiddenByTrust = true;
					return GateOutcome.Hidden;
				}
				else
				{
					outcome = GateOutcome.Guarded;
					reason = ctx.Trust >= item.TrustRequired - ctx.NearMargin ? "guarded, trust just short" : "guarded, held back";
				}
				break;

			default:
				outcome = GateOutcome.Known;
				reason = "public";
				break;
		}

		// 5. Doubt: gaslighting has worn the certainty down.
		if (item.Doubt > 0f && item.Certainty - item.Doubt < ctx.DoubtThreshold)
		{
			reason += ", doubted";
			return GateOutcome.Doubted;
		}

		return outcome;
	}

	// The full gate for one turn.
	//   shared      — district/case items (scope-checked here)
	//   relevance   — similarity of an item to what the player just said, or null if unknown
	//   retrievedCap, minRelevance — how many "retrieved" items may be candidates, and how relevant
	//   revealMin   — a reveals_flag item is disclosed only if it's the most relevant retrieved
	//                 candidate and at least this relevant (the player is asking about it)
	public static GateResult Run(
		GateContext ctx,
		IEnumerable<NpcMemory> shared,
		Func<NpcMemory, float?> relevance,
		int retrievedCap = 4,
		float minRelevance = float.MinValue,
		float revealMin = float.MaxValue,
		IEnumerable<NpcMemory>? ownExtras = null)
	{
		var result = new GateResult { LooseLips = ctx.LooseLips };
		var npc = ctx.Npc;

		// 1. Scope. Own memories default to "always"; shared items default to "retrieved".
		var always = new List<NpcMemory>();
		var retrievable = new List<NpcMemory>();
		// Own memories, plus relationship notes for the people in play: both fully the NPC's own.
		foreach (var m in npc.WorldMemories.Concat(ownExtras ?? Enumerable.Empty<NpcMemory>()))
			((m.Delivery ?? Delivery.Always) == Delivery.Always ? always : retrievable).Add(m);
		var hazy = new HashSet<NpcMemory>();
		foreach (var m in shared)
		{
			var scope = Scope(m, npc);
			if (scope == ScopeLevel.None) continue;
			if (scope == ScopeLevel.Hazy) hazy.Add(m);
			((m.Delivery ?? Delivery.Retrieved) == Delivery.Always ? always : retrievable).Add(m);
		}

		// 2. Relevance: retrieved items compete for a few slots, most relevant first.
		var ranked = retrievable
			.Select(m => (Item: m, Score: relevance(m)))
			.Where(x => x.Score.HasValue && x.Score.Value >= minRelevance)
			.OrderByDescending(x => x.Score!.Value)
			.Take(retrievedCap)
			.ToList();

		foreach (var x in retrievable.Except(ranked.Select(r => r.Item)))
			result.Trace.Add((x, GateOutcome.Hidden, "not relevant to this line"));

		var candidates = always.Concat(ranked.Select(r => r.Item));
		var topRetrieved = ranked.Count > 0 && ranked[0].Score!.Value >= revealMin ? ranked[0].Item : null;

		foreach (var item in candidates)
		{
			var outcome = Evaluate(item, ctx, out var reason, out var byTrust);

			// Half-knowledge: only something they'd say openly anyway surfaces, as a gist. A half-known
			// guarded or secret item stays hidden (they can't hold back what they barely grasp), and
			// half-knowledge never counts as telling the player a clue.
			if (hazy.Contains(item))
			{
				if (outcome == GateOutcome.Known) { outcome = GateOutcome.Hazy; reason += ", half-known (one level short)"; }
				else if (outcome != GateOutcome.Hidden) { outcome = GateOutcome.Hidden; reason += ", half-known and not public"; }
			}

			result.Trace.Add((item, outcome, reason));
			switch (outcome)
			{
				case GateOutcome.Known:
					result.Known.Add(item);
					// 6. Discovery: told when asked about it directly, and only once.
					if (item == topRetrieved && !string.IsNullOrWhiteSpace(item.RevealsFlag)
						&& !ctx.PlayerFlags.Contains(item.RevealsFlag))
						result.Reveals.Add(item);
					break;
				case GateOutcome.Guarded: result.Guarded.Add(item); break;
				case GateOutcome.Doubted: result.Doubted.Add(item); break;
				case GateOutcome.Hazy: result.Hazy.Add(item); break;
				case GateOutcome.Hidden when byTrust && !hazy.Contains(item) && !string.IsNullOrWhiteSpace(item.Cover):
					result.Covers.Add(item);
					break;
			}
		}

		return result;
	}
}
