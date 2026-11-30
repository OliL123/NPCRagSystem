using NPCRAGSystem.Configuration;

namespace NPCRAGSystem.Tests;

// Where the model server is (a playtester pointing the game at a host PC).
public static class ConfigTests
{
	public static void All()
	{
		T.Run("a bare address gets a scheme and Ollama's port", () =>
		{
			T.Eq(ModelEndpoint.Normalise("100.64.0.5"), "http://100.64.0.5:11434");
			T.Eq(ModelEndpoint.Normalise("myhost:8080/"), "http://myhost:8080");
			T.Eq(ModelEndpoint.Normalise("https://gpu.example:11434"), "https://gpu.example:11434");
		});
		T.Run("the launch argument wins, then settings.json, then the default", () =>
		{
			var path = Path.Combine(Path.GetTempPath(), $"npcrag_settings_{Guid.NewGuid():N}.json");
			try
			{
				File.WriteAllText(path, "{ \"ollama_url\": \"10.0.0.2\" }");
				T.Eq(ModelEndpoint.Resolve(new[] { "--ollama", "10.0.0.9" }, path), "http://10.0.0.9:11434");
				if (Environment.GetEnvironmentVariable("NPCRAG_OLLAMA_URL") == null)
				{
					T.Eq(ModelEndpoint.Resolve(Array.Empty<string>(), path), "http://10.0.0.2:11434");
					T.Eq(ModelEndpoint.Resolve(Array.Empty<string>(), path + ".missing"), ModelEndpoint.Default);
				}
			}
			finally { if (File.Exists(path)) File.Delete(path); }
		});
	}
}
