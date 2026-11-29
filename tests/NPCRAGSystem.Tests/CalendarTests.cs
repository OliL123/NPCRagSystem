using System.Text.Json;
using NPCRAGSystem.Domain;
using NPCRAGSystem.Domain.Npc;

namespace NPCRAGSystem.Tests;

// Schedules and happenings are authored with 0 = Sunday … 6 = Saturday. These pin the calendar
// to that, so a routine authored for "Sundays" happens on the day the game calls Sunday.
public static class CalendarTests
{
	private static NpcScheduleEntry Block(string daysJson) => new()
	{
		Location = "x", StartHour = 8, EndHour = 20,
		Days = JsonDocument.Parse(daysJson).RootElement.Clone(),
	};

	public static void All()
	{
		T.Run("game day 1 is a Monday", () => T.Eq(WorldContext.DayNameFromDay(1), "Monday"));
		T.Run("game day 6 is a Saturday", () => T.Eq(WorldContext.DayNameFromDay(6), "Saturday"));
		T.Run("game day 7 is a Sunday", () => T.Eq(WorldContext.DayNameFromDay(7), "Sunday"));
		T.Run("game day 8 is Monday again", () => T.Eq(WorldContext.DayNameFromDay(8), "Monday"));

		T.Run("a day-0 block (Rulvra's 'Sundays') applies on Sunday", () =>
			T.True(Block("[0]").AppliesToDay(WorldContext.DayOfWeekIndex(7)), "should apply on day 7"));
		T.Run("…and not on Monday", () =>
			T.True(!Block("[0]").AppliesToDay(WorldContext.DayOfWeekIndex(8)), "should not apply on day 8"));
		T.Run("a day-6 block (the Varennes' 'Saturdays') applies on Saturday", () =>
			T.True(Block("[6]").AppliesToDay(WorldContext.DayOfWeekIndex(6)), "should apply on day 6"));
		T.Run("days 5-6 (Dagovir's 'Friday and weekend') cover Friday", () =>
			T.True(Block("[5, 6]").AppliesToDay(WorldContext.DayOfWeekIndex(5)), "should apply on day 5"));
	}
}
