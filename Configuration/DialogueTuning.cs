namespace NPCRAGSystem.Configuration;

// Every threshold that decides how much an NPC says, which situational rules they get, and how the
// knowledge gate treats near-misses. Gathered here so they can be tuned in one place instead of
// hunting through PersonaBuilder, RagPipeline and KnowledgeGate. States are 0–1.
public class DialogueTuning
{
	public static DialogueTuning Default { get; } = new();

	// ── Reply length: the most sentences an NPC may say this turn ─────────────
	// Checked in this order; the first that applies wins.
	//   1. Overwhelmed (any of exhaustion, anger, grief, fear, pain, illness, disgust ≥ OverwhelmedAt)
	//   2. Busy mid-task (schedule activity)
	//   3. On edge (those ≥ StrainedAt, or suspicion, anxiety, erratic player, hunger at their levels)
	//   4. Invited to tell something, or a passion comes up
	//   5. Drunk (rambles: more than ordinary)
	//   6. Mildly worn (tired, sore, unwell or hungry at a low level)
	//   7. Ordinary
	public int OverwhelmedMaxSentences { get; init; } = 1;
	public int OnEdgeMaxSentences { get; init; } = 2;
	public int InvitedMaxSentences { get; init; } = 8;
	public int VeryDrunkMaxSentences { get; init; } = 6;
	public int DrunkMaxSentences { get; init; } = 5;
	public int MildlyWornMaxSentences { get; init; } = 3;
	public int OrdinaryMaxSentences { get; init; } = 4;
	public int NonverbalMaxSentences { get; init; } = 2;

	public float OverwhelmedAt { get; init; } = 0.8f;
	public float StrainedAt { get; init; } = 0.6f;
	public float WaryAt { get; init; } = 0.6f;          // suspicion
	public float AnxiousAt { get; init; } = 0.8f;       // anxiety
	public float ErraticPlayerAt { get; init; } = 0.6f; // how unstable they think the player is
	public float HungryAt { get; init; } = 0.6f;
	public float VeryDrunkAt { get; init; } = 0.8f;
	public float DrunkAt { get; init; } = 0.6f;
	public float MildlyWornAt { get; init; } = 0.4f;    // exhaustion, pain, illness or hunger

	// ── Loose lips ────────────────────────────────────────────────────────────
	// Anger, anxiety, fear, grief or drink at this level lets a guarded memory surface as
	// "holding back", and adds the "discretion is slipping" line to the mood block.
	public float LooseLipsAt { get; init; } = 0.6f;
	// …and, for feelings (not drink), at least this far above the NPC's own normal, so someone
	// who is always anxious isn't always loose-lipped.
	public float LooseLipsAboveNormal { get; init; } = 0.15f;

	// ── Situational rule modules (RagPipeline.BuildRules) ─────────────────────
	public float PrivacyRuleBelowTrust { get; init; } = 0.4f;       // "your private life stays your own"
	public int QuietPermissionAtOrBelowSentences { get; init; } = 2; // "you don't have to answer everything"

	// ── Knowledge gate ────────────────────────────────────────────────────────
	// A guarded item within this much of its trust_required shows as "holding back" instead of hidden.
	public float GuardedNearMargin { get; init; } = 0.15f;
	// Certainty below this, after gaslighting doubt, makes an item "no longer sure of".
	public float DoubtThreshold { get; init; } = 0.5f;

	// ── People in the prompt (docs/design/world_graph.md, section 5) ──────────
	// A line counts as being about family by meaning when it's at least this similar to a family
	// example question, and closer to one than to any other example. Measured 2026-11-30 with
	// nomic-embed-text: 9 of 14 unseen family questions, 0 of 16 other questions.
	public float PeopleMeaningAt { get; init; } = 0.6f;
	// Trust needed to be told a guarded or secret tie when the data gives no trust_required.
	public float TieGuardedTrust { get; init; } = 0.4f;
	public float TieSecretTrust { get; init; } = 0.85f;
}
