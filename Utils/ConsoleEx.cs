using NPCRAGSystem.Game.IO;

namespace NPCRAGSystem.Utils;

// Dev/status lines from services that don't hold a view of their own (gossip, memory upkeep).
// They go through the game's view like everything else; Program sets View to the one in use.
public static class ConsoleEx
{
	public static IGameView View { get; set; } = ConsoleGameView.Instance;

	public static void Dim(string text)  => View.Line(Style.Dim, text);
	public static void Note(string text) => View.Line(Style.Note, text);
	public static void Warn(string text) => View.Line(Style.Warn, text);
}
