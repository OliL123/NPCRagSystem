namespace NPCRAGSystem.Game.IO;

// What a line of game output IS, not what colour it is. The console maps each to a colour; a
// Unity front end can map them to fonts, panels or sounds instead. Add a kind here rather than
// writing to the console from game code.
public enum Style
{
	Plain,
	Dim,        // flavour text and narration asides
	Dev,        // dev-mode logs ([people], [memory], [gossip]); a front end can hide them
	Note,       // informational notices
	Warn,       // something the player should notice went wrong
	Error,      // an error the player sees
	Prompt,     // the input prompt ("> ", "You: ")
	Speaker,    // a speaker's name and conversation banners
	Heading,    // a location heading
	Discovery,  // "You've met…", "Noted in your journal"
	Exit,       // a way out of the current location
	Door,       // a home you can knock at
	Time,       // the clock / time passing
	DevWarn,    // a background failure worth a developer's attention
	DevNote,    // dev logging of what the engine detected (claims)
	Debug,      // tags like [complexity] or [topics] in dev runs
}

// The one way the game talks to the player and hears back. Everything the player sees or types
// goes through here, so the console is just one front end; a Unity client (or a network bridge
// to one) implements the same interface.
public interface IGameView
{
	// A whole line (newline after). Line() alone is a blank line.
	void Line();
	void Line(string text);
	void Line(Style style, string text);

	// Text without a newline (prompts, speaker prefixes).
	void Write(string text);
	void Write(Style style, string text);

	// A piece of an NPC's speech as it streams. *Asterisk* spans are physical action; the view
	// decides how to show them (the console dims them) when styleActions is on. Call SpeechEnd
	// once the reply is finished.
	void Speech(string chunk, bool styleActions = true);
	void SpeechEnd();

	// "The NPC is thinking" until the token is cancelled (the console animates dots).
	Task ThinkingAsync(CancellationToken ct);

	// One line of player input; null when input has ended.
	string? ReadLine();

	// The current situation as data (location, menu options, who you're talking to, time,
	// journal), for front ends that draw it. Text front ends can ignore it.
	void State(GameSnapshot snapshot);
}
