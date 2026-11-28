namespace NPCRAGSystem.Interfaces.Core;

public interface IPlayerState
{
    string Name { get; }
    string Appearance { get; }
    bool HasCompletedIntro { get; }
    bool IsNpcKnown(string npcId);
    // World/clue flags the player holds — what the knowledge gate checks requires_flags against.
    IReadOnlyCollection<string> Flags { get; }
    IReadOnlyList<NPCRAGSystem.Domain.JournalEntry> Journal { get; }
    Task<bool> RecordDiscoveryAsync(string flag, string text, string source, int day, bool persist = true);
    Task SetNameAsync(string name, bool persist = true);
    Task CompleteIntroAsync(bool persist = true);
    Task RevealNpcAsync(string npcId, bool persist = true);
    Task SaveAsync();
}
