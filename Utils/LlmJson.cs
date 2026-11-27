using System.Text.Json;

namespace NPCRAGSystem.Utils;

// Helpers for pulling JSON out of an LLM reply. Small models wrap JSON in preamble/markdown
// fences, append trailing prose, or truncate the final object mid-array — every structured
// call has to cope with that. This centralises the handling so the call sites don't each
// re-implement it. (Reasoning is suppressed at the source via OllamaLlmService's think:false,
// so no <think> stripping is needed here.)
public static class LlmJson
{
    private static readonly char[] Open  = { '{', '[' };
    private static readonly char[] Close = { '}', ']' };

    // Trim everything outside the JSON value: from the first '{'/'[' to the last '}'/']'.
    // Handles preamble, markdown fences and trailing chatter. Falls back to the trimmed
    // input if no brackets are present.
    public static string Extract(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;
        int start = raw.IndexOfAny(Open);
        if (start < 0) return raw.Trim();
        int end = raw.LastIndexOfAny(Close);
        return end > start ? raw[start..(end + 1)].Trim() : raw[start..].Trim();
    }

    // Repair a truncated JSON array of objects (a common small-model failure): keep through
    // the last complete '}', then wrap as an array. Returns null if there's no complete
    // object to salvage.
    public static string? RepairTruncatedArray(string extracted)
    {
        int lastClose = extracted.LastIndexOf('}');
        if (lastClose < 0) return null;
        var partial = extracted[..(lastClose + 1)];
        return partial.TrimStart().StartsWith('[') ? partial + "]" : $"[{partial}]";
    }

    // Extract + parse an LLM reply into a list via the caller's element parser, tolerating
    // preamble/suffix and a truncated trailing object. Subsumes the old "" / "[]" / "NONE"
    // special-cases: any unparseable reply simply yields an empty list. Never throws.
    public static List<T> ParseList<T>(string raw, Func<JsonElement, List<T>> parse)
    {
        var extracted = Extract(raw);
        foreach (var candidate in new[] { extracted, RepairTruncatedArray(extracted) })
        {
            if (candidate == null) continue;
            try
            {
                using var doc = JsonDocument.Parse(candidate);
                return parse(UnwrapList(doc.RootElement));
            }
            catch { /* try the repaired form, else fall through to empty */ }
        }
        return new List<T>();
    }

    // Ollama's JSON mode forces an object root, so a list arrives wrapped: {"memories": [...]}
    // (or, without a schema, under whatever key the model invents). If the root is an object
    // whose only array-valued property is that list, return the array; otherwise the root
    // unchanged, so a genuine single item ({"content": ...}) still parses as before.
    public static JsonElement UnwrapList(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object) return root;

        JsonElement? onlyArray = null;
        foreach (var prop in root.EnumerateObject())
        {
            if (prop.Value.ValueKind != JsonValueKind.Array) continue;
            if (onlyArray != null) return root;   // more than one list: ambiguous, leave it
            onlyArray = prop.Value;
        }
        return onlyArray ?? root;
    }

    // Pull a list of strings out of a reply shaped {"lines": [...]} (or a bare array).
    public static List<string>? ParseStrings(string raw)
    {
        try
        {
            using var doc = JsonDocument.Parse(Extract(raw));
            var list = UnwrapList(doc.RootElement);
            if (list.ValueKind != JsonValueKind.Array) return null;
            return list.EnumerateArray()
                .Where(e => e.ValueKind == JsonValueKind.String)
                .Select(e => e.GetString() ?? string.Empty)
                .Where(s => s.Length > 0)
                .ToList();
        }
        catch { return null; }
    }

    // Extract + deserialise to T, tolerating preamble/suffix. Returns default(T) on failure.
    public static T? Deserialize<T>(string raw, JsonSerializerOptions? options = null)
    {
        try { return JsonSerializer.Deserialize<T>(Extract(raw), options); }
        catch { return default; }
    }
}
