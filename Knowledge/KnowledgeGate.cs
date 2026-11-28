using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Knowledge;

// Decides what authored knowledge may reach an NPC's prompt (docs/design/knowledge_gate.md).
public static class KnowledgeGate
{
	// Could this NPC know this shared item at all? (Scope, spec section 5 step 1.) An NPC's own
	// world_memories are always in scope for them; this is for items outside their record.
	public static bool InScope(NpcMemory item, NpcState npc)
	{
		if (item.KnownBy is not { Count: > 0 }) return false;
		var tags = npc.EffectiveTags();
		return item.KnownBy.Any(tags.Contains);
	}
}
