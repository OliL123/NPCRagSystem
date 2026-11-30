using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.RAG.Pipeline;

namespace NPCRAGSystem.Tests;

// Subject levels and half-knowledge (docs/design/knowledge_gate.md, section 12b).
public static class LevelTests
{
	private static NpcState Person(string id, params string[] tags) => new() { Id = id, Name = id, KnowledgeTags = tags.ToList() };

	private static readonly NpcState Sagart = Person("sagart", "field:medicine:3");
	private static readonly NpcState Leni = Person("leni", "field:medicine:2");
	private static readonly NpcState Wynn = Person("wynn", "field:medicine:1");
	private static readonly NpcState Keld = Person("keld", "district:outer_ring");

	private static NpcMemory Fever => new()
	{
		Id = "med.fever_crisis",
		Content = "A fever that turns on the third night is the body's crisis; if they're sweating it out by morning it's broken.",
		Gist = "Fevers turn after a few nights, if they're going to.",
		KnownBy = new() { "field:medicine>=3" },
	};

	private static GateResult Gate(NpcState npc, params NpcMemory[] items) =>
		KnowledgeGate.Run(new GateContext(npc, new HashSet<string>(), 0f, false), items, _ => 0.9f, revealMin: 0.8f);

	public static void All()
	{
		// ── Matching ──
		T.Run("held level at or above the ask: full", () =>
			T.Eq(TagMatcher.Match("field:medicine>=2", Sagart.EffectiveTags()), ScopeLevel.Full));
		T.Run("exactly one level short: half", () =>
			T.Eq(TagMatcher.Match("field:medicine>=3", Leni.EffectiveTags()), ScopeLevel.Hazy));
		T.Run("two levels short: none", () =>
			T.Eq(TagMatcher.Match("field:medicine>=3", Wynn.EffectiveTags()), ScopeLevel.None));
		T.Run("no level at all, asked for level 1: none (no half-knowing from nothing)", () =>
			T.Eq(TagMatcher.Match("field:medicine", Keld.EffectiveTags()), ScopeLevel.None));
		T.Run("'field:medicine' alone means level 1+", () =>
			T.Eq(TagMatcher.Match("field:medicine", Wynn.EffectiveTags()), ScopeLevel.Full));
		T.Run("plain tags still match exactly", () =>
			T.Eq(TagMatcher.Match("district:outer_ring", Keld.EffectiveTags()), ScopeLevel.Full));
		T.Run("best of several: a full match wins", () =>
			T.Eq(TagMatcher.Best(new[] { "field:medicine>=3", "district:outer_ring" }, Keld.EffectiveTags()), ScopeLevel.Full));

		// ── Gate ──
		T.Run("expert knows it fully", () =>
		{
			var g = Gate(Sagart, Fever);
			T.Eq(g.Known.Count, 1, "known"); T.Eq(g.Hazy.Count, 0, "hazy");
		});
		T.Run("one level short half-knows it", () =>
		{
			var g = Gate(Leni, Fever);
			T.Eq(g.Known.Count, 0, "known"); T.Eq(g.Hazy.Count, 1, "hazy");
		});
		T.Run("two levels short doesn't know it", () =>
		{
			var g = Gate(Wynn, Fever);
			T.Eq(g.Known.Count + g.Hazy.Count, 0, "visible");
		});
		T.Run("half-knowing a clue doesn't reveal it", () =>
		{
			var clue = Fever; clue.RevealsFlag = "fever.clue";
			T.Eq(Gate(Leni, clue).Reveals.Count, 0, "reveals from half-knowledge");
			T.Eq(Gate(Sagart, clue).Reveals.Count, 1, "reveals from full knowledge");
		});
		T.Run("half-knowing a guarded item keeps it hidden", () =>
		{
			var guarded = Fever; guarded.DisclosureValue = Disclosure.Guarded; guarded.TrustRequired = 0.4f;
			var g = Gate(Leni, guarded);
			T.Eq(g.Hazy.Count + g.Guarded.Count + g.Known.Count, 0, "visible");
		});

		// ── Prompt ──
		T.Run("half-knowledge shows the gist, not the full text", () =>
		{
			var p = PersonaBuilder.Build(Leni, knowledge: Gate(Leni, Fever));
			T.True(p.Contains("[WHAT YOU ONLY HALF-KNOW"), "half-know block missing");
			T.True(p.Contains("Fevers turn after a few nights"), "gist missing");
			T.True(!p.Contains("body's crisis"), "full text leaked to the half-knower");
		});
		T.Run("no gist: full text under the half-know framing", () =>
		{
			var noGist = Fever; noGist.Gist = null;
			var p = PersonaBuilder.Build(Leni, knowledge: Gate(Leni, noGist));
			T.True(p.Contains("[WHAT YOU ONLY HALF-KNOW") && p.Contains("body's crisis"), "fallback missing");
		});
		T.Run("the expert gets the full text as known", () =>
		{
			var p = PersonaBuilder.Build(Sagart, knowledge: Gate(Sagart, Fever));
			T.True(p.Contains("body's crisis") && !p.Contains("HALF-KNOW"), "expert should know it outright");
		});

		// ── Registry and lore ──
		var reg = new KnowledgeTagRegistry(new() { ["field:medicine"] = new() { Description = "medicine" } });
		T.Run("registry accepts a held level and an ask", () =>
			T.True(reg.IsKnown("field:medicine:2") && reg.IsKnown("field:medicine>=3"), "should be known"));
		T.Run("registry rejects level 4 and unknown subjects", () =>
			T.True(!reg.IsKnown("field:medicine:4") && !reg.IsKnown("field:alchemy:2"), "should be rejected"));
		T.Run("lore needs the full level (no gist of a whole document)", () =>
		{
			var manifest = new LoreManifest(new() { ["medical_text.txt"] = new() { KnownBy = new() { "field:medicine>=3" } } });
			var chunk = new NPCRAGSystem.Domain.DocumentChunk { SourceTxtFile = "medical_text.txt" };
			T.True(manifest.Allows(chunk, Sagart) && !manifest.Allows(chunk, Leni), "lore scoping by level");
		});
	}
}
