# Knowledge gate: design spec

Status: **draft for review**, November 2026. Nothing here is built yet.

## 1. The idea in one paragraph

Everything an NPC can say about the world, the case, or the player is a **knowledge item**.
Before any item reaches an NPC's prompt it goes through **one gate**, in code, which decides
whether this person could know it, whether it's relevant now, whether they'll say it, and how
sure they are. The model never decides any of that. It only ever sees what survived the gate,
labelled with how to hold it, and its job is to voice it. That is what makes a mystery
possible on an 8B model: the case can't leak early and can't be invented, because the model is
never shown what it isn't allowed to say.

## 2. How this fits with RAG

RAG (retrieval-augmented generation) has two separate questions, and the current code only
answers the first:

| Question | Who answers it now | Who answers it after |
|---|---|---|
| **Relevance:** what's worth bringing up, given what the player just said? | Retrieval (vector + keyword search) | Retrieval, unchanged |
| **Permission:** is *this* speaker allowed to know and say it? | A polite request in the prompt | The gate, in code |

In production RAG systems this second question is called **access-controlled** or
**permission-aware retrieval**: a company search bot must not show an intern the payroll
document, however relevant it is. The standard technique is **metadata filtering**: every
document carries tags (owner, department, clearance), and the search filters on them. NPCs are
the same problem. The fishwife is the intern; the Collegium archive is the payroll file.

There are two places to filter, and the gate uses both:

- **Pre-filter (before searching):** only search items this NPC could know at all. Safe and
  cheap, because nothing outside their scope can be ranked, retrieved or leaked. Used for
  **scope** (`known_by`), which doesn't change from turn to turn.
- **Post-filter (after searching):** search the NPC's pool, then check each hit against
  conditions that change every turn: trust, clues the player holds, mood. Used for
  **disclosure**.

The code already pre-filters by *topic* (`InMemoryLoreData.Search`), but falls back to the whole
corpus when the filtered pool is small. That's fine for relevance and fatal for permission. **The
gate never falls back:** an NPC with nothing in scope gets nothing, and says so in character.

### Where knowledge comes from

Not all knowledge needs searching. An NPC's own identity should be in every prompt, while
the price of fish should only come up when someone asks. So each item has a delivery mode:

- **`always`:** core facts about themselves and their immediate world (their trade, their
  family, where they live). Always a candidate. Small: a handful per NPC.
- **`retrieved`:** everything else (district facts, lore, rumours, clues). A candidate only
  when retrieval ranks it relevant to the current line.

Both kinds go through the same gate. Retrieval only decides *which* retrieved items are
candidates this turn.

## 3. The knowledge item

One format for authored NPC memories, district card facts, lore manifest entries and clues.
It's the existing `world_memories` shape plus gate fields; existing fields keep their meaning.

```json
{
  "id": "outer_ring.tailors_bridge.east_rail",
  "content": "The east rail on Tailor's Bridge has been rotten for years. Locals know not to lean on it.",
  "nature": "fact",

  "known_by": ["district:outer_ring"],
  "delivery": "retrieved",
  "disclosure": "public",
  "trust_required": 0.0,
  "requires_flags": [],
  "certainty": 0.9,

  "reveals_flag": null,
  "decay_weight": 0
}
```

| Field | Meaning | Default |
|---|---|---|
| `id` | Stable, readable, unique. `area.subject.detail`. Clues and flags refer to items by id. | required |
| `content` | The fact, in plain words. First person for an NPC's own memories ("My wife is at House Corruthis"); neutral for shared facts. | required |
| `nature` | `fact`, `rumour`, `belief`, `claim`… (existing values). | `fact` |
| `known_by` | Who could know this: one or more tags (section 4). An NPC qualifies if they hold **any** of them. | the owning NPC |
| `delivery` | `always` or `retrieved` (section 2). | `retrieved` |
| `disclosure` | `public`, `guarded` or `secret` (section 5). | `public` |
| `trust_required` | Trust in the player needed for `guarded`/`secret` items. | 0.0 |
| `requires_flags` | Player flags (clues, story beats) that must all be set first. | none |
| `certainty` | How firmly the NPC holds it, 0–1. 1.0 = immune to gaslighting. A rumour may be 0.4. | 1.0 |
| `truth` | For rumours: is it actually true? `true`, `false` or `partial`. **Never shown to the model.** Lets the world stay consistent about its own lies. | — |
| `reveals_flag` | If set, the player gains this flag when the NPC discloses the item (section 6). This is how clues are discovered. | none |

