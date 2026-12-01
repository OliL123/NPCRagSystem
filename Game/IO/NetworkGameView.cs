using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPCRAGSystem.Game.IO;

// The game over a local socket, for a front end in another process (Unity). One JSON object per
// line, both ways (docs/design/engine_protocol.md):
//   engine → client: hello, line, write, speech, speech_end, thinking, input_request, state, bye
//   client → engine: input
// Listens on 127.0.0.1 only: the player's own machine, never the network.
public sealed class NetworkGameView : IGameView, IDisposable
{
	public const int ProtocolVersion = 1;

	private readonly TcpClient _client;
	private readonly StreamWriter _out;
	private readonly BlockingCollection<string> _inputs = new();
	private readonly object _sendLock = new();
	private volatile bool _closed;

	private static readonly JsonSerializerOptions Json = new()
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,   // snapshot fields: day, weekday, menu "number"…
	};

	// One message from the engine. Only the fields a type uses are sent.
	public sealed record Event(
		[property: JsonPropertyName("type")] string Type,
		[property: JsonPropertyName("style")] string? Style = null,
		[property: JsonPropertyName("text")] string? Text = null,
		[property: JsonPropertyName("actions")] bool? Actions = null,
		[property: JsonPropertyName("on")] bool? On = null,
		[property: JsonPropertyName("protocol")] int? Protocol = null,
		[property: JsonPropertyName("state")] GameSnapshot? State = null);

	private NetworkGameView(TcpClient client)
	{
		_client = client;
		var stream = client.GetStream();
		_out = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
		var reader = new StreamReader(stream, new UTF8Encoding(false));
		new Thread(() => ReadLoop(reader)) { IsBackground = true, Name = "client-input" }.Start();
		Send(new Event("hello", Protocol: ProtocolVersion));
	}

	// Waits for one client on 127.0.0.1:port. Port 0 picks a free one; the chosen port is
	// reported through onListening (a launcher reads it from the engine's stdout).
	public static async Task<NetworkGameView> ListenAsync(int port, Action<int>? onListening = null, CancellationToken ct = default)
	{
		var listener = new TcpListener(IPAddress.Loopback, port);
		listener.Start();
		try
		{
			onListening?.Invoke(((IPEndPoint)listener.LocalEndpoint).Port);
			var client = await listener.AcceptTcpClientAsync(ct);
			client.NoDelay = true;
			return new NetworkGameView(client);
		}
		finally { listener.Stop(); }
	}

	// For tests: wrap an already-connected socket.
	public static NetworkGameView FromClient(TcpClient client) => new(client);

	public static Event? Parse(string json)
	{
		try { return JsonSerializer.Deserialize<Event>(json, Json); }
		catch (JsonException) { return null; }
	}

	public static string Serialise(Event e) => JsonSerializer.Serialize(e, Json);

	// ── IGameView ────────────────────────────────────────────────────────────
	public void Line() => Send(new Event("line", nameof(Style.Plain), ""));
	public void Line(string text) => Send(new Event("line", nameof(Style.Plain), text));
	public void Line(Style style, string text) => Send(new Event("line", style.ToString(), text));
	public void Write(string text) => Send(new Event("write", nameof(Style.Plain), text));
	public void Write(Style style, string text) => Send(new Event("write", style.ToString(), text));
	public void Speech(string chunk, bool styleActions = true) => Send(new Event("speech", Text: chunk, Actions: styleActions));
	public void SpeechEnd() => Send(new Event("speech_end"));

	public async Task ThinkingAsync(CancellationToken ct)
	{
		Send(new Event("thinking", On: true));
		try { await Task.Delay(Timeout.Infinite, ct); }
		catch (TaskCanceledException) { }
		finally { Send(new Event("thinking", On: false)); }
	}

	// Blocks until the client sends a line. A dropped connection reads as "quit", so the game
	// saves and exits rather than waiting forever (or treating it as the player staying silent).
	public string? ReadLine()
	{
		// Lines already received are still read after the client hangs up.
		Send(new Event("input_request"));
		try { return _inputs.Take(); }
		catch (InvalidOperationException) { return "quit"; }   // completed: client gone
	}

	public void State(GameSnapshot snapshot) => Send(new Event("state", State: snapshot));

	public void Bye() => Send(new Event("bye"));

	public void Dispose()
	{
		_closed = true;
		_inputs.CompleteAdding();
		try { _client.Close(); } catch { /* already gone */ }
	}

	// ── Plumbing ─────────────────────────────────────────────────────────────
	private void Send(Event e)
	{
		if (_closed) return;
		try { lock (_sendLock) _out.WriteLine(Serialise(e)); }
		catch (Exception ex) when (ex is IOException or ObjectDisposedException) { Close(); }
	}

	private void ReadLoop(StreamReader reader)
	{
		try
		{
			string? line;
			while ((line = reader.ReadLine()) != null)
			{
				var msg = Parse(line);
				if (msg?.Type == "input") _inputs.Add(msg.Text ?? "");
			}
		}
		catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException) { }
		Close();
	}

	private void Close()
	{
		_closed = true;
		if (!_inputs.IsAddingCompleted) _inputs.CompleteAdding();
	}
}
