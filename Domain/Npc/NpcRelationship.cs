using System.Text.Json.Serialization;

namespace NPCRAGSystem.Domain.Npc;

public class NpcRelationship
{
	[JsonPropertyName("npc_id")]
	public string NpcId { get; set; } = string.Empty;

	[JsonPropertyName("trust")]
	public float Trust { get; set; } = 0.0f;

	// How much this NPC confides in the other — gates sharing of *sensitive* gossip
	// (accusations, uncertain claims, rumours) independently of plain trust. Null means
	// "defaults to trust". Lower it on e.g. parent→child links to share news but not secrets.
	[JsonPropertyName("confide")]
	public float? Confide { get; set; }

	// Effective confide level — falls back to trust when not authored
	[JsonIgnore]
	public float EffectiveConfide => Confide ?? Trust;

	[JsonPropertyName("last_contact")]
	public string? LastContact { get; set; } = null;

	[JsonPropertyName("shared_secrets")]
	public List<string> SharedSecrets { get; set; } = new();

	// ── People in the prompt (docs/design/knowledge_gate.md, section 12c) ─────────────
	// What this person is to the NPC, in plain words ("wife", "son", "friend", "answers_to").
	// Plain words because there's no gender field; RelationshipTypes maps them to checkable pairs.
	[JsonPropertyName("types")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<string>? Types { get; set; }

	// How the NPC feels about them, -1 (can't stand them) to 1 (cares deeply). Separate from trust:
	// you can love your son and not trust what he's up to. Null = not authored (not mentioned).
	[JsonPropertyName("warmth")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public float? Warmth { get; set; }

	// Authored depth about this relationship. Each note is a knowledge item (can be guarded or
	// secret) and only enters the gate when this person is in play.
	[JsonPropertyName("notes")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<NpcMemory>? Notes { get; set; }

	// ── World graph (docs/design/world_graph.md, section 4) ──────────────────────────
	// "current" (default) or "former": a tie that has ended ("your former employer"). A death is
	// recorded on the person (alive: false), not here.
	[JsonPropertyName("status")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Status { get; set; }

	[JsonIgnore]
	public bool IsFormer => string.Equals(Status, "former", StringComparison.OrdinalIgnoreCase);

	// Whether the tie itself is something they'd tell anyone (public), only someone they trust
	// (guarded), or keep hidden (secret). Unset = the default for its type (lover → secret).
	[JsonPropertyName("disclosure")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? DisclosureValue { get; set; }

	[JsonIgnore]
	public string Disclosure => DisclosureValue ?? RelationshipTypes.DefaultDisclosure(Types);

	[JsonPropertyName("trust_required")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public float? TrustRequired { get; set; }

	// How much this NPC knows of where the other person is: "none", "routine" (their usual habits)
	// or "live" (where they are right now). Unset = familiarity.json's default for the tie's kind.
	[JsonPropertyName("whereabouts")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Whereabouts { get; set; }

	// What they say instead when trust hides the tie. Authored by hand.
	[JsonPropertyName("cover")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Cover { get; set; }
}

// The relationship words the data may use, and the pairs code can check both ways.
public static class RelationshipTypes
{
	// word → (kind, kind the other side should hold)
	private static readonly Dictionary<string, (string Kind, string Reverse)> Words = new(StringComparer.OrdinalIgnoreCase)
	{
		["wife"] = ("spouse", "spouse"), ["husband"] = ("spouse", "spouse"), ["spouse"] = ("spouse", "spouse"),
		["partner"] = ("partner", "partner"), ["lover"] = ("lover", "lover"),
		["mother"] = ("parent", "child"), ["father"] = ("parent", "child"), ["parent"] = ("parent", "child"),
		["son"] = ("child", "parent"), ["daughter"] = ("child", "parent"), ["child"] = ("child", "parent"),
		["brother"] = ("sibling", "sibling"), ["sister"] = ("sibling", "sibling"), ["sibling"] = ("sibling", "sibling"),
		["kin"] = ("kin", "kin"), ["household"] = ("household", "household"),
		["friend"] = ("friend", ""), ["colleague"] = ("colleague", ""), ["employer"] = ("employer", "employee"),
		["employee"] = ("employee", "employer"), ["answers_to"] = ("answers_to", ""), ["rival"] = ("rival", ""),
		["enemy"] = ("enemy", ""), ["neighbour"] = ("neighbour", ""), ["regular"] = ("regular", ""),
		["contact"] = ("contact", ""), ["mentor"] = ("mentor", "student"), ["student"] = ("student", "mentor"),
		["patron"] = ("patron", "protégé"), ["protégé"] = ("protégé", "patron"), ["protege"] = ("protégé", "patron"),
		["client"] = ("client", ""),
	};

	// Family and household: shown with ages and where they live.
	private static readonly HashSet<string> Close = new(StringComparer.OrdinalIgnoreCase)
		{ "spouse", "partner", "lover", "parent", "child", "sibling", "kin", "household" };

	public static bool IsKnown(string word) => Words.ContainsKey(word);
	public static string KindOf(string word) => Words.TryGetValue(word, out var k) ? k.Kind : "";
	public static string ReverseOf(string word) => Words.TryGetValue(word, out var k) ? k.Reverse : "";
	public static bool IsClose(NpcRelationship r) => (r.Types ?? new()).Any(t => Close.Contains(KindOf(t)));
	public static IEnumerable<string> KindsOf(NpcRelationship r) => (r.Types ?? new()).Select(KindOf).Where(k => k.Length > 0);
	public static IReadOnlyCollection<string> AllWords => Words.Keys;

	// A lover is a secret unless authored otherwise; every other tie is public by default.
	public static string DefaultDisclosure(List<string>? types) =>
		(types ?? new()).Any(t => KindOf(t) == "lover")
			? NPCRAGSystem.Domain.Knowledge.Disclosure.Secret
			: NPCRAGSystem.Domain.Knowledge.Disclosure.Public;
}
