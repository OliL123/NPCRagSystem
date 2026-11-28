namespace NPCRAGSystem.Domain.Knowledge;

// How readily an NPC shares a knowledge item. See docs/design/knowledge_gate.md section 5.
public static class Disclosure
{
	// Says it to anyone who asks.
	public const string Public = "public";

	// Only to someone they trust (trust_required). Just short of that, or with loose lips,
	// they're shown it as something they're holding back.
	public const string Guarded = "guarded";

	// Needs trust AND any requires_flags. Below that it isn't in the prompt at all — never
	// shown as "holding back", because small models give held-back secrets away.
	public const string Secret = "secret";

	public static bool IsValid(string? value) => value is null or Public or Guarded or Secret;
}

// When a knowledge item is a candidate for the prompt.
public static class Delivery
{
	// Every turn (core facts about the NPC's own life).
	public const string Always = "always";

	// Only when retrieval ranks it relevant to what the player just said.
	public const string Retrieved = "retrieved";

	public static bool IsValid(string? value) => value is null or Always or Retrieved;
}
