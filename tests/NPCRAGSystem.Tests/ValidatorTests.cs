using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;

namespace NPCRAGSystem.Tests;

public static class ValidatorTests
{
	private static KnowledgeTagRegistry Tags() => new(new()
	{
		["district:outer_ring"] = new() { Description = "outer ring" },
		["class:working"] = new() { Description = "working", Standing = "You're working folk." },
		["group:bridge_witnesses"] = new() { Description = "bridge" },
	});

	private static NpcState Keld() => new()
	{
		Id = "keld", Name = "Keld",
		PersonaBase = "You are Keld, a mason in the Outer Ring.",
		KnowledgeTags = new() { "district:outer_ring", "class:working" },
	};

	private static KnowledgeStore Case(params NpcMemory[] items) =>
		new(new(), items.Select(i => (i, "case/test.json")).ToList());

	private static NpcMemory Item(string id, Action<NpcMemory>? set = null)
	{
		var m = new NpcMemory { Id = id, Content = $"content of {id}", KnownBy = new() { "district:outer_ring" } };
		set?.Invoke(m);
		return m;
	}

	public static void All()
	{
		T.Run("clean data passes", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(), Case(Item("a")));
			T.Eq(r.Errors.Count, 0, "errors");
		});

		T.Run("a typo'd NPC tag is an error", () =>
		{
			var k = Keld(); k.KnowledgeTags.Add("district:outr_ring");
			var r = KnowledgeValidator.Validate(new[] { k }, Tags(), KnowledgeStore.Empty);
			T.True(r.Errors.Any(e => e.Contains("outr_ring")), "expected an unknown-tag error");
		});

		T.Run("a flag nothing can set is an error (unreachable clue)", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(),
				Case(Item("a", m => m.RequiresFlags = new() { "never.set" })));
			T.True(r.Errors.Any(e => e.Contains("never.set")), "expected an unreachable-flag error");
		});

		T.Run("a flag another item reveals is fine", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(), Case(
				Item("a", m => m.RevealsFlag = "rail.found"),
				Item("b", m => m.RequiresFlags = new() { "rail.found" })));
			T.Eq(r.Errors.Count, 0, "errors");
		});

		T.Run("duplicate shared ids are an error", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(), Case(Item("a"), Item("a")));
			T.True(r.Errors.Any(e => e.Contains("also used")), "expected a duplicate-id error");
		});

		T.Run("an npc: tag must name a real NPC", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(),
				Case(Item("a", m => m.KnownBy = new() { "npc:nobody" })));
			T.True(r.Errors.Any(e => e.Contains("npc:nobody")), "expected an unknown-npc error");
		});

		T.Run("knowledge nobody holds is a warning", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(),
				Case(Item("a", m => m.KnownBy = new() { "group:bridge_witnesses" })));
			T.True(r.Warnings.Any(w => w.Contains("nobody can say it")), "expected a nobody-holds-it warning");
		});

		T.Run("a bad disclosure value is an error", () =>
		{
			var r = KnowledgeValidator.Validate(new[] { Keld() }, Tags(),
				Case(Item("a", m => m.DisclosureValue = "private")));
			T.True(r.Errors.Any(e => e.Contains("disclosure")), "expected a disclosure error");
		});

		T.Run("a memory restating the persona is a warning", () =>
		{
			var k = Keld();
			k.PersonaBase = "You are Keld, a mason in the Outer Ring. Your wife Rulvra works at House Corruthis in the Inner Ward.";
			k.WorldMemories.Add(new NpcMemory { Content = "My wife Rulvra works at House Corruthis in the Inner Ward." });
			var r = KnowledgeValidator.Validate(new[] { k }, Tags(), KnowledgeStore.Empty);
			T.True(r.Warnings.Any(w => w.Contains("restates")), "expected a duplication warning");
		});

		T.Run("class tag supplies the standing line", () =>
			T.Eq(Tags().StandingFor(Keld()), "You're working folk."));
	}
}
