# What changed, and why

Everything since the November review, in plain words: what was wrong, what changed, how it was
checked. Nothing is merged into `main` or pushed. It's all on two stacked branches:

- `phase0-fixes`: one commit, the eight quick fixes.
- `knowledge-gate`: built on top, one commit per step, plus data fixes.

To see it all: `git log --oneline main..knowledge-gate`. Tests: `dotnet run --project tests/NPCRAGSystem.Tests` (77, all pass).

---

## Phase 0: make what existed work

| What was wrong | What changed | How it was checked |
|---|---|---|
| **On the fine-tune, NPCs remembered nothing.** Memory calls asked for JSON lists; the model wrapped them in its own keys, the parser found nothing, and leaving a conversation deleted the session. | Memory, merging and gossip calls now give Ollama an exact JSON shape (a schema). If merging returns nothing, the originals are kept. | Live: Sicart stored 0 memories before, 7 after. |
| **Replies snowballed.** No length limit; each long reply taught the next one to be longer (one hit 445 words). | Code picks a sentence limit from the NPC's state and cuts the reply there as it streams. The trimmed reply is what goes into history. | Live: average reply 124 → 19 words; replies over 4 sentences 11/14 → 0/14. |
| **Ollama dropped history silently.** Its default memory window (4,096 tokens) was never raised. | 8,192 on every call. | `ollama ps` showed 4096 before. |
| **Dramatic, rambling voice.** A strong repetition penalty pushed out plain words. | Softened 1.15 → 1.05. | Part of the before/after run. |
| **One book drowned everyone's voice.** The scholar's book was 70% of all lore, and every turn was forced to carry three passages, even "hello". | The book was taken out of search (later made scholars-only), and small talk no longer gets forced lore. | Blind A/B test; you ranked it best. |
| **Every goodbye was a snub.** `leave` always recorded "walked away mid-conversation". | Only rude if the NPC had just asked you something. | Code read. |
| **Reinforced memories got weaker; memories flickered.** | Reinforcing restarts the forgetting clock; no more coin-flip inclusion (faint memories show as "vaguely remember"). | Code read. |
| **Gossip lost its source.** Heard rumours showed as first-hand memories. | Gossip keeps who said it and shows as hearsay. | Code read. |
| **Timeouts crashed the game.** | Network errors and timeouts are caught and reported. | Code read. |
| **Encounter summaries invented things** once memory worked ("rare maps", "growing fond"). | The summary prompt now says to use only what was learned. | Live: the re-run summary stuck to the facts. |

Full numbers: `docs/review/phase0_before_after.md`.

## Knowledge gate: code decides who knows and says what

The idea: everything an NPC can say is a knowledge item, and one gate in code decides, every
turn, whether this person could know it, whether it's relevant, whether they'll say it, and how
sure they are. The model only sees what passes. Spec: `docs/design/knowledge_gate.md`.

| Step | What it does | Why |
|---|---|---|
| 1. Data model, tags, validator, tests | Memories gain optional gate fields; NPCs get tags (district, trade, class, family, faith, group); every allowed tag lives in `Data/World/knowledge_tags.json`; a `validate` command catches typos and unreachable clues. | A typo'd tag would silently make a witness know nothing; now it fails loudly. |
| 2. The gate | Public / guarded / secret, with trust thresholds, required clue flags, loose lips, and doubt for gaslighting later. Secrets are never even hinted at below their threshold. | So a secret can't leak and a clue can't be found early, whatever the player says. |
| 3. Prompt rewrite | The gate's verdict goes in as "what you know / holding back / no longer sure of". The always-on "be curt, give strangers nothing, no monologues" rules are gone; rules now appear only when they apply. Replies can run to 8 sentences when invited ("tell me about…", a passion). | Those rules flattened every NPC into the same dismissive person. Rules shrank about 990 → 354 tokens. |
| 4. Lore scoped by who'd know it | `Data/Lore/lore_manifest.json`; search only looks at lore the speaker could know and never falls back to everything. The scholar's books are for scholars (Sicart, Krad). | The fishwife shouldn't recite imperial history. |
| 5. Clues and a journal | When a clue passes the gate and it's what you're asking about, the NPC is told to share it and the game records it in your journal in your authored words. `journal` is a player command. | Discovery shouldn't depend on how the model phrases things. |
| 6. Tag every NPC, sort every memory | All 66 NPCs tagged; 285 memories sorted: 135 anyone, 98 trusted, 27 close only, 25 secret. | Defaults for you to review: `docs/review/memory_sorting.md`. |

Live result: Sicart names a price and sees the deal through instead of sending you to "my people";
Keld answers a Collegium question with "I ain't never set foot inside it"; a test clue was found
and journalled. Full comparison: `docs/review/knowledge_gate_before_after.md`.

## Found in the audit

- **Every day-specific routine ran a day late.** Your schedules use 0 = Sunday (Rulvra's day-0 visit is "Sundays", the Varennes' day-6 market is "Saturdays"); the code read 0 as Monday. Fixed in code, so your data is unchanged; day 1 is still a Monday. 8 tests.
- **My mistakes, corrected:** Krad and Kira are married (I'd said siblings, in chat only); Tailor's Bridge is in Mid City, not the Outer Ring; "the test build works" was never actually run on a clean machine; Keld's "my wife, my children… back in town" was partly wrong (she lives in the Inner Ward), and I'd called it progress.

## Your data, changed at your request

- **Carvallen remembers the new player:** a city man with some kind of force, good fun over a drink, does odd jobs round town; Tessa and Bren have seen him flinch at his name. The old trader-with-debt-hunters story and Sael's blood-brother oath are gone.
- **Peck:** "My uncle says the rooftops are going to kill me."
- **Outer Ring district card (draft):** `Data/World/districts.json`, built only from your existing writing, with a note on where each line came from. Checked live: Keld uses it, Corin in Carvallen doesn't get it.

## Not done yet, or still wrong

- **Secrets in persona text aren't gated.** Kira's identity is in her persona as well as her secret memory; about 130 memories restate their persona. That's the persona restructure (say each fact once).
- **Trust can't rise yet**, so trusted-only memories never open up in play.
- **The opening script** still treats the player as a stranger to Corin, with amnesia.
- **Open questions in your world:** who runs the watch (Caradek says Ambarris, the Catubrix text says Catubrix); whether Kira's "together with Krad… Carantis by blood" should say married; rumour truth values on the district card.
