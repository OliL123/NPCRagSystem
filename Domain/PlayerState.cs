using System.Text.Json.Serialization;

namespace NPCRAGSystem.Domain;

public class JournalEntry
{
    [JsonPropertyName("flag")] public string Flag { get; set; } = string.Empty;
    [JsonPropertyName("text")] public string Text { get; set; } = string.Empty;
    [JsonPropertyName("source")] public string Source { get; set; } = string.Empty;
    [JsonPropertyName("day")] public int Day { get; set; }
}

public class PlayerState
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("has_completed_intro")]
    public bool HasCompletedIntro { get; set; } = false;

    [JsonPropertyName("known_npcs")]
    public List<string> KnownNpcs { get; set; } = new();

    // Generic world/quest flags the player has tripped (e.g. "gate_south_cleared").
    [JsonPropertyName("flags")]
    public List<string> Flags { get; set; } = new();

    // What the player has found out: one entry per clue disclosed, in the authored wording (not
    // the NPC's phrasing), so a clue is recorded exactly as written even if it was said clumsily.
    [JsonPropertyName("journal")]
    public List<JournalEntry> Journal { get; set; } = new();

    // What the player looks like on sight — injected into NPC prompts so appearance
    // reactions are grounded rather than confabulated. Fixed for the pilot.
    [JsonPropertyName("appearance")]
    public string Appearance { get; set; } =
        "a road-weary traveller of average height and build, with black hair, and nothing else remarkable about them";
}
