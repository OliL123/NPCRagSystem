using System.Text.Json;

namespace NPCRAGSystem.Configuration;

// Where the Ollama server is. Lets a playtester run the game on their own machine while the
// model runs on a host PC (reached over a private network such as Tailscale; never expose
// Ollama to the open internet, it has no password).
public static class ModelEndpoint
{
	public const string Default = "http://localhost:11434";

	// First of: "--ollama <url>" launch arg, NPCRAG_OLLAMA_URL, "ollama_url" in settings.json, Default.
	public static string Resolve(string[] args, string settingsPath)
	{
		var i = Array.FindIndex(args, a => a.Equals("--ollama", StringComparison.OrdinalIgnoreCase));
		if (i >= 0 && i + 1 < args.Length) return Normalise(args[i + 1]);

		var env = Environment.GetEnvironmentVariable("NPCRAG_OLLAMA_URL");
		if (!string.IsNullOrWhiteSpace(env)) return Normalise(env);

		var fromFile = FromSettings(settingsPath);
		return fromFile != null ? Normalise(fromFile) : Default;
	}

	// Which chat model to use without asking: "--model <name>", else "model" in settings.json.
	// Null = the picker decides (NPCRAG_MODEL, or it asks; console play only).
	public static string? ForcedModel(string[] args, string settingsPath)
	{
		var i = Array.FindIndex(args, a => a.Equals("--model", StringComparison.OrdinalIgnoreCase));
		if (i >= 0 && i + 1 < args.Length) return args[i + 1].Trim();
		return FromSettings(settingsPath, "model");
	}

	public static string? FromSettings(string path, string key = "ollama_url")
	{
		if (!File.Exists(path)) return null;
		try
		{
			using var doc = JsonDocument.Parse(File.ReadAllText(path));
			return doc.RootElement.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String
				&& !string.IsNullOrWhiteSpace(v.GetString())
				? v.GetString()!.Trim()
				: null;
		}
		catch (JsonException)
		{
			Console.WriteLine($"  [settings] {path} isn't valid JSON; using the default model address.");
			return null;
		}
	}

	// "100.64.0.5" or "myhost:11434" → "http://100.64.0.5:11434"; trailing slash removed.
	public static string Normalise(string url)
	{
		url = url.Trim().TrimEnd('/');
		if (!url.Contains("://")) url = "http://" + url;
		var hostPart = url[(url.IndexOf("://", StringComparison.Ordinal) + 3)..];
		if (!hostPart.Contains(':')) url += ":11434";
		return url;
	}
}
