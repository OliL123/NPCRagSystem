using NPCRAGSystem.Domain.Knowledge;
using NPCRAGSystem.Domain.Npc;
using NPCRAGSystem.Knowledge;
using NPCRAGSystem.RAG.Pipeline;

namespace NPCRAGSystem.Tests;

// Relationships, the world graph and the [PEOPLE IN YOUR LIFE] block
// (docs/design/knowledge_gate.md 12c; docs/design/world_graph.md).
public static class PeopleTests
{
	private static readonly PeopleTopics Topics = new(new()
	{
		new() { Id = "family", General = true, Kinds = new() { "spouse", "partner", "parent", "child", "sibling", "kin", "household" },
			Words = new() { "family", "home", "live with" } },
		new() { Id = "spouse", Kinds = new() { "spouse", "partner" }, Words = new() { "wife", "husband", "married" } },
		new() { Id = "children", Kinds = new() { "child" }, Words = new() { "kids", "son", "daughter", "little one" } },
		new() { Id = "lover", Kinds = new() { "lover", "partner" }, Words = new() { "seeing anyone" } },
		new() { Id = "boss", Kinds = new() { "answers_to", "employer" }, Words = new() { "boss" } },
	});

	private static readonly Dictionary<string, KnowledgeStore.Home> Homes = new()
	{
		["hevrath_house"] = new() { Id = "hevrath_house", Label = "the Hevrath house", Place = "outer_ring" },
		["house_corruthis"] = new() { Id = "house_corruthis", Label = "House Corruthis in the Inner Ward", Place = "inner_ward" },
	};

	private static PeopleInLife.TieContext Ties(float trust) => new(trust, Home: id => Homes.GetValueOrDefault(id));

	private static Dictionary<string, NpcState> World()
	{
		var keld = new NpcState { Id = "keld", Name = "Keld", Age = 42, Pronouns = "he", Home = "hevrath_house" };
		var rulvra = new NpcState { Id = "rulvra", Name = "Rulvra", Age = 45, Pronouns = "she", Home = "house_corruthis" };
		var leni = new NpcState { Id = "leni", Name = "Leni", Age = 15, Pronouns = "she", Home = "hevrath_house" };
		var raimon = new NpcState { Id = "raimon", Name = "Raimon", Age = 38 };
		var maud = new NpcState { Id = "maud", Name = "Maud", Pronouns = "she" };
		keld.Relationships.Add(new NpcRelationship
		{
			NpcId = "rulvra", Types = new() { "wife" }, Warmth = 0.9f, Trust = 0.95f,
			Notes = new() { new NpcMemory { Content = "Rulvra is a nanny at House Corruthis.", DisclosureValue = Disclosure.Guarded, TrustRequired = 0.4f } },
		});
		keld.Relationships.Add(new NpcRelationship { NpcId = "leni", Types = new() { "daughter" }, Warmth = 0.95f, Trust = 0.92f });
		keld.Relationships.Add(new NpcRelationship { NpcId = "raimon", Types = new() { "contact" }, Warmth = -0.4f, Trust = 0.3f });
		keld.Relationships.Add(new NpcRelationship { NpcId = "maud", Types = new() { "lover" }, Warmth = 0.8f, Trust = 0.8f });
		rulvra.Relationships.Add(new NpcRelationship { NpcId = "keld", Types = new() { "husband" }, Trust = 0.9f });
		leni.Relationships.Add(new NpcRelationship { NpcId = "keld", Types = new() { "father" }, Trust = 0.9f });
		maud.Relationships.Add(new NpcRelationship { NpcId = "keld", Types = new() { "lover" }, Trust = 0.8f });
		return new() { ["keld"] = keld, ["rulvra"] = rulvra, ["leni"] = leni, ["raimon"] = raimon, ["maud"] = maud };
	}

