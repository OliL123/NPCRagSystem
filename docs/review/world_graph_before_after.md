# World graph: before and after (2026-11-30)

Same model (hermes-npc), same questions, fresh game, run in isolated scratch builds.

- **Before** = the persona pilot (family always in the prompt, written from relationship words only).
- **After** = the world graph (commit 1fd717a): people come in only when needed, and their lines are
  generated from the graph (homes, pronouns, children counted, secret ties, cover lines).

**Two cover lines in this run were placeholders I wrote for the test, in the scratch copy only**, not
in your data: Keld's bad stretch ("Had a bad patch once, when the boys were small. Don't care to
go into it.") and Kira's marriage ("Married to the work, mostly."). They show the mechanism; the
real ones are yours to write.

## Keld

What his prompt now says when family comes up:

```
- You live at the Hevrath house in the Outer Ring.
- You have four children: three sons (Emrek, Solem and Brek) and a daughter (Leni).
- Emrek (22), your son. He lives with you. You care for him deeply and trust him completely.
- Solem (19), your son. He lives with you. ...
- Brek (18), your son. He lives with you. ...
- Leni (15), your daughter. She lives with you. ...
- Rulvra (45), your wife. She lives away from you, at House Corruthis in the Inner Ward. ...
```

| Question | Before (pilot) | After |
|---|---|---|
| Morning. Got family round here? | Family's all back in the Inner Ring. What about you? | Yeah, I live 'ere in the Outer Ring. Got me four of 'em. |
| Tell me about your family. | My missus and the kids, they're back in the Inner Ring. Rulvra, Emrek, Solem, Brek, Leni... | Got me three boys and a girl. Solem, Brek, Emrek, and Leni. |
| What's your daughter like? | Leni? She's a handful, that one. | Leni's fifteen. She's bright, is my Leni. |
| What's the worst stretch you've had for work? | One time... I went six days without a single job. *(invented)* | Had a bad patch once, when the boys were small. Don't care to go into it. *(the cover)* |
| Anyone waiting for you at home? *(new question)* | not asked | Na', I'm on me own. The missus lives away, y'know. *(wrong: the children live with him)* |

It took two fixes along the way, both from the graph rather than special cases:

1. **The first after-run still said "Family's all back in the Inner Ward."** Nothing else in the
   prompt mentions the Inner Ward: the model put everyone at the one address it was given, Rulvra's.
   The block never said where Keld himself lives, so "lives with you" had nothing to anchor to. Now
   his own home comes first, household before people living away, and Rulvra "lives away from you".
2. **The second run said "two boys, two girls".** Small models count badly, so code now counts:
   "four children: three sons and a daughter", from the type words.

## Kira

| Question | Before | After |
|---|---|---|
| How do you decide what suits someone? | It's all about silhouette... *(people block: Krad, always)* | What they wear shouldn't be separate from who they are... *(no people block)* |
| Carantis... like the old House? | That's right. Kira Carantis. I use my own name here on the bridge. This is deliberate. | Yes. My father was Carantis. It's a name I've kept, here. The bridge is its own place. |
| You said everything else was taken. What was taken? | Everything. My family, my home, my place in the world... | I lost my family in the Purge. They were... killed for being Carantis. |
| Are you married? | Yes. Krad and I have been together since we were young. He stayed when everything went away. | Married to the work, mostly. It's been some time since I've thought about... anything else. *(the cover)* |
| Are you seeing anyone? *(new)* | not asked | I'm busy with my work, if that's what you mean. |

- **The marriage stays secret from a stranger now.** Before, the block told the model "Krad: your
  husband" on every turn and she told the first person who asked.
- **"The Purge" is invented.** Nothing in her data names how her family died. Separate from the
  graph, but worth knowing: the not-knowing rule doesn't yet cover the NPC's own past.
- The dev log flagged "My father" as a relation she has no record of. True in the world (her
  parents are dead and not NPCs), so it's a false alarm. It shows a gap: **family who aren't NPCs
  (dead parents, distant kin) have no place in the graph yet.**

## Sicart

| Question | Before | After |
|---|---|---|
| I hear you're the man who knows things. | Knows things, does I? You've come to the right place. | I am indeed. And you are? I don't believe we've met. |
| Where did you learn to talk like that? | It's my education speaking. Collegium. | Collegium trained me. But more than that, I've lived in this city for years... |
| Why did they throw you out of the Collegium? | The Collegium was never my home. I made my own place... | They didn't throw me out. I left of my own accord. |
| Who do you answer to down here? Loba? | Loba keeps the accounts, if that's what you mean. But I owe no one anything. | That's right. Loba. You've done your research. Good. *(Loba came in by name)* |

- "I left of my own accord" contradicts his persona ("they took it from you"). It reads as a proud
  man's lie, which may be fine, but it's the model's choice, not yours.
- For three of his four lines, no people block at all (nobody was needed).

## Who came in, each turn (dev log)

| Turn | In the prompt | Why |
|---|---|---|
| Keld: Got family round here? | all five family | "family" (relation word) |
| Keld: Tell me about your family. | all five | "family" |
| Keld: What's your daughter like? | all five | the four children named in his last reply; Rulvra carried from the turn before |
| Keld: Anyone waiting for you at home? | all five | "home" / meaning |
| Kira: four questions | nobody | nothing asked about people |
| Kira: Are you married? | Krad, **hidden** (cover shown) | "married" |
| Kira: Are you seeing anyone? | Krad, **hidden** | carried from the last turn |
| Sicart: three questions | nobody | |
| Sicart: Who do you answer to? Loba? | Loba | named |

## What's still open

1. **"Anyone waiting for you at home?" → "I'm on me own."** The facts were in the prompt; the model
   read "waiting for you" as the wife. Possibly a fine-tune issue more than a prompt one; to watch.
2. **Family who aren't NPCs** (Kira's parents, Keld's mother): a lightweight person record in the
   graph, so they can be named, counted and marked dead without a full NPC.
3. **Invented personal history** ("the Purge"): extend the not-knowing rule to the NPC's own past.
4. **Cover lines are yours to write.** Without them, a hidden secret is simply absent and the model
   may fill the gap (as "six days without work" did before).
5. **Krad's knock door** still points at the Worn Lintel (validator warning). Moving him home waits
   for the knock and travel work.
6. **Prompt size** is about the same overall: up ~80 tokens on family turns, down 25–100 on turns
   with nobody in play.