## 4. Tags: who could know what

A tag is `kind:value`. One registry file, `Data/World/knowledge_tags.json`, lists every allowed
tag with a one-line description. The validator rejects any tag not in it, so a typo fails at
load time instead of quietly making a witness know nothing.

| Kind | Examples | Meaning |
|---|---|---|
| `npc:` | `npc:keld_hevrath` | exactly this person |
| `district:` | `district:outer_ring`, `district:inner_ward` | lives or works there |
| `trade:` | `trade:dyer`, `trade:mason`, `trade:watch` | does that work |
| `class:` | `class:working`, `class:noble`, `class:scholar` | social standing |
| `family:` | `family:hevrath` | belongs to that household |
| `faith:` | `faith:old_ways`, `faith:shrine_family` | holds that belief or practice |
| `group:` | `group:bridge_witnesses` | any authored circle that shares a secret |
| `everyone` | | common knowledge |

Each NPC record gets a `knowledge_tags` list (`npc:` and `everyone` are implicit):

```json
"knowledge_tags": ["district:outer_ring", "trade:mason", "class:working", "family:hevrath"]
```

`group:` tags are the cover-up tool. Everyone who knows what happened on the bridge is in
`group:bridge_witnesses`, so the truth is authored once and scoped to exactly them.

## 5. The gate

For every candidate item, every turn, in this order. The first failure decides the result.

```
1. SCOPE       NPC holds any known_by tag?                 no  -> not in prompt
2. RELEVANCE   delivery = always, or retrieval ranked it?  no  -> not in prompt
3. FLAGS       player holds every requires_flags?          no  -> not in prompt
4. DISCLOSURE  public                                      -> KNOWN
               guarded / secret, trust >= trust_required    -> KNOWN
               guarded, trust just short, OR loose lips     -> GUARDED
               secret, trust short                          -> not in prompt
5. DOUBT       a gaslight has lowered certainty below 0.5   -> DOUBTED (instead of KNOWN)
```

- **Not in prompt** means the model never sees it. It can't leak what it doesn't have.
- **"Just short"** means within 0.15 of `trust_required`. Close enough that the NPC is
  wrestling with it.
- **Loose lips** is the existing rule (anger, fear, grief, anxiety or drink ≥ 0.6) that already
  shows up in the mood block. A drunk NPC can let a `guarded` item slip, but never a `secret`
  one. Secrets need trust and clues.
- **Secrets never appear as GUARDED.** If a secret is shown as something the NPC is holding
  back, small models give it away ("I can't tell you that House Bituris paid me"). Below the
  threshold a secret simply isn't there.

### How each result reaches the prompt

```
[WHAT YOU KNOW]
- The east rail on Tailor's Bridge has been rotten for years.

[WHAT YOU'RE HOLDING BACK. You know this, but you don't want to say it to this person yet.
 Deflect, change the subject, or give a half-answer. Don't hint at the details.]
- My brother was on the bridge that night.

[WHAT YOU'RE NO LONGER SURE OF. You thought this, but the traveller has you second-guessing it.]
- I saw two figures on the bridge.
```

Plus one standing rule: *"If asked about something not listed here, you don't know it. Say so
in your own way. Never make up names, places or events."* This is the rule that stops the
"Fosinath" problem, because now there's a real boundary for "not listed" to refer to.

