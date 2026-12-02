# NPC RAG System

A mystery game you solve by talking to people, and the C# dialogue engine behind it: NPCs who stay
themselves, remember you, react to how you're treated, and tell you only what they'd know and trust you with.

Updated: 2026-12-02 at f3567bf

## Goals
★ = core, scored strictly · ~ = just needs to work

- **G1 ★** An NPC answers from what that person would plausibly know, and never contradicts the authored setting.
- **G2 ★** NPCs remember the player across conversations and saves, and old memories fade and blur instead of vanishing.
- **G3 ★** An NPC's mood, physical state and trust in the player change their tone and what they'll reveal.
- **G4 ~** NPCs keep daily schedules, and gossip travels between people who know each other, taking time to spread.
- **G5 ~** NPCs catch lies according to how gullible they are, and repeated lies can make them doubt what they know.
- **G6 ~** The game runs fully on a stock 8B model through Ollama, without the fine-tune.
- **G7 ~** Playtesters can run a prebuilt build with Ollama on their own PC, or pointed at a host's.
- **G8 ★** The fine-tuned hermes-npc model voices characters better than the stock model, especially showing mood in tone.
- **G9 ★** An NPC stays the same person every time: their own history, family and voice, with nothing invented.
- **G10 ★** The player can solve a mystery by talking to people, guided by clues, earned trust and a journal.

## Planned
- First playable version: a tutorial mystery set only in Carvallen, where the player solves a small local problem.
- The main case in Antitheis, which the tutorial leads into.
- A Unity front end on the engine's serve mode, with speaking as an alternative to typing.
- Optional: players use their own AI key instead of a local model.
- World events that change the world between sessions.
- A reflection layer, so NPCs form lasting opinions instead of only recalling events.
- A generator for new NPCs in the house voice from a seed and trait dials.

## Out of scope
- Needing a cloud service or paid key to play: local is the default, a key is only ever optional.
- Generating the larger story: big story beats are hand-authored, so they stay authentic.
- Anywhere outside Carvallen in the first version. The rest of the map stays in the data, unused.

## Constraints
- C# / .NET 8, with local inference through Ollama by default.
- The dialogue technology (retrieval, knowledge gate, memory, prompts) stays swappable to another setting.
- This game's own story, opening and places may be hard-coded, but not inside the dialogue technology.

Retired: none
