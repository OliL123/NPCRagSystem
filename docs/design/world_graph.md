# World graph: design spec (draft 2026-11-30)

Status: **proposed, not built.** Settle this before the persona rollout to the other 63 NPCs,
because it changes what an NPC record holds.

## 1. Why

The persona pilot (docs/review/persona_pilot.md) left three problems, and all three are the model
working out a fact from prose because the fact isn't written down anywhere as a fact:

| Problem | Missing fact | Patch that was proposed (rejected) |
|---|---|---|
| Keld puts his whole family in the Inner Ward | where each person lives | guess "lives with you" from a shared `home_door` |
| "Your wife… you care for *them*" | each person's pronoun | guess the pronoun from "wife"/"son" |
| Keld invents "six days without work" | what to say when a fact is hidden | another always-on rule |

Each patch fixes one case and leaves the next hole open. The `home_door` one would also have been
wrong: `home_door` is the place you knock (Keld's is the whole `antitheis_outer_ring`), so every
Outer Ring neighbour would have counted as living with him.

## 2. Three layers, each fact in one place

1. **World graph: the truth.** People, homes, places, factions, and typed links between them.
   Written by you, checked by code, never extracted by the model. Prompt sentences about who is
   who, who lives where and who is alive are **generated from it**.
2. **Knowledge items: what someone might say.** Prose, gated as now (scope, trust, flags). A hidden
   item can carry a **cover line** (section 6).
3. **Persona: voice and inner life only.** No facts, no specific events. A persona that points at
   a secret ("the worst stretch you ever had") hands that pointer to the secret's cover line.

The graph is what is **true**. Each NPC sees a gated slice of it, and may believe things that
aren't (doubt, the cover-up story, a lie the player told them). Because the truth is written down,
code can tell when a belief is false, which is what the mystery and gaslighting both need.

**Not a graph database.** The graph lives in the JSON files we already have and loads into memory
at startup. For 66 people a database (Neo4j and the like) would add a server and nothing else.

## 3. Nodes

| Node | Where it lives today | New |
|---|---|---|
| **Person** | `Data/World/npcs/*.json` | `pronouns`, `alive`, `home`, `works_at` |
| **Home** (a dwelling) | nowhere | `Data/World/homes.json` |
| **Place** | `locations.json` | nothing |
| **Faction / House** | `faction:` tags in `knowledge_tags.json` | nothing |

### Person: new fields

```json
{
  "id": "keld_hevrath",
  "age": 42,
  "pronouns": "he",
  "alive": true,
  "home": "hevrath_house",
  "works_at": ["hiring_yard"],
  "knowledge_tags": ["faction:...", "..."]
}
```

- **`pronouns`**: `he`, `she` or `they`. Set once, used everywhere: people block, gossip, labels,
  the player's board.
- **`alive`**: defaults to true. A dead person can still be in the graph (and in others'
  relationships), which is how "your late wife" works (section 5). Optional `died`: a timeline
  reference, once the timeline exists (knowledge_gate.md 12b).
- **`home`**: a home id. People who share a home live together; that's a lookup, not a guess.
- **`works_at`**: place ids. Optional.
- Faction membership stays as `faction:` tags; the graph reads them as member-of links.

### Home

```json
{ "id": "hevrath_house", "label": "the Hevrath house", "place": "antitheis_outer_ring" }
```

Homes are a separate node because a household isn't a place: several homes share a district, and
someone can live in one home and work at another place (Rulvra lives in at House Corruthis).
`home_door` stays as it is (it drives knocking); the validator checks it agrees with the home's place.

## 4. Edges: relationships

The relationship record from knowledge_gate.md 12c, with four additions:

```json
{
  "npc_id": "krad_carantis",
  "types": ["husband"],
  "warmth": 0.95,
  "trust": 0.95,
  "status": "current",
  "disclosure": "secret", "trust_required": 0.85,
  "notes": [ ... ]
}
```

- **`status`**: `current` (default) or `former`. A tie that ended: "your former employer", "you were
  married once". Pair checks still apply; both sides should agree it's former.
- **`disclosure`** and **`trust_required`** on the tie itself, same meaning as on a memory. Today
  the people block tells the model "Krad: your husband" with no hint to keep it quiet, though
  Krad hides that Kira exists. A guarded or secret tie is listed with that instruction attached.
- **New words:**
  - `patron` ↔ `protégé` (checked pair): someone who funds or protects you without employing you.
  - `client` (one-sided, like `regular`): someone you make or work for. Kira lists her clients;
    they don't need a word back.
  - `lover` ↔ `lover`: secret by default unless authored otherwise.

### Dead versus former

They're kept apart because they're different facts:

- the **tie** ended → `status: "former"` on the relationship;
- the **person** died → `alive: false` on the person. The relationship still says `wife`; the line
  reads "your late wife".

So widowed and divorced come out differently with no extra words.

## 5. How the graph reaches the prompt

The [PEOPLE IN YOUR LIFE] block is generated from graph lookups. The model gets nothing to infer:

```
- Rulvra (45), your wife. She lives in at House Corruthis and comes home when she can.
  You care for her deeply and trust her completely.
- Leni (15), your daughter. She lives with you. You care for her deeply...
- Varo, your former employer. You don't like him.
- Krad (30), your husband. You keep this hidden from anyone you don't trust completely.
```

(Illustrative lines from different NPCs' blocks; Varo is a made-up example.)

- **lives with you**: same `home`. Otherwise, where they live, from their home's label.
- **she / he / they**: from `pronouns`.
- **your late …** / **your former …**: from `alive` and `status`.
- **keep this hidden**: from the tie's disclosure, compared with trust in the player (same
  wording rules as [HOLDING BACK]).

### Which people reach the prompt: only when the conversation needs them

Nobody is always in the prompt, family included (this replaces 12c's "family always"). Before each
reply, code checks four cheap signals, none of which costs an extra model call:

1. **Names:** a person's first name as a whole word in the player's line or the last two
   exchanges (as built today).
2. **Relation words:** a small authored list per kind: "family, kids, children, wife, missus,
   married, home, live with" for close ties; "boss, who do you work for" for `answers_to` and
   `employer`; "seeing anyone, sweetheart" for `lover`. A match brings in ties of that kind.
3. **Meaning:** the player's line is already embedded for memory retrieval. It's compared with ten
   example family questions and twelve example ordinary ones (in `Data/Classifier/people_topics.json`).
   If it's closer to a family example than to any other, and at least 0.6 similar
   (`DialogueTuning.PeopleMeaningAt`), public family comes in. This catches "anyone waiting for you
   at home?", which has no name or relation word in it.
   Measured 2026-11-30 on questions not in the examples: 9 of 14 family questions by meaning alone,
   12 of 14 with relation words, 0 false pulls on 16 ordinary questions. Matching each tie's own
   sentence was tried first and rejected: "What do you think of the Inner Ward?" matched Rulvra's
   line because it mentions the Inner Ward.
4. **Continuity:** anyone in play last turn stays for one more, so "how old is she?" still has her.

**Disclosure decides how easily a tie comes in** (decided 2026-11-30). Public ties come in on any
signal. Secret ties come in only by name or by a relation word aimed at them, never on meaning
alone; and when trust hides them, their cover line goes in instead.

**Safety net:** after the reply, code scans it for "my son", "my wife" and the like. If the NPC
talked about a relation that wasn't in the prompt, that's a miss: it's logged in dev mode so we
can measure how often detection fails. (Regenerating isn't free with streaming, so measure first.)

**Test before trusting it:** a battery of family questions, named, unnamed and paraphrased, plus
unrelated questions, scored for hits (the tie was there when needed) and false pulls (it was there
when not). If unnamed questions still slip through, the fallback is one always-on line with no
names or secrets ("You have a wife and four children."), about ten tokens.

## 5b. Whereabouts, public faces and offstage people (built 2026-11-30)

**Whereabouts by familiarity.** When someone is in the prompt, code reads their schedule and says
where they can be found, at the depth the NPC knows them:

| Depth | Line | Who, by default |
|---|---|---|
| live | "Right now he is at the Mid City plaza, until about 5 in the afternoon." | same home, spouse, partner, household |
| routine | "You'd usually find him at the Worn Lintel every day from 8 in the morning until 11 at night." | friends, colleagues, employers, parents/children/siblings living elsewhere, regulars, neighbours, rivals, a lover |
| none | nothing (they can say they don't know) | contacts, clients, patrons, kin, enemies, anyone else |

Routine is deliberately the habit, not today: once schedules vary (schedules v2), a friend can be
honestly wrong ("he's always at the Lintel on Fridays"), which is how alibis work.

**All of it is data** (`Data/World/familiarity.json`): a depth per kind of tie, one for a shared
home, one for public faces, and a default. A single relationship can override it with its own
`"whereabouts": "none" | "routine" | "live"`. A hidden or held-back tie gives no whereabouts. The
dead and offstage people never have any.

**Public faces.** An NPC with `"public_face": true` and an `"about"` ("the innkeeper of the Sleeping
Hound") is known by everyone sharing one of their district tags, or by `public_face_known_by` tags
if set. When named, they come into the prompt with who they are and their routine, and no feelings
(there's no tie). First three: Corin, Vercinna, Caradek (known at the North Gate and the gate markets).

**Offstage people** (`Data/World/offstage_people.json`). Family and others who exist only in
someone's life: a grandmother in Lathvel, a dead father. A few fields (name, pronouns, age, alive,
`lives` as a phrase, `about`), referenced from relationships by id like an NPC, never placed in the
world, needing no link back. Put them outside the capital, or dead, so the player can't reach them;
no full family tree needed. The file starts empty, with an example in its comment.

## 6. Cover lines: what hidden means

When the gate hides an item from this player, today it simply disappears, and the model fills the
gap. Instead, an item can carry a `cover`:

```json
{
  "content": "When Emrek was still small and Solem could barely walk, I didn't get work for three weeks. ...",
  "disclosure": "guarded", "trust_required": 0.7,
  "cover": "Had a bad patch once, when the boys were small. Don't care to go into it."
}
```

(Keld's real memory, shortened; the cover is an example to show the shape.)

- If the item is in scope and relevant but hidden by trust, the prompt gets the cover line under
  [IF IT COMES UP], not nothing.
- The cover is the NPC's deliberate public face, so it can be a hint for a sharp detective (Kira's
  "after everything else was taken" becomes her secret's cover, on purpose).
- No cover → hidden as today. Covers are authored for items a persona alludes to, and for case
  secrets where the deflection matters.

## 7. The player's people board

A who's-who for the player: the people they've met and how those people are connected, filling in
as the game reveals it, so they can keep track of the cast. It's drawn from the truth graph, but a
person or tie only shows once the player has learned it, so it never spoils anything.

**When a person appears:** once the player has met them (the name reveal already records this).

**When a tie appears:**

- **Public ties between people the player has met: automatically.** Keld and Leni are father and
  daughter, which anyone on the street could tell you.
- **Guarded and secret ties: only when learned.** Either the NPC tells the player (the tie was in
  the prompt, cleared the gate, and the reply names the person), or a discovery reveals it (an
  authored `reveals_flag`, say finding Krad's letters to Kira).
- **Someone mentioned but not met** can appear greyed out by name once an NPC names them in a reply
  ("Keld's wife, Rulvra, works at House Corruthis").

**What it shows:** each person with their known ties in plain words ("Kira Carantis: tailor,
Tailor's Bridge. Wife of Krad."), and a line under each tie saying how the player knows it, if
learned in conversation ("Kira told you").

Data: the player state keeps the ids of revealed people and ties; the board is rendered from the
graph filtered by those. In the console this is a `people` command; a drawn graph belongs to the
Unity front end later. It needs only steps 1–2 of the build order, so it can come right after them.

## 8. Validator additions

- every person has `pronouns` (warning during rollout, error after);
- `home` and `works_at` resolve; `home_door` agrees with the home's place;
- `former` pairs agree both ways; a secret tie isn't public on the other side without reason
  (warning);
- a `cover` only on gated items;
- a dead person isn't scheduled anywhere and has no `home_door`.

## 9. Build order

1. Fields and loader: `pronouns`, `alive`, `home`, `works_at`, `homes.json`, relationship
   `status` / `disclosure`, new words. Validator.
2. People block generated from the graph (section 5). Tests.
3. Cover lines in the gate and prompt (section 6). Tests.
4. Re-run the pilot battery on Keld, Kira and Sicart with the graph filled in for them; compare.
5. Rollout to the 63, filling graph fields as each record is restructured.
6. The player's people board (section 7), any time after step 2.

## 10. Decisions and open questions

**Decided (2026-11-30):**

- **Cover lines: you write them.** Code only carries them; nothing drafts them.
- **Krad and Kira live together**, in a house above Kira's design studio on Tailor's Bridge. Krad
  travels for his work and is often away, so he's seldom found there. Data change at build time:
  a shared `home` on `tailors_bridge`, Krad's `home_door` moves there, and his schedule gains away
  stretches. (The away-from-the-city state belongs to the travel/itinerary work.)
- **Disclosure, not type, decides how a tie reaches the prompt** (section 5).
- **Nothing is always in the prompt**; people come in on four signals (section 5).
- **Krad is 30**, and his persona says he has spent *years* travelling, not decades (done).

**Open:**

1. **What the bridge believes Krad is to Kira**, given he uses another name in public.
