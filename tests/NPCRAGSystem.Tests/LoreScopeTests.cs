using NPCRAGSystem.Domain;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.RAG.Classification;
using NPCRAGSystem.RAG.Retrieval;

namespace NPCRAGSystem.Tests;

public static class LoreScopeTests
{
	private static readonly LoreManifest Manifest = new(new()
	{
		["scholar_book.txt"] = new() { KnownBy = new() { "class:scholar" } },
	});

	private static DocumentChunk Chunk(string id, string file, float[] emb, params Topic[] tags) =>
		new() { ID = id, SourceTxtFile = file, ChunkContent = id, Embedding = emb, Tags = tags.ToList() };

	public static void All()
	{
		var mason = new NpcState { Id = "keld", Name = "Keld", KnowledgeTags = new() { "class:working" } };
		var scholar = new NpcState { Id = "sicart", Name = "Sicart", KnowledgeTags = new() { "class:scholar" } };

		T.Run("unlisted lore files are open to everyone", () =>
			T.True(Manifest.Allows(Chunk("c", "food.txt", new[] { 1f }), mason), "should allow"));
		T.Run("a scholars-only file is closed to a mason", () =>
			T.True(!Manifest.Allows(Chunk("c", "scholar_book.txt", new[] { 1f }), mason), "should deny"));
		T.Run("a scholars-only file is open to a scholar", () =>
			T.True(Manifest.Allows(Chunk("c", "scholar_book.txt", new[] { 1f }), scholar), "should allow"));

		T.Run("search never falls back to forbidden lore", () =>
		{
			// The only chunk matching the query's direction is in the forbidden file. The old topic
			// fallback ("pool too small, search everything") would have returned it.
			var store = new InMemoryLoreData();
			store.Add(Chunk("forbidden", "scholar_book.txt", new[] { 1f, 0f }, Topic.History));
			store.Add(Chunk("ok", "food.txt", new[] { 0f, 1f }));
			var hits = store.Search(new[] { 1f, 0f }, topNumChunk: 5, topics: new() { Topic.History },
				allowed: c => Manifest.Allows(c, mason));
			T.True(hits.All(h => h.Chunk.ID != "forbidden"), "forbidden chunk returned");
			T.Eq(hits.Count, 1, "allowed hits");
		});
	}
}
