# NPC RAG System

A research project: a C# dialogue engine for text-RPG NPCs that behave like people (they remember you,
react to how you're treated, keep schedules and gossip) inside a hand-authored story.

Updated: 2026-10-07 at 060c5b7

## Goals
★ = core, scored strictly · ~ = just needs to work

- **G1 ★** An NPC's answer draws on the right world lore through hybrid retrieval and doesn't contradict the authored setting.
- **G2 ★** NPCs remember the player across conversations and saves, and old memories fade and blur instead of vanishing.
- **G3 ★** An NPC's mood, physical state and relationship with the player change its tone and what it will reveal.
- **G4 ~** NPCs keep daily schedules, move between locations, and gossip about the player with nearby NPCs.
- **G5 ~** NPCs catch lies according to how gullible they are, and treat erratic players as unstable.
- **G6 ~** The game runs fully on a stock 8B model through Ollama, without the fine-tune.
- **G7 ~** Playtesters can run a prebuilt build with only Ollama installed.
- **G8 ★** The fine-tuned hermes-npc model voices characters better than the stock model, especially showing mood in tone.

## Planned
- World events that change the world between sessions.
- A reflection layer, so NPCs form lasting opinions instead of only recalling events.
- A generator for new NPCs in the house voice from a seed and trait dials.

## Out of scope
- Cloud AI services: everything runs on local models.
- Generating the larger story: big story beats are hand-authored, so they stay authentic.

## Constraints
- C# / .NET 8, with local inference through Ollama only.
- World data stays swappable, so others can author their own setting.

Retired: none
