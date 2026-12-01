namespace NPCRAGSystem.Game.IO;

// The console front end: exactly what the game printed before the view existed, colour for colour.
public sealed class ConsoleGameView : IGameView
{
	public static ConsoleGameView Instance { get; } = new();

	private bool _inAction;   // inside a *…* span of streamed speech

	public static ConsoleColor? ColourOf(Style style) => style switch
	{
		Style.Dim => ConsoleColor.DarkGray,
		Style.Dev => ConsoleColor.DarkGray,
		Style.Note => ConsoleColor.Cyan,
		Style.Warn => ConsoleColor.Yellow,
		Style.Error => ConsoleColor.Red,
		Style.Prompt => ConsoleColor.Cyan,
		Style.Speaker => ConsoleColor.DarkYellow,
		Style.Heading => ConsoleColor.DarkYellow,
		Style.Discovery => ConsoleColor.Green,
		Style.Exit => ConsoleColor.Green,
		Style.Door => ConsoleColor.DarkCyan,
		Style.DevWarn => ConsoleColor.DarkYellow,
		Style.DevNote => ConsoleColor.DarkCyan,
		_ => null,   // Plain, Time, Debug: default colour
	};

	public void Line() => Console.WriteLine();
	public void Line(string text) => Console.WriteLine(text);
	public void Line(Style style, string text) => Coloured(style, () => Console.WriteLine(text));

	public void Write(string text) => Console.Write(text);
	public void Write(Style style, string text) => Coloured(style, () => Console.Write(text));

	public void Speech(string chunk, bool styleActions = true)
	{
		if (!styleActions) { Console.Write(chunk); return; }
		foreach (var ch in chunk)
		{
			if (ch == '*')
			{
				if (!_inAction) { Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write('*'); _inAction = true; }
				else { Console.Write('*'); Console.ResetColor(); _inAction = false; }
			}
			else Console.Write(ch);
		}
	}

	public void SpeechEnd()
	{
		if (_inAction) Console.ResetColor();
		_inAction = false;
	}

	// Cycling "." → ".." → "..." after the speaker's name until cancelled; the dots are erased so
	// the cursor sits cleanly after "Name: " for the real reply.
	public async Task ThinkingAsync(CancellationToken ct)
	{
		var shown = 0;
		void Erase()
		{
			if (shown <= 0) return;
			Console.Write(new string('\b', shown));
			Console.Write(new string(' ', shown));
			Console.Write(new string('\b', shown));
			shown = 0;
		}

		try { Console.CursorVisible = false; } catch { /* not a console */ }
		try
		{
			var n = 0;
			while (true)
			{
				Erase();
				n = n % 3 + 1;
				Console.ForegroundColor = ConsoleColor.DarkGray;
				Console.Write(new string('.', n));
				Console.ResetColor();
				shown = n;
				await Task.Delay(400, ct);
			}
		}
		catch (TaskCanceledException) { }
		finally
		{
			Erase();
			Console.ResetColor();
			try { Console.CursorVisible = true; } catch { /* not a console */ }
		}
	}

	public string? ReadLine() => Console.ReadLine();

	// The console already printed all of it as text.
	public void State(GameSnapshot snapshot) { }

	private static void Coloured(Style style, Action write)
	{
		var colour = ColourOf(style);
		if (colour == null) { write(); return; }
		Console.ForegroundColor = colour.Value;
		write();
		Console.ResetColor();
	}
}
