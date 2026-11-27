namespace NPCRAGSystem.Utils;

// Counts spoken sentences in an NPC reply so it can be cut off at a hard limit, live while it
// streams. The model is asked to stay within the limit; this is what guarantees it, which also
// stops the length "snowball" (a long reply in history teaches the next reply to be longer).
public static class SentenceLimiter
{
	private const string Terminators = ".!?";
	private const string Closers = "\"'”’)]";

	// Index just past the end of the nth sentence, or -1 if the text doesn't contain n complete
	// sentences yet. `atEnd` says the text is final: a terminator at the very end of a streaming
	// buffer might still be followed by more ("3." → "3.5"), so it only counts once it's final.
	//
	// Rules: a run of . ! ? (plus any closing quote or bracket) followed by whitespace ends a
	// sentence, unless the next word starts lowercase ("Well... maybe"), which reads as one
	// sentence. Punctuation inside *action beats* doesn't count.
	public static int EndOfSentences(string text, int n, bool atEnd)
	{
		if (n <= 0 || string.IsNullOrEmpty(text)) return -1;

		int count = 0;
		bool inAction = false;
		int i = 0;
		while (i < text.Length)
		{
			char c = text[i];
			if (c == '*') { inAction = !inAction; i++; continue; }
			if (inAction || Terminators.IndexOf(c) < 0) { i++; continue; }

			int j = i;
			while (j < text.Length && Terminators.IndexOf(text[j]) >= 0) j++;
			while (j < text.Length && Closers.IndexOf(text[j]) >= 0) j++;

			bool isEnd;
			if (j >= text.Length)
			{
				if (!atEnd) return -1;   // can't tell yet
				isEnd = true;
			}
			else if (char.IsWhiteSpace(text[j]))
			{
				int k = j;
				while (k < text.Length && char.IsWhiteSpace(text[k])) k++;
				if (k >= text.Length)
				{
					if (!atEnd) return -1;
					isEnd = true;
				}
				else
				{
					isEnd = !char.IsLower(text[k]);
				}
			}
			else
			{
				isEnd = false;   // "3.5", "e.g.x", etc.
			}

			if (isEnd && ++count == n) return j;
			i = j;
		}
		return -1;
	}

	// The text cut down to at most n sentences (whole text if it's already within the limit).
	public static string Trim(string text, int n)
	{
		if (n <= 0) return text;
		var end = EndOfSentences(text, n, atEnd: true);
		return end >= 0 ? text[..end].TrimEnd() : text;
	}
}