**Not knowing is in character.** "In your own way" matters: a dock worker asked about imperial
history should say something like "I'm not the scholarly type, I wouldn't know", and a noble asked
about dockside prices "I'd have no idea what fish costs". The NPC explains its ignorance by
*who it is*, which it knows, never by the gate, which it doesn't. So the prompt states the NPC's
own standing plainly ("You're a working mason; book learning and court business are beyond
you") to give that line something to stand on.

**NPCs never know why they won't say something.** Gate conditions (`requires_flags`, thresholds)
are never shown to the model. A guarded item only ever arrives as "you don't want to say this to
this person yet", so an NPC can't explain the gate ("I'll tell you once you've found the rail").

### The GUARDED wording matters

The aim is reluctance the player can feel and work on, without the detail leaking. If testing
shows the model leaks guarded content anyway, the fallback is to show only the *topic*
("something about your brother and the bridge") rather than the content. Build step 7
(section 11) tests exactly this.

## 6. Disclosure and discovery

For the mystery, "the NPC said it" has to be an **event the code knows about**, not something
inferred from the model's wording. So:

- When an item with a `reveals_flag` passes the gate as **KNOWN**, **and** the player's line is
  about it (retrieval ranked it among the top matches), it's injected with a stronger
  instruction ("They're asking about this, and you're willing: tell them") and the player gains
  the flag.
- The journal records the item's authored `content`, not the model's phrasing. So the clue is
  exactly what you wrote, even if the NPC said it clumsily.
- Gaining a flag can open `requires_flags` gates elsewhere. That's the clue graph: no separate
  system, just items whose flags unlock other items.

This means a clue can't be found by accident (the gate has to pass) and can't be missed by
accident (once it passes and the topic comes up, it's disclosed).

## 7. Worked example: the scandal

You want what the detective did to stay unknown until the very end. That's four layers of items
about one fact, each with a different gate:

```json
[
  {
    "id": "player.scandal.public",
    "content": "The detective was thrown off the force some years back. Something bad enough that nobody says it plainly.",
    "nature": "fact",
    "known_by": ["district:inner_ward", "trade:watch", "class:noble"],
    "disclosure": "public", "certainty": 1.0
  },
  {
    "id": "player.scandal.rumour_bribes",
    "content": "Word is he took money from a House to bury a case.",
    "nature": "rumour", "truth": "false",
    "known_by": ["district:inner_ward"],
    "disclosure": "public", "certainty": 0.5
  },
  {
    "id": "player.scandal.rumour_killing",
    "content": "Some say a man died in his custody and it was covered up.",
    "nature": "rumour", "truth": "partial",
    "known_by": ["trade:watch"],
    "disclosure": "guarded", "trust_required": 0.4, "certainty": 0.6
  },
  {
    "id": "player.scandal.truth",
    "content": "(what actually happened: yours to write)",
    "nature": "fact",
    "known_by": ["group:scandal_insiders"],
    "disclosure": "secret", "trust_required": 0.9,
    "requires_flags": ["finale.confrontation"],
    "reveals_flag": "scandal.revealed"
  }
]
```

What the gate makes of that:

- **In Carvallen** nobody holds those tags, so the scandal is never mentioned. That's why he went
  there.
- **In the Inner Ward**, nobles all know *that* it happened and some repeat the bribery rumour.
  The rumour is false, and the data says so, so no NPC can ever "confirm" it into truth by
  accident.
- **Watchmen** know the darker, half-true version, but only tell you once they trust you
  somewhat.
- **The truth** is held by a select few (`group:scandal_insiders`) and needs both deep trust and
  the finale flag. Before the finale it isn't in anyone's prompt, so it can't leak, whatever the
  player tries. Each insider can also hold their own `guarded` item about *their part* in it, so
  they read as people with something to hide long before the truth opens.
- **Gaslighting** works on the rumours (certainty 0.5–0.6) and never on the truth (1.0).

## 8. Where items live

| Source | File | What it holds |
|---|---|---|
| NPC's own knowledge | `world_memories` in their NPC record, gaining the new fields | Their life, their family, what they saw. Default scope `npc:self`. |
| District cards | `Data/World/districts.json` (layout agreed earlier) | Everyday local knowledge, customs, rumours, tensions. Scope defaults to `district:<id>`. |
| The case | `Data/World/case/*.json` | Clues and the cover-up, mostly `group:` and `npc:` scoped, with flags. |
| Lore prose | `Data/Lore/*.txt` + `Data/Lore/lore_manifest.json` | Long-form text stays as prose. The manifest gives each file `known_by` and `disclosure`, and every chunk inherits them. The scholar's book becomes `class:scholar` instead of excluded. |

Player-derived memories (what NPCs learn about you while playing) keep working as now. They're
`npc:self` by definition, so they bypass scope and keep the existing fidelity and credibility
rules.

## 9. Validator

A `validate` dev command, also run at startup in dev mode. It fails loudly on:

- a tag not in `knowledge_tags.json`;
- an `id` used twice;
- a `requires_flags` entry that no item's `reveals_flag` (and no scripted event) can ever set,
  which would make a clue unreachable and the case unwinnable;
- an NPC with no `knowledge_tags`;
- a `known_by` that matches no NPC at all (knowledge nobody can ever say);
- a district card `location_ids` / `speech` that doesn't resolve.

It warns, without failing, on a `world_memories` entry that restates the persona (the
duplication check from the review).

## 10. Voice and length: what the gate lets us remove

Your verdict on phase 0 was much better, but disjointed and dismissive: Sicart, the head of the
house, sending a paying customer to "my people"; "Name your price" answered with a non-sequitur;
a stage beat on nearly every line; nobody ever offering anything.

The cause is mostly the prompt, not the model. Because the prompt can't hide secrets today, it
tells *every* NPC to be wary of *everything*:

- "You are NOT a helpful assistant… Be curt, bored, wary, or unwilling" ([VOICE])
- "To someone you do not trust, you give the SURFACE… a deflection, a shrug, or the question
  turned back on them" ([WHAT YOU GUARD])
- for trust below 0.2, "keep your guard up and give nothing of yourself away" (mood block)
- "Get to the point. No monologues", plus a 3-sentence cap for strangers

Stacked together, that turns every character into the same evasive person speaking in fragments.
Those rules were written to fight the base model's eager-assistant voice, and they overshot.

Once the gate exists they're no longer needed, because secrets aren't in the prompt for the
NPC to protect. So, as part of build step 3:

**Replace the generic guard rules with positive ones:**
- Answer what was actually said. Pick up the thread of the last few lines.
- Talk the way *this* person talks to *this* person *here*. A trader with a customer does
  business: names a price, sizes them up, haggles. A worn-out labourer is short because he's
  worn out, not because every stranger is a threat.
- Be open about anything in [WHAT YOU KNOW]; reluctant only about [WHAT YOU'RE HOLDING BACK].
- Stage beats only when they add something, and never one on every line.

**Let replies be long when the moment calls for it.** Good screen dialogue is mostly short lines
and the occasional speech. Phase 0's job was to stop replies *snowballing*, and the history
trimming does that. The caps can loosen without bringing it back:

| Situation | Most sentences |
|---|---|
| Exhausted, furious, terrified, in pain | 1 |
| Busy mid-task, or wary of this person | 2 |
| Ordinary exchange | 4 |
| Invited to tell something (a "tell me about…", "what happened…", "why…" question), or talking about one of their passions, and not wary | up to 8 |

The prompt also says *"Most replies are short. Go longer only when you're telling something that
needs it."*, so the high ceiling stays the exception it should be.

**Rules chosen by the situation, not one block for everyone.** (Your point, 2026-11-27.) Today
every NPC gets about 750 tokens of generic rules on every turn, most of which don't apply to
them right now. Instead:

- **Core rules, always (short):** first person; only your own reply; answer what was said; don't
  invent; the length line.
- **Modules, only when they apply:**

| Module | Included when |
|---|---|
| Holding back | the gate produced GUARDED items |
| Doubt | the gate produced DOUBTED items |
| Busy | the schedule says they're mid-task |
| Stranger etiquette | trust is low *and* they've never met |
| Stage directions | `UseStageDirections` is on |
| Ending the conversation | always, but one line instead of three |
| Non-sequiturs, being called an AI | after the player says something odd (the erratic-behaviour score is up) |

Every module that's left out is a rule the small model can't misapply, as well as tokens saved.

**Respect each NPC's role in their persona text.** Sicart's "my people" came from his persona line
"the cutting and lettering you leave to your people now". The model read that as "he delegates
everything". The NPC-record restructure (one fact, said once) is the place to make roles
unambiguous: *"You run the house. Customers deal with you."*

## 11. Build plan

Each step is its own commit you can review.

1. **Data model and tags.** `KnowledgeItem` (extends `NpcMemory`), `knowledge_tags.json`, NPC
   `knowledge_tags`, and the validator. Existing data still loads unchanged: missing fields take
   the defaults above.
2. **The gate.** `KnowledgeGate.Evaluate(npc, items, playerFlags, trust, state) → Known / Guarded /
   Doubted lists`, a pure function, so it's the first code to get real unit tests.
3. **Prompt rendering and voice rules.** PersonaBuilder renders the three blocks plus the "not
   listed" rule, and stops dumping raw `world_memories`. The generic guard/curt rules are replaced
   and the length table above goes in (section 10).
4. **Retrieval scoping.** Retrieval searches only the NPC's in-scope pool (pre-filter), with no
   fallback to the whole corpus. Lore manifest support.
5. **Disclosure events.** `reveals_flag` sets player flags, plus a minimal journal (`journal`
   command).
6. **Migrate one district.** Convert the outer ring's NPCs and write its district card. You review
   every converted NPC, since the defaults are a starting point, not your intent.
7. **Test on the model.** A blind replay like the Sicart one: does GUARDED read as reluctance
   without leaking? Does an out-of-scope question get "I wouldn't know" instead of an invention?

Trust that can actually rise (the next phase 1 item) plugs straight into `trust_required`. The
gate works without it, but until trust moves, `guarded` items stay guarded.

## 12b. Depth, age and time (added 2026-11-30)

Tags were yes-or-no: you know about medicine or you don't. Real knowledge has depth, fades, and
depends on when you were born. Agreed: subject levels and hazy knowledge. Proposed: age and a
timeline.

### Subject levels (agreed)

A new tag kind, `field:<subject>:<level>`, with three levels:

| Level | Meaning | Example |
|---|---|---|
| 1 | everyday: what anyone who's around it picks up | Wynn on medicine |
| 2 | trained or schooled | Leni studying for her exams; Eluned the folk healer |
| 3 | expert, or Collegium-level | Father Sagart, a former physician; Mira on biology |

Items ask for a minimum: `"known_by": ["field:medicine>=2"]`. Only fields that matter to the game
get levels (medicine, faith, law and the Excision, a few trades). Levels are yours to set; I'd only
propose starting values.

### Hazy knowledge (agreed)

One level short means half-knowing, not knowing nothing:

- **At or above the level:** the item is known, as written.
- **One level short:** the item arrives as *hazy*, under "you only half-know these". If the item
  has a `gist`, that's what they get instead: the version a half-informed person would actually
  say ("Father Sagart says a fever's the body fighting something off"). Without a gist, the full
  text with the hazy framing.
- **Two or more short:** not known at all.

The same hazy treatment already exists for faded memories of the player, so "slight memory" and
"loosely knows" end up as one mechanism.

### Age (proposed)

65 of the 66 NPCs already have an `age`. Two uses, neither needing hand-tagging:

- **Age bands, computed:** `age:child` (under 13), `age:youth` (13–19), `age:adult`, `age:elder`
  (60+). Items can target a generation ("the old names said at year-turn").
- **Lived through it or not:** an item about the past carries `years_ago`. Someone at least ten
  years older than that remembers it first-hand; anyone younger knows it only as something they
  were told (shown as hearsay), and only if they're in its `known_by` at all.

### Timeline (proposed)

A timeline is a list of events, each one a knowledge item with time and place attached:

```json
{
  "id": "case.chase_on_the_bridge",
  "content": "Two young men from the Inner Ward came running onto Tailor's Bridge, a woman after them.",
  "when": { "day": 0, "hour": 23 },
  "where": "tailors_bridge",
  "present": ["kira_carantis"],
  "known_by": ["group:bridge_witnesses"],
  "known_from_day": 1,
  "disclosure": "secret", "trust_required": 0.7
}
```

- **`when`**: a game day and hour for recent events (day 0 is the night before the game starts),
  or `years_ago` for history.
- **`present`**: who was there. They know it first-hand, automatically.
- **`known_from_day`**: when word reached everyone else in `known_by`. That's how news spreads:
  the Outer Ring on day 1, the Inner Ward on day 2, Carvallen days later.

**Who works out the relationships between times: code, not the model.** 8B models are poor at
temporal reasoning ("was the rail broken before or after?", "how long ago was that?"), so they
aren't asked to do it. Code does the arithmetic and hands the model the answer:

- every event an NPC knows is rendered **in order**, each with a phrase relative to *now* and to
  the NPC's own life: "last night", "three nights ago", "about twenty years back, when you were
  young", "before you were born". This extends the `{when}` mechanism already in the code.
- when events are related, the order is **explicit in the prompt**, so the model reads the
  sequence instead of inferring it.
- for the hard questions in a mystery (where was someone at eleven, does an alibi hold?), the
  timeline is data code can query directly. Later, the claim detector can check what the player or
  an NPC says against it, which is the kind of contradiction-catching a detective game needs.

## 12c. Relationships and factions (added 2026-11-30)

**Why:** Keld's record already lists Rulvra and all four children, but relationship records never
reached the prompt (only gossip used them), so asked about his family he invented a son. 53 of 66
NPCs have relationship records (139 links), each with only a 0–1 trust and gossip settings; 21
links are one-way.

### What a relationship holds

```json
{
  "npc_id": "rulvra_hevrath",
  "types": ["wife"],
  "warmth": 0.9,
  "trust": 0.95,
  "notes": [
    { "content": "My wife Rulvra is a nanny at House Corruthis in the Inner Ward. She lives there and gets home when she can. I understand why. I do not have to like it.",
      "disclosure": "guarded", "trust_required": 0.4 }
  ]
}
```

- **`types`**: one or more, in plain words: wife, husband, spouse, partner, mother, father, parent,
  son, daughter, child, brother, sister, sibling, kin, household, friend, colleague, employer,
  employee, answers_to, rival, enemy, neighbour, regular, contact, mentor, student. Plain words
  because the data has no gender field; code maps them to pairs it can check (wife/husband/spouse ↔
  spouse, son/daughter/child ↔ mother/father/parent, brother/sister/sibling ↔ sibling).
- **`warmth`**, -1 to 1: how they feel about the person. Kept separate from **`trust`** (0 to 1,
  already there), because one number can't hold "I love my son and don't trust what he's up to".
- **`notes`**: your writing for anything with real depth. Each note is a knowledge item (it can
  be guarded or secret), and notes only enter the gate when that person is in play (below), so
  they don't swell every prompt.
- Existing `confide`, `last_contact` and `shared_secrets` (gossip) are unchanged.

### How it reaches the prompt

A **[PEOPLE IN YOUR LIFE]** block, built in code:

- **Always:** family and household (wife, son, daughter, sibling, kin, household…), with ages taken
  from the other person's own record: "Leni (15): your daughter. You care for her deeply and trust
  her completely."
- **Only when they come up:** everyone else, when the player's line or the last couple of turns
  mention them by name.
- **Notes** of the people included go through the gate like any memory, so a guarded note shows as
  something they're holding back, or not at all, by trust.

### Factions

A new tag kind for allegiance, which neither `family:` (blood) nor `trade:` (work) covers: who someone
serves or belongs to. `faction:house_corruthis` (Halden, Corvane), `faction:excision` (Veldael),
`faction:city_watch` (Caradek), `faction:collegium`, `faction:undermarket` (Loba's people),
`faction:dreamers` (the group meeting at the Worn Lintel). Same rules as any tag: listed in
`knowledge_tags.json`, used in `known_by`.

### Validator

- relationship types must be from the list;
- family pairs must match both ways (Keld lists Rulvra as wife → Rulvra must list Keld as husband or spouse);
- warn on one-way links (21 today).

### Pilot

Keld, Kira and Sicart are restructured first, each fact said once:

- **persona_base:** inner life only (who they are, how they act, what drives them).
- **world_memories:** facts.
- **relationships:** people, with types, warmth and notes.
- **One home per fact:** where a fact was said twice, it keeps one home and the copy goes.

You review the before and after records side by side, plus a test run, before the other 63.

## 12. Decisions

**Settled (2026-11-27):**

- **NPCs never know why they won't say something.** Yes, with your caveat: they *can* say they
  don't know something because of who they are ("I'm not the scholarly type"). See section 5.
- **Tag kinds:** as listed in section 4.
- **The scandal truth:** a select group of people (`group:scandal_insiders`).

**Still open:**

1. **What happens to the memories you've already written.** Your 66 NPCs have about 285
   authored memories ("My wife is at House Corruthis", Keld's three weeks without work…). Under the
   gate, each one needs a setting: does this person say it to **anyone who asks**, or only to
   **someone they trust**? Rather than you setting all 285 by hand, I'd read through them and
   pre-sort them myself: their job, their street, the weather go to *anyone*; family trouble,
   money, fear, the past go to *trusted only*. You then skim my sorting per NPC and fix what I
   got wrong. Anything I can't call goes to *trusted only*, because getting that wrong only makes
   an NPC a bit reserved, while wrongly marking something *anyone* gives away a secret.
