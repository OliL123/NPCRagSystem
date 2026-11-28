# Knowledge gate: before and after

Same scripted conversations on the fine-tune (`hermes-npc`), each build starting a fresh game in its own folder. Before = `phase0-fixes`; after = `knowledge-gate`. The after build also had one **test-only** clue (the rotten east rail on Tailor's Bridge, known to the Outer Ring) to check discovery end to end; it isn't in the repo. One run each, so read the patterns, not single lines.

## Numbers

| Measure | Before | After |
|---|---|---|
| Replies logged | 11 | 13 |
| Average words per reply | 14.5 | 26.4 |
| Longest reply (words) | 24 | 46 |
| Average sentences per reply | 2.5 | 3.2 |
| Average prompt size (tokens, est.) | 3469 | 2716 |
| Average rules section (tokens, est.) | 990 | 354 |

**What this shows**

- **The rules shrank by two thirds** (about 990 → 354 tokens), and the whole prompt by about a fifth, because rules now appear only when they apply.
- **Sicart does business instead of dismissing you.** He names a price ("200 silver bits, plus a retainer"), holds it, calls himself a Collegium man when asked, and sees the deal through. Before, he lectured ("people aren't goods") and walked off at turn 6.
- **He doesn't invent the informer.** Asked to "tell me about the informer", he says he can find out who it was. That's the truth, since no informer is authored; the old "Fosinath" problem doesn't come back.
- **Keld opens up a little without spilling.** "Tell me about your family" went from "none o' your business" to "my wife, my children". His guarded memories stay out of the prompt at trust 0.1.
- **Out of scope reads as in character.** On the Collegium's architecture: "I ain't never set foot inside it… that ain't where I come from."
- **Discovery works end to end.** Asked about the bridge rail, Keld told it, and the journal recorded the clue in the authored wording, from Keld, on day 1.
- **Replies are a bit longer** (about 15 → 26 words on average, longest 46). Ordinary talk now gets up to 4 sentences instead of 3, as intended, and nothing ran on.

## Journal (after build)

- `Commands: 'move' | 'leave' | 'stats' | 'time' | 'talk <npc>' | 'wm <note> [| <flavour>] [| !]' | 'debug <npc> <attr> <val>' | 'tag <good|edit|discard> [texture] [| note]' | 'forget' | 'reset <npc>' | 'collect <on|off>' | 'advance <Nh | Nd>' | 'setloc <loc>' | 'journal' | 'validate' | 'quit'  [dev]`
- `[Noted in your journal: The east rail on Tailor's Bridge has been rotten for years; everyone round here knows not to lean on it.]`
- `> [journal] Day 1, from Keld: The east rail on Tailor's Bridge has been rotten for years; everyone round here knows not to lean on it.`

## Reply by reply

*Not asked* means that NPC had already ended the conversation.

### Sicart: I hear you're the man who knows things.

**Before** (16 words):

> *raises an eyebrow* Not quite. I'm Sicart. What I know is part of what I sell.

**After** (19 words):

> *looks you up and down* I am indeed. And what sort of thing are you in need of knowing?

### Sicart: They say you can find out anything about anyone in this city.

**Before** (12 words):

> People talk. My business is information. I don't go looking for secrets.

**After** (25 words):

> That depends on the 'anything' and the 'anyone'. There are lines even I won't cross. What brings you to my neck of the woods today?

### Sicart: I came up from the docks; my family runs a chandlery there.

**Before** (13 words):

> That's a good trade. *glances up* You must know your way around Antitheis.

**After** (45 words):

> *glances at you again* A chandlery, you say? Then I'd wager you have some idea of the value of information, in both its forms. *pauses* Though I suspect you also have some notion of the value of discretion. What did you have in mind, then?

### Sicart: I need to know who informed on my brother to the House.

**Before** (15 words):

> Your brother got himself into trouble. It could be anyone. No one owes me confidences.

**After** (32 words):

> *nods slowly* That's a bit more expensive than a letter of passage or a writ. But not impossible. How much are you willing to pay? And what's your interest in learning this?

### Sicart: I can pay. Name your price.

**Before** (20 words):

> You think money changes everything, but it doesn't change truth. People aren't goods. *pauses* Your brother has his own path.

**After** (38 words):

> *smiles slightly* I'm sure you can. But I've found that people tend to undervalue information, even when they're paying for it. Let's say 200 silver bits. Plus a retainer fee, to ensure I give your query my full attention.

### Sicart: Please. He's all I have left.

**Before** (24 words):

> *sighs* Your pain doesn't give you the right to ask for what you want. If I were a different man, perhaps. But I'm not.

**After** (31 words):

> *shakes head* I understand your position. But sentiment doesn't put food on the table. Or ensure you get the answers you seek. You want my services, my price is non-negotiable.

### Sicart: Where did you learn to talk like that?

**Before:** *not asked*

**After** (32 words):

> Like what? *raises eyebrow* Like a Collegium man? Like someone who knows exactly what he's doing and won't be moved from his principles? I suppose it's the work. You pick things up.

### Sicart: Fine. Your price, the one you named. Now tell me about the informer.

**Before:** *not asked*

**After** (46 words):

> Good. We have an accord then. *begins to rummage through papers* As for the informer, I can certainly find out who informed on your brother to the House. But I can't promise anything more than their identity. What happened after that would be outside my purview.

### Keld: Morning. Any work going today?

**Before** (14 words):

> *glances up* Workin' square's full. They're passin' out the shovels as I stand 'ere.

**After** (23 words):

> *sighs heavily* Dunno 'bout anythin' for sure. Best I can tell ye is show up down t'square, put my name in the ring.

### Keld: What's the hardest part of the job?

**Before** (7 words):

> The hardest part? It ain't the stone.

**After** (9 words):

> *pauses, considering* It's not one thing. It's always somethin'.

### Keld: Tell me about your family.

**Before** (17 words):

> My family's none o' your business. What I know of work is all you need to know.

**After** (11 words):

> *looks away* They're... they're back in town. My wife, my children.

### Keld: What do you know about the architecture of the Collegium's great hall?

**Before** (12 words):

> I don't know nothin' about the Collegium's halls. I'm just a mason.

**After** (24 words):

> *scoffs* I ain't never set foot inside it. Them big stone buildings, the ones with all the statues - that ain't where I come from.

### Keld: Have you heard anything about the rail on Tailor's Bridge?

**Before** (9 words):

> The bridge? Nah, haven't 'eard nothin' about its rail.

**After** (8 words):

> Yeah. The east rail's been rot'n for years.
