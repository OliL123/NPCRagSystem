# Goal review: NPCRAGSystem (whole project), November 2026

**Verdict:** Don't rebuild from scratch. The skeleton and the authored world are sound. Personas
failed because of fixable plumbing (no context size, JSON that the fine-tune breaks, unbounded
replies, one book drowning the lore) and because the game layer the mystery needs was never built
(knowledge gating, earnable trust, a clue graph). Keep the engine, fix the plumbing, and build the
missing layers as new code. 1 of 9 goals is met; G2 and G9, both core, are not met.

Reviewed by two independent reviewers, plus live tests against Ollama (blind persona A/B replay,
JSON-mode memory tests, context-size checks). Build: succeeds, 0 warnings, 0 errors.

## Goals

★ = core (full scale) · ~ = just needs to work (lower bar)

| # | Goal | Score | Status | Evidence |
|---|---|---|---|---|
| G1 ★ | Answers draw on the right lore and don't contradict the setting | 4 | Not met | Retrieval machinery works (`RagPipeline.cs:498-559`), but `Stories_in_Construction_II.txt` is 70% of ingested lore, min-keep forces 3 chunks into every turn (`SystemConfig.cs:38`), and retrieval never knows which NPC is speaking. In the A/B replay, Sicart denied his Collegium past and invented an informer ("Fosinath"). |
| G2 ★ | NPCs remember the player across sessions; memories fade and blur | 3 | Not met | On `hermes-npc`, per-turn extraction stored 0 of 4 and session merging kept 0 of 4 (JSON wrapped in `{"memories":…}`), so every session's memories are deleted (`NpcMemoryManager.cs:266-274`). On `hermes3:8b`, only one memory per call. Reinforcement weakens memories (`:308-309`); a full list deletes rather than blurs (`:81-88`). Decay design itself is sound (`:149-155`). |
| G3 ★ | Mood, body and relationship change tone and disclosure | 4 | Not met | State block is well built (`PersonaBuilder.cs:251-338`). But trust only ever decreases (`RagPipeline.cs:1289` is the only write), moods never relax (baseline reset is the dev `reset` command only, `GameLoop.cs:1414`), and every `leave` records a rude walk-out (`GameLoop.cs:1057`). |
| G4 ~ | Schedules, movement, gossip | 5 | Partly met | Schedules valid, but 42/66 NPCs have one block. Gossip treats all 26 Antitheis locations as one place, renders hearsay as first-hand memory (`PersonaBuilder.cs:159-168`), is never delivered across towns (`PendingGossipStore.cs:8`), and has nothing to spread on the fine-tune (G2). |
| G5 ~ | Lie detection by gullibility; erratic players | 5 | Partly met | Gullibility gate works (`RagPipeline.cs:1252`). Anything opening with did/is/are… skips detection (`ClaimDetector.cs:38`), so "Did you kill him?" is never an accusation. Incoherence threshold 0.2 (`ConversationTracker.cs:19`) sits below the embedding model's whole score band. A detected contradiction permanently demotes the NPC's own authored memory (`RagPipeline.cs:1270-1275`). |
| G6 ~ | Runs fully on a stock 8B model | 6 | Partly met | Runs. No `num_ctx` is sent (`OllamaLlmService.cs:144`); `ollama ps` confirms a 4,096 default, which the median prompt reaches near the 6-turn history window. Replies snowball in length and drift into assistant voice. Model picker offers `nomic-embed-text` as a chat model (`ModelPicker.cs:24-32`). |
| G7 ~ | Playtesters run a prebuilt build with only Ollama | 7 | Partly met | Test zip is a self-contained 68 MB exe with no `Data/Saves`, so it works. Not reproducible (no publish profile in the csproj). Only `HttpRequestException` is caught (`GameLoop.cs:1050`), so a timeout crashes the game. |
| G8 ★ | Fine-tune voices characters better than stock | 5 | Partly met | Blind A/B: the fine-tune was the only version that kept Sicart's backstory and his price and didn't invent facts (your #2, my #1). But no eval harness, 303 of 309 rows are single-turn, 0 of 309 rows contain the current `[WHAT YOU GUARD]` prompt block, and as the single model it breaks all memory bookkeeping (G2). |
| G9 ★ | Personas stick across a conversation and across sessions | 3 | Not met | Causes, most to least important: memory wipe on the fine-tune (G2); replies snowballing in length with no cap; the scholar book's voice in every prompt; shared "guard/curt" rules plus a trust that can't rise flattening everyone into one voice (`RagPipeline.cs:608-617`, `PersonaBuilder.cs:441-442`); each fact written twice in slightly different words (46% of world memories restate the persona); coin-flip memory inclusion (`PersonaBuilder.cs:137`); fine-tune trained on an older prompt. |

## Quality

| Area | Score | Why |
|---|---|---|
| Correctness | 4 | Builds clean, but confirmed data-loss bug (G2 memory wipe), canon demotion, reinforcement bug, crash on timeout. |
| Readability | 6 | Comments explain the why well; two ~1,500-line files; some stale notes (`PersonaBuilder.cs:128` TODO for decay that exists). |
| Structure | 5 | Interfaces exist, but `GameLoop` and `RagPipeline` are god classes that write to the console directly; `PersonaBuilder` static; `SemanticCache` dead code. |
| Security | 7 | No secrets in the tree. `.claude/settings.local.json` is committed. `LogTrainingData` defaults on, so testers' turns are logged locally. |
| Performance | 6 | Fine on GPU. Serial claim-detection call before every reply; prompt-cache prefix changes every turn (clock and random memories inside it). |
| Testing | 2 | No tests. The build is the only automated check. |

## Where the reviewers disagreed

- **G2 (3 vs 5):** the second reviewer flagged the JSON shape mismatch as "probable, needs verifying". I tested it live: the fine-tune stores nothing and the merge step deletes the session. Settled on 3.
- **G1 (4 vs 5), G3 (4 vs 5), G8 (5 vs 4), G7 (7 vs 6):** one point apart. The live A/B and the zip check settled each.
- **What the second reviewer found that I missed:** the shared guard/curt rules flattening personas, the fine-tune's prompt mismatch, accusations phrased as questions, canon demotion, the crash path, and the reinforcement bug. All checked and confirmed.

## Drift

- Fine-tune data tooling (training logger on by default, `tag`/`collect`), control vectors (not wired in), `compare` mode, self-critique, `SemanticCache` (dead). Useful research, but none of it serves the mystery. Park it.
- Lathvel and the gate markets: outside the mystery's map. Switch off in config for the mystery build.
- `BRIEF.md` is stale: no G9, no mystery goal, and G1's priority is undecided.

## Keep, fix, rebuild

- **Keep:** the Ollama service and model abstraction, the retrieval machinery, the memory decay design, the state block, locations and the registry, saves, the dev commands, and above all the authored world, cast and lore.
- **Fix in place:** the plumbing bugs in phase 0 below. Small, contained changes.
- **Build new:** the knowledge gate, earnable trust, gaslighting, schedules v2, the NPC record restructure, the clue graph. New layers beside the old code, not a rewrite of it. Split the god classes only where new code touches them.
- **Pause:** fine-tune retraining, until the prompt format stops changing. Every prompt change makes the tune stale.

## Fix list

**Phase 0: make what exists work (each S unless noted)**

1. **Schema-enforced JSON for memory calls, run on a stock bookkeeping model** (`OllamaLlmService`, `Program.cs:155-157`). Raises G2, G4, G9. Effort: S–M.
2. **Send `num_ctx` 8192** (`OllamaLlmService.cs:144`). Raises G6, G9.
3. **State-based length cap: cut the stream at N sentences, store the trimmed reply in history, soften the repetition penalty to ~1.05.** Raises G9, G3. Effort: M.
4. **Scholar book out of NPC retrieval; no forced min-keep** (`SystemConfig.cs:38`). Raises G1, G9.
5. **Polite exit: stop recording every `leave` as a snub** (`GameLoop.cs:1057`). Raises G3.
6. **Fix reinforcement and remove coin-flip memories** (`NpcMemoryManager.cs:308`, `PersonaBuilder.cs:137`). Raises G2, G9.
7. **Gossip keeps its source** (`PersonaBuilder.cs:159-168`). Raises G4.
8. **Catch timeouts and dropped streams; filter embedding models from the picker.** Raises G7, G6.

**Phase 1: foundations for the mystery**

9. **Knowledge items, one gate, tag registry and validator.** Raises G1, G9; mystery foundation. Effort: L.
10. **NPC records say each fact once** (inner life in the persona, facts as knowledge items, one appearance block, duplication lint). Raises G9. Effort: M + authoring.
11. **Trust and mood driven by defined player actions; moods relax to baseline; accusations as questions count.** Raises G3, G5. Effort: M.
12. **Gaslighting as reversible doubt with a ledger.** Raises G5. Effort: M.
13. **Schedules v2** (routines, weighted options for chosen characters, a roaming wildcard, flag conditions, named days, `where` preview). Raises G4. Effort: M.
14. **Tests for the gate, schedule resolver and memory maths.** Raises Testing. Effort: M.

**Phase 2: the game.** Clue graph, outer-ring district cards, the Carvallen tutorial case, the summons, then retrain the fine-tune on the new prompt with multi-turn data.

## Future potential

- **Planned: the mystery.** First step: the knowledge-item format (fix 9) is the clue graph's data model, so a clue is just a knowledge item with stricter gates.
- **Planned: the deity mechanism in the shrine plot.** First step: give belief its own tag and gate, so "what the folk practice believes" is authored once and disclosed by trust like any secret.
- **Opportunity:** the validator from fix 9 can also check district cards and schedules, which gives you one `validate` command for all world data.
