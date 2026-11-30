using System.Text.Json;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;

namespace NPCRAGSystem.Tests;

// Whereabouts by familiarity, public faces and offstage people (docs/design/world_graph.md, 5b).
public static class WhereaboutsTests
{
	private static JsonElement Days(string json) => JsonDocument.Parse(json).RootElement.Clone();

	private static NpcScheduleEntry Block(string loc, int from, int to, string days = "\"all\"") =>
		new() { Location = loc, StartHour = from, EndHour = to, Days = Days(days) };

	private static string? Place(string id) => id switch
	{
		"plaza" => "the Mid City plaza",
		"hound" => "the Sleeping Hound",
		_ => null,
	};

	private static readonly Familiarity Fam = new()
	{
		Default = "none", SameHome = "live", PublicFace = "routine",
		ByKind = new(StringComparer.OrdinalIgnoreCase) { ["spouse"] = "live", ["friend"] = "routine", ["contact"] = "none" },
	};

	public static void All()
	{
		// Game day 1 is a Monday.
		var emrek = new NpcState { Id = "emrek", Name = "Emrek", Pronouns = "he", Home = "h", SleepStartHour = 23, SleepEndHour = 6,
			Schedule = new() { Block("plaza", 9, 17, "[1,2,3,4,5]") } };

		T.Run("live: where they are right now, and until when", () =>
			T.Eq(Whereabouts.Describe(WhereDepth.Live, emrek, 10, 1, Place), "Right now he is at the Mid City plaza, until about 5 in the afternoon."));
		T.Run("live: off schedule means at home; in sleeping hours, asleep", () =>
		{
			T.Eq(Whereabouts.Describe(WhereDepth.Live, emrek, 19, 1, Place), "Right now he is at home.");
			T.Eq(Whereabouts.Describe(WhereDepth.Live, emrek, 2, 1, Place), "Right now he is most likely asleep at home.");
		});
		T.Run("routine: habits from the schedule, not today", () =>
			T.Eq(Whereabouts.Describe(WhereDepth.Routine, emrek, 10, 1, Place),
				"You'd usually find him at the Mid City plaza on weekdays from 9 in the morning until 5 in the afternoon."));
		T.Run("days and hours in words", () =>
		{
			T.Eq(Whereabouts.DaysWords(Block("x", 0, 1, "[0,6]")), "at weekends");
			T.Eq(Whereabouts.DaysWords(Block("x", 0, 1, "[5]")), "on Fridays");
			T.Eq(Whereabouts.DaysWords(Block("x", 0, 1, "[1,3]")), "on Mondays and Wednesdays");
			T.Eq(Whereabouts.HourWords(0) + "|" + Whereabouts.HourWords(12) + "|" + Whereabouts.HourWords(22), "midnight|noon|10 at night");
		});

		// ── Familiarity ──
		var keld = new NpcState { Id = "keld", Name = "Keld", Home = "h" };
		var stranger = new NpcState { Id = "x", Name = "X", Home = "elsewhere" };
		T.Run("depth by kind of tie, deepest wins", () =>
		{
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "wife" } }, stranger, false), WhereDepth.Live);
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "contact", "friend" } }, stranger, false), WhereDepth.Routine);
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "contact" } }, stranger, false), WhereDepth.None);
		});
		T.Run("sharing a home means live", () =>
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "contact" } }, emrek, false), WhereDepth.Live));
		T.Run("a relationship's own setting overrides everything", () =>
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "wife" }, Whereabouts = "none" }, stranger, false), WhereDepth.None));
		T.Run("a public face is known by routine; the dead and offstage by nothing", () =>
		{
			T.Eq(Fam.DepthFor(keld, new NpcRelationship(), stranger, true), WhereDepth.Routine);
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "wife" } }, new NpcState { AliveValue = false }, false), WhereDepth.None);
			T.Eq(Fam.DepthFor(keld, new NpcRelationship { Types = new() { "wife" } }, new NpcState { Offstage = true }, false), WhereDepth.None);
		});

		// ── Public faces ──
		var corin = new NpcState { Id = "corin", Name = "Corin Maret", Pronouns = "he", PublicFace = true,
			About = "the innkeeper of the Sleeping Hound", KnowledgeTags = new() { "district:carvallen" },
			Schedule = new() { Block("hound", 7, 23) } };
		var logger = new NpcState { Id = "bren", Name = "Bren", KnowledgeTags = new() { "district:carvallen" } };
		var cityman = new NpcState { Id = "sicart", Name = "Sicart", KnowledgeTags = new() { "district:undermarket" } };
		T.Run("a public face is known by people of their district only", () =>
		{
			T.True(PeopleInLife.KnowsOf(logger, corin), "Bren should know Corin");
			T.True(!PeopleInLife.KnowsOf(cityman, corin), "Sicart shouldn't know Corin");
		});
		T.Run("a named public face comes in with who they are and where to find them, no feelings", () =>
		{
			var people = PeopleInLife.InPlay(logger, _ => null, new PeopleInLife.Signals("Where's Corin?"), PeopleTopics.Empty, new[] { corin });
			var ctx = new PeopleInLife.TieContext(0.1f, WhereaboutsOf: p =>
				Whereabouts.Describe(Fam.DepthFor(logger, p.Rel, p.Other, p.PublicFace), p.Other, 10, 1, Place));
			var b = PeopleInLife.Render(logger, people, ctx);
			T.Eq(b.Trim(), "- Corin Maret, the innkeeper of the Sleeping Hound. You'd usually find him at the Sleeping Hound every day from 7 in the morning until 11 at night.");
		});

		// ── Offstage people ──
		T.Run("an offstage mother: who she is and where she lives, never whereabouts", () =>
		{
			var mother = new NpcState { Id = "orla", Name = "Orla", Pronouns = "she", Age = 68, Offstage = true,
				Lives = "in a village south of Lathvel", About = "a widow who still keeps goats" };
			var k = new NpcState { Id = "keld", Name = "Keld" };
			k.Relationships.Add(new NpcRelationship { NpcId = "orla", Types = new() { "mother" }, Warmth = 0.6f, Trust = 0.9f });
			var people = PeopleInLife.InPlay(k, id => id == "orla" ? mother : null, new PeopleInLife.Signals("Your mother?", "Your mother?"),
				new PeopleTopics(new() { new() { Id = "parents", Kinds = new() { "parent" }, Words = new() { "mother" } } }));
			var ctx = new PeopleInLife.TieContext(0.1f, WhereaboutsOf: p =>
				Whereabouts.Describe(Fam.DepthFor(k, p.Rel, p.Other, p.PublicFace), p.Other, 10, 1, Place));
			T.Eq(PeopleInLife.Render(k, people, ctx).Trim(),
				"- Orla (68), your mother, a widow who still keeps goats. She lives in a village south of Lathvel. You're fond of her and trust her completely.");
		});
		T.Run("relationships may point at offstage people; no one-way warning for them", () =>
		{
			var k = new NpcState { Id = "keld", Name = "Keld", Pronouns = "he", KnowledgeTags = new() { "everyone" } };
			k.Relationships.Add(new NpcRelationship { NpcId = "orla", Types = new() { "mother" } });
			var store = new KnowledgeStore(new(), new()).WithOffstage(new[] { new NpcState { Id = "orla", Name = "Orla", Pronouns = "she", Lives = "far away" } });
			var r = KnowledgeValidator.Validate(new[] { k }, new KnowledgeTagRegistry(new()), store);
			T.True(!r.Errors.Any(e => e.Contains("orla")) && !r.Warnings.Any(w => w.Contains("one-way")), string.Join(" | ", r.Errors.Concat(r.Warnings)));
		});
		T.Run("bad whereabouts values and unknown kinds in familiarity are errors", () =>
		{
			var a = new NpcState { Id = "a", Name = "A" }; var b = new NpcState { Id = "b", Name = "B" };
			a.Relationships.Add(new NpcRelationship { NpcId = "b", Whereabouts = "always" });
			var store = new KnowledgeStore(new(), new()).WithFamiliarity(new Familiarity
				{ ByKind = new(StringComparer.OrdinalIgnoreCase) { ["cousin"] = "live" } });
			var e = KnowledgeValidator.Validate(new[] { a, b }, new KnowledgeTagRegistry(new()), store).Errors;
			T.True(e.Any(x => x.Contains("'always'")) && e.Any(x => x.Contains("'cousin'")), string.Join(" | ", e));
		});
	}
}