	private static List<PeopleInLife.Person> InPlay(Dictionary<string, NpcState> w, string line,
		bool meaning = false, IReadOnlySet<string>? carried = null) =>
		PeopleInLife.InPlay(w["keld"], id => w.GetValueOrDefault(id),
			new PeopleInLife.Signals(line, line, meaning, carried), Topics);

	private static string Names(IEnumerable<PeopleInLife.Person> p) => string.Join(",", p.Select(x => x.Other.Name));

	private static string Block(Dictionary<string, NpcState> w, string line, float trust = 0.1f) =>
		PeopleInLife.Render(w["keld"], InPlay(w, line), Ties(trust));

	public static void All()
	{
		// ── Who comes in ──
		T.Run("nobody is in the prompt for an unrelated line", () =>
			T.Eq(Names(InPlay(World(), "What's the work like at the yard?")), ""));
		T.Run("a family word brings in public family, not a secret lover", () =>
			T.Eq(Names(InPlay(World(), "Got family?")), "Rulvra,Leni"));
		T.Run("a family question by meaning does the same", () =>
			T.Eq(Names(InPlay(World(), "Anyone waiting for you?", meaning: true)), "Rulvra,Leni"));
		T.Run("an aimed word brings in only that kind", () =>
			T.Eq(Names(InPlay(World(), "How are the kids?")), "Leni"));
		T.Run("an aimed word can bring in a secret tie", () =>
			T.Eq(Names(InPlay(World(), "Are you seeing anyone?")), "Maud"));
		T.Run("a name brings in anyone, as a whole word only", () =>
		{
			T.Eq(Names(InPlay(World(), "Seen Raimon about?")), "Raimon");
			T.Eq(Names(InPlay(World(), "Raimondo's stall")), "");
		});
		T.Run("someone brought in last turn stays one more turn", () =>
			T.Eq(Names(InPlay(World(), "How old is she?", carried: new HashSet<string> { "leni" })), "Leni"));

		// ── What the lines say ──
		T.Run("lives with you comes from a shared home", () =>
		{
			var b = Block(World(), "Got family?");
			T.True(b.Contains("Leni (15), your daughter. She lives with you. You care for her deeply and trust her completely."), b);
		});
		T.Run("the NPC's own home comes first, household before those living away", () =>
		{
			var b = Block(World(), "Got family?");
			T.True(b.StartsWith("- You live at the Hevrath house.") && b.IndexOf("Leni") < b.IndexOf("Rulvra"), b);
		});
		T.Run("children are counted in code", () =>
		{
			var w = World();
			w["brek"] = new NpcState { Id = "brek", Name = "Brek", Pronouns = "he", Home = "hevrath_house" };
			w["solem"] = new NpcState { Id = "solem", Name = "Solem", Pronouns = "he", Home = "hevrath_house" };
			w["keld"].Relationships.Add(new NpcRelationship { NpcId = "solem", Types = new() { "son" }, Trust = 0.9f });
			w["keld"].Relationships.Add(new NpcRelationship { NpcId = "brek", Types = new() { "son" }, Trust = 0.9f });
			var b = Block(w, "How are the kids?");
			T.True(b.Contains("You have three children: a daughter (Leni) and two sons (Solem and Brek)."), b);
		});
		T.Run("someone living elsewhere is placed by their home's label", () =>
			T.True(Block(World(), "your wife?").Contains("Rulvra (45), your wife. She lives away from you, at House Corruthis in the Inner Ward."), Block(World(), "your wife?")));
		T.Run("no pronouns means they; dislike said plainly; no age outside family", () =>
		{
			var b = Block(World(), "Raimon");
			T.True(b.Contains("Raimon, a contact of yours. You don't like them and are wary of them."), b);
		});
		T.Run("a dead wife is your late wife", () =>
		{
			var w = World(); w["rulvra"].AliveValue = false;
			var b = Block(w, "your wife?");
			T.True(b.Contains("Rulvra, your late wife. She has died. You care for her deeply.") && !b.Contains("(45)"), b);
		});
		T.Run("an ended tie is a former one", () =>
		{
			var w = World(); w["keld"].Relationships[2].Status = "former";
			T.True(Block(w, "Raimon").Contains("a former contact of yours"), Block(w, "Raimon"));
		});

		// ── Ties the player isn't trusted with ──
		T.Run("a secret tie hidden by trust, asked by role, with no cover: left out", () =>
			T.Eq(Block(World(), "Are you seeing anyone?"), ""));
		T.Run("a secret tie hidden by trust, asked by role: the cover line instead", () =>
		{
			var w = World(); w["keld"].Relationships[3].Cover = "Who has the time?";
			var b = Block(w, "Are you seeing anyone?");
			T.True(b.Contains("If you're asked about a lover, you say something like: \"Who has the time?\"") && !b.Contains("Maud"), b);
		});
		T.Run("a secret tie the player named, no cover: known, but what they are stays private", () =>
		{
			var b = Block(World(), "Do you know Maud?");
			T.True(b.Contains("Maud: you know her, but what she is to you is private") && !b.Contains("lover"), b);
		});
		T.Run("a trusted player is told the secret tie", () =>
			T.True(Block(World(), "Maud", trust: 0.9f).Contains("Maud, your lover."), Block(World(), "Maud", trust: 0.9f)));
		T.Run("a guarded tie just short of trust is held back", () =>
		{
			var w = World(); w["keld"].Relationships[3].DisclosureValue = Disclosure.Guarded; w["keld"].Relationships[3].TrustRequired = 0.5f;
			T.True(Block(w, "Maud", trust: 0.4f).Contains("You'd rather not tell this person what she is to you yet."), Block(w, "Maud", 0.4f));
		});
		T.Run("a hidden tie's notes stay out of the gate", () =>
		{
			var w = World(); w["keld"].Relationships[3].Notes = new() { new NpcMemory { Content = "We meet at the river." } };
			T.Eq(PeopleInLife.Notes(InPlay(w, "Maud"), Ties(0.1f)).Count(), 0, "stranger");
			T.Eq(PeopleInLife.Notes(InPlay(w, "Maud"), Ties(0.9f)).Count(), 1, "trusted");
		});
		T.Run("relationship notes go through the gate (guarded hidden from a stranger)", () =>
		{
			var w = World();
			var notes = PeopleInLife.Notes(InPlay(w, "your wife?"), Ties(0.1f));
			var stranger = KnowledgeGate.Run(new GateContext(w["keld"], new HashSet<string>(), 0.1f, false), Array.Empty<NpcMemory>(), _ => null, ownExtras: notes);
			var friend = KnowledgeGate.Run(new GateContext(w["keld"], new HashSet<string>(), 0.6f, false), Array.Empty<NpcMemory>(), _ => null, ownExtras: notes);
			T.Eq(stranger.Known.Count, 0, "stranger sees the note");
			T.Eq(friend.Known.Count, 1, "friend should see the note");
		});
		T.Run("the people block reaches the persona", () =>
		{
			var w = World();
			var gate = KnowledgeGate.Run(new GateContext(w["keld"], new HashSet<string>(), 0.1f, false), Array.Empty<NpcMemory>(), _ => null);
			gate.People = Block(w, "Got family?");
			var p = PersonaBuilder.Build(w["keld"], knowledge: gate);
			T.True(p.Contains("[PEOPLE IN YOUR LIFE") && p.Contains("say who they are to you") && p.Contains("Rulvra (45), your wife"), "people block missing");
		});

		// ── The reply check ──
		T.Run("the reply check finds 'my son' and maps it to a kind", () =>
		{
			var found = Topics.OwnTiesMentioned("Aye, my son works the yard. The son of a mason.");
			T.Eq(found.Count, 1);
			T.True(found[0].Kinds.Contains("child"), "expected child");
			T.Eq(Topics.OwnTiesMentioned("The son of a mason.").Count, 0, "'the son' isn't the NPC's own");
		});

		// ── Cover lines on memories ──
		var bad = new NpcMemory { Content = "I had three weeks without work.", DisclosureValue = Disclosure.Guarded, TrustRequired = 0.7f,
			Cover = "Had a bad patch once." };
		var keldWith = new NpcState { Id = "k", Name = "Keld", WorldMemories = new() { bad } };
		T.Run("a memory hidden by trust gives its cover line instead", () =>
		{
			var r = KnowledgeGate.Run(new GateContext(keldWith, new HashSet<string>(), 0.1f, false), Array.Empty<NpcMemory>(), _ => null);
			T.Eq(r.Covers.Count, 1); T.Eq(r.Known.Count, 0);
			var p = PersonaBuilder.Build(keldWith, knowledge: r);
			T.True(p.Contains("[IF THESE COME UP") && p.Contains("Had a bad patch once.") && !p.Contains("three weeks"), p);
		});
		T.Run("a trusted player gets the memory, not the cover", () =>
		{
			var r = KnowledgeGate.Run(new GateContext(keldWith, new HashSet<string>(), 0.9f, false), Array.Empty<NpcMemory>(), _ => null);
			T.Eq(r.Covers.Count, 0); T.Eq(r.Known.Count, 1);
		});
		T.Run("a memory waiting on a flag gets no cover", () =>
		{
			var flagged = new NpcMemory { Content = "x", Cover = "y", RequiresFlags = new() { "f" } };
			var n = new NpcState { Id = "n", Name = "N", WorldMemories = new() { flagged } };
			T.Eq(KnowledgeGate.Run(new GateContext(n, new HashSet<string>(), 0.9f, false), Array.Empty<NpcMemory>(), _ => null).Covers.Count, 0);
		});

		// ── Validator ──
		var tags = new KnowledgeTagRegistry(new());
		var store = new KnowledgeStore(new(), new()).WithHomes(Homes.Values);
		KnowledgeValidator.Report Check(Dictionary<string, NpcState> w) =>
			KnowledgeValidator.Validate(w.Values.ToList(), tags, store);
		T.Run("matching family pairs pass", () =>
			T.True(!Check(World()).Errors.Any(e => e.Contains("matching")), string.Join(" | ", Check(World()).Errors)));
		T.Run("a mismatched family pair is an error", () =>
		{
			var w = World(); w["rulvra"].Relationships[0].Types = new() { "sister" };
			T.True(Check(w).Errors.Any(e => e.Contains("Rulvra") && e.Contains("wife")), "expected a mismatch error");
		});
		T.Run("an unknown relationship word is an error", () =>
		{
			var w = World(); w["keld"].Relationships[0].Types = new() { "missus" };
			T.True(Check(w).Errors.Any(e => e.Contains("missus")), "expected an unknown-type error");
		});
		T.Run("one-way links are counted as a warning", () =>
			T.True(Check(World()).Warnings.Any(w => w.Contains("one-way")), "expected a one-way warning (Keld → Raimon)"));
		T.Run("bad pronouns and an unknown home are errors", () =>
		{
			var w = World(); w["leni"].Pronouns = "her"; w["leni"].Home = "nowhere";
			var e = Check(w).Errors;
			T.True(e.Any(x => x.Contains("pronouns 'her'")) && e.Any(x => x.Contains("home 'nowhere'")), string.Join(" | ", e));
		});
		T.Run("a secret kept on one side but told on the other is a warning", () =>
		{
			var w = World(); w["maud"].Relationships[0].DisclosureValue = Disclosure.Public;
			T.True(Check(w).Warnings.Any(x => x.Contains("Keld keeps Maud secret")), string.Join(" | ", Check(w).Warnings));
		});
		T.Run("patron and protégé are a checked pair", () =>
		{
			var w = World();
			w["keld"].Relationships[2].Types = new() { "patron" };
			w["raimon"].Relationships.Add(new NpcRelationship { NpcId = "keld", Types = new() { "client" } });
			T.True(Check(w).Errors.Any(e => e.Contains("patron")), "expected a patron/protégé mismatch");
		});
	}
}
