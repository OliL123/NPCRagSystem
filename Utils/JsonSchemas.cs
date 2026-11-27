namespace NPCRAGSystem.Utils;

// JSON Schemas for structured LLM calls, passed as Ollama's `format`. Ollama's JSON mode forces
// an object at the root, so a call that wants a list asks for an object wrapping one
// ({"memories": [...]}) and the schema pins the key name. Without the schema the fine-tune
// invents its own wrapper keys ({"consolidatedMemories": ...}, or just {}), and every memory
// the parser can't find is silently lost.
public static class JsonSchemas
{
	// Per-turn memory extraction: content + fidelity + nature.
	public const string MemoryList = """
		{
		  "type": "object",
		  "properties": {
		    "memories": {
		      "type": "array",
		      "items": {
		        "type": "object",
		        "properties": {
		          "content":  { "type": "string" },
		          "fidelity": { "type": "number" },
		          "nature":   { "type": "string", "enum": ["fact", "claim", "joke", "deduction", "accusation"] }
		        },
		        "required": ["content", "fidelity", "nature"]
		      }
		    }
		  },
		  "required": ["memories"]
		}
		""";

	// Session consolidation: content + fidelity (metadata is inherited from the originals).
	public const string ConsolidatedMemoryList = """
		{
		  "type": "object",
		  "properties": {
		    "memories": {
		      "type": "array",
		      "items": {
		        "type": "object",
		        "properties": {
		          "content":  { "type": "string" },
		          "fidelity": { "type": "number" }
		        },
		        "required": ["content", "fidelity"]
		      }
		    }
		  },
		  "required": ["memories"]
		}
		""";

	// A plain list of strings, e.g. gossip retellings.
	public const string StringLines = """
		{
		  "type": "object",
		  "properties": {
		    "lines": { "type": "array", "items": { "type": "string" } }
		  },
		  "required": ["lines"]
		}
		""";
}
