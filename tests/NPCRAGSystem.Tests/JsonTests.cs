using System.Text.Json;
using NPCRAGSystem.Utils;

namespace NPCRAGSystem.Tests;

public static class JsonTests
{
	private static List<string> Contents(string raw) => LlmJson.ParseList(raw, e => e.ValueKind == JsonValueKind.Array
		? e.EnumerateArray().Select(x => x.GetProperty("content").GetString()!).ToList()
		: new List<string> { e.GetProperty("content").GetString()! });

	public static void All()
	{
		T.Run("a wrapped list unwraps", () =>
			T.Eq(string.Join("|", Contents("{\"memories\":[{\"content\":\"a\"},{\"content\":\"b\"}]}")), "a|b"));
		T.Run("an invented wrapper key unwraps (the fine-tune's habit)", () =>
			T.Eq(string.Join("|", Contents("{\"consolidatedMemories\":[{\"content\":\"a\"}]}")), "a"));
		T.Run("a single object still parses", () =>
			T.Eq(string.Join("|", Contents("{\"content\":\"solo\",\"fidelity\":0.7}")), "solo"));
		T.Run("an empty wrapped list is empty", () =>
			T.Eq(Contents("{\"memories\":[]}").Count, 0));
		T.Run("strings come out of {lines: [...]}", () =>
			T.Eq(string.Join("|", LlmJson.ParseStrings("{\"lines\":[\"x\",\"y\"]}") ?? new()), "x|y"));
	}
}
