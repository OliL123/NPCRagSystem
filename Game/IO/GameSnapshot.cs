namespace NPCRAGSystem.Game.IO;

// The game's current situation as data, for a front end that draws panels and buttons instead of
// (or as well as) a text log. Sent with every location view and every conversation turn; the
// console ignores it. Sent as JSON with snake_case names (docs/design/engine_protocol.md).
public sealed record GameSnapshot(
	string Mode,                          // "location" | "conversation"
	GameTime Time,
	PlaceInfo? Place,
	IReadOnlyList<MenuOption> Options,    // what can be chosen here; empty in conversation
	TalkingTo? Talking,                   // who you're speaking with, in conversation
	IReadOnlyList<JournalLine> Journal);

public sealed record GameTime(int Day, int Hour, int Minute, string Weekday, string Weather);

public sealed record PlaceInfo(string Id, string Name, string? Description);

// One choice on the location menu. Sending Number as input picks it, exactly as typing it would.
//   Kind: "person" | "exit" | "knock" | "happening" | "pet"
//   Id:   the NPC, location or happening id. For people the player hasn't met it identifies
//         them for portraits etc.; never show it, the Label is what the player knows.
//   Available: false for a closed place or a locked way.
public sealed record MenuOption(int Number, string Kind, string Label, string? Id, bool Available = true);

// Known: the player has learned their name (Label is then the name, else a description).
public sealed record TalkingTo(string Id, string Label, bool Known);

public sealed record JournalLine(int Day, string Text, string Source);
