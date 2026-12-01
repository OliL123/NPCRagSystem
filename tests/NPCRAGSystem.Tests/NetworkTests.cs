using System.Net.Sockets;
using System.Text;
using NPCRAGSystem.Game.IO;

namespace NPCRAGSystem.Tests;

// The engine ↔ front-end protocol over a real loopback socket (docs/design/engine_protocol.md).
public static class NetworkTests
{
	private sealed class Client : IDisposable
	{
		public TcpClient Tcp { get; } = new();
		public StreamReader In { get; private set; } = null!;
		public StreamWriter Out { get; private set; } = null!;

		public void Connect(int port)
		{
			Tcp.Connect("127.0.0.1", port);
			var s = Tcp.GetStream();
			In = new StreamReader(s, new UTF8Encoding(false));
			Out = new StreamWriter(s, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
		}

		public NetworkGameView.Event Next()
		{
			var task = In.ReadLineAsync();
			if (!task.Wait(TimeSpan.FromSeconds(5))) throw new Exception("timed out waiting for an event");
			return NetworkGameView.Parse(task.Result ?? throw new Exception("connection closed"))
				?? throw new Exception("unparseable event: " + task.Result);
		}

		public void Send(string text) =>
			Out.WriteLine(NetworkGameView.Serialise(new NetworkGameView.Event("input", Text: text)));

		public void Dispose() => Tcp.Dispose();
	}

	private static (NetworkGameView View, Client Client) Connect()
	{
		var port = 0;
		var ready = new ManualResetEventSlim();
		var listening = NetworkGameView.ListenAsync(0, p => { port = p; ready.Set(); });
		if (!ready.Wait(TimeSpan.FromSeconds(5))) throw new Exception("listener didn't start");
		var client = new Client();
		client.Connect(port);
		if (!listening.Wait(TimeSpan.FromSeconds(5))) throw new Exception("no connection accepted");
		return (listening.Result, client);
	}

	public static void All()
	{
		T.Run("a client gets hello with the protocol version", () =>
		{
			var (view, c) = Connect();
			using (view) using (c)
			{
				var hello = c.Next();
				T.Eq(hello.Type, "hello");
				T.Eq(hello.Protocol, NetworkGameView.ProtocolVersion);
			}
		});
		T.Run("lines and writes carry their meaning, not a colour", () =>
		{
			var (view, c) = Connect();
			using (view) using (c)
			{
				c.Next();
				view.Line(Style.Heading, "── The Sleeping Hound ──");
				view.Write(Style.Prompt, "> ");
				view.Line();
				var a = c.Next(); var b = c.Next(); var blank = c.Next();
				T.Eq($"{a.Type}|{a.Style}|{a.Text}", "line|Heading|── The Sleeping Hound ──");
				T.Eq($"{b.Type}|{b.Style}|{b.Text}", "write|Prompt|> ");
				T.Eq($"{blank.Type}|{blank.Style}|{blank.Text}", "line|Plain|");
			}
		});
		T.Run("speech streams in pieces, then ends; thinking turns on and off", () =>
		{
			var (view, c) = Connect();
			using (view) using (c)
			{
				c.Next();
				using var cts = new CancellationTokenSource();
				var thinking = view.ThinkingAsync(cts.Token);
				var on = c.Next();
				cts.Cancel(); thinking.Wait(TimeSpan.FromSeconds(5));
				var off = c.Next();
				view.Speech("*glances up* Morn");
				view.Speech("ing.");
				view.SpeechEnd();
				T.Eq($"{on.Type}:{on.On}|{off.Type}:{off.On}", "thinking:True|thinking:False");
				var s1 = c.Next(); var s2 = c.Next(); var end = c.Next();
				T.Eq(s1.Text + s2.Text, "*glances up* Morning.");
				T.Eq(s1.Actions, true);
				T.Eq(end.Type, "speech_end");
			}
		});
		T.Run("reading input asks the client, and returns what it sends", () =>
		{
			var (view, c) = Connect();
			using (view) using (c)
			{
				c.Next();
				var read = Task.Run(() => view.ReadLine());
				T.Eq(c.Next().Type, "input_request");
				c.Send("talk keld");
				T.True(read.Wait(TimeSpan.FromSeconds(5)), "ReadLine didn't return");
				T.Eq(read.Result, "talk keld");
			}
		});
		T.Run("lines sent before hanging up are still read, then it reads as quit", () =>
		{
			var (view, c) = Connect();
			using (view)
			{
				c.Next();
				c.Send("look");
				c.Tcp.Client.Shutdown(SocketShutdown.Send);
				var first = Task.Run(() => view.ReadLine());
				T.True(first.Wait(TimeSpan.FromSeconds(5)), "first read hung");
				T.Eq(first.Result, "look");
				var second = Task.Run(() => view.ReadLine());
				T.True(second.Wait(TimeSpan.FromSeconds(5)), "read after hang-up hung");
				T.Eq(second.Result, "quit");
				c.Dispose();
			}
		});
		T.Run("state arrives as data: place, options with their numbers, time, journal", () =>
		{
			var (view, c) = Connect();
			using (view) using (c)
			{
				c.Next();
				view.State(new GameSnapshot("location",
					new GameTime(1, 8, 0, "Monday", "mild and overcast"),
					new PlaceInfo("sleeping_hound_bar", "The Sleeping Hound", "The bar is quiet."),
					new[]
					{
						new MenuOption(2, "person", "A heavy-set man", "corin_maret"),
						new MenuOption(4, "exit", "The Kitchen (closed)", "sleeping_hound_kitchen", Available: false),
					},
					null,
					new[] { new JournalLine(1, "Krad writes under the name Kraps.", "Krad") }));
				var line = c.In.ReadLine()!;
				T.True(line.Contains("\"type\":\"state\"") && line.Contains("\"weekday\":\"Monday\"")
					&& line.Contains("\"number\":4") && line.Contains("\"available\":false")
					&& line.Contains("\"kind\":\"person\"") && !line.Contains("\"talking\""), line);
			}
		});
		T.Run("unknown or malformed client messages are ignored", () =>
		{
			var (view, c) = Connect();
			using (view) using (c)
			{
				c.Next();
				c.Out.WriteLine("not json");
				c.Out.WriteLine("{\"type\":\"wave\"}");
				c.Send("hello there");
				var read = Task.Run(() => view.ReadLine());
				T.True(read.Wait(TimeSpan.FromSeconds(5)), "ReadLine didn't return");
				T.Eq(read.Result, "hello there");
			}
		});
	}
}
