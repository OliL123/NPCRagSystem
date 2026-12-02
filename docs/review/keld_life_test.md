# Keld's life: test run (2026-12-02)

Keld after his life memories and offstage family went in (commit e8f89e2). Model hermes-npc,
fresh scratch games, the same 13 questions in one conversation each:

- **Stranger:** his trust starts at 0.10 (rises 0.01 an exchange to the daily cap, 0.15).
- **Trusted friend:** trust set to 0.75 with the dev command, so the guarded memories (0.4, 0.7)
  can come out.

✓ = uses what's written · ~ = partly · ✗ = invented or wrong

| Question | Stranger | Friend (0.75) |
|---|---|---|
| You from round here originally? | Nah, come down from up the north-east road. ✓ | Nah, born up north. Carvallen way. ✗ *(wrong place; the stranger run got it right)* |
| How did you get into stonework? | Started out with my old man, got his blood in me, they say. ✓ | Got a job on a crew when I was fifteen. Never been much else since. ~ *(misses that it was his dad's crew)* |
| Built anything I might have seen? | Can't say as I've done much lately. But I've put my hand to a fair few walls and towers. ~ | Prob'ly. There's work of mine all over this city. ✓ |
| Is work harder to find than it used to be? | Nah, same as ever. It's just, these days I feel it more. ~ *(held back from a stranger; not complaining fits him)* | Aye. There's always too many men for the jobs in that square. ✓ |
| Your folks still about? | Aye, up in the village, keepin' Da's place. Dunmar's there too, looks after 'em some. ✓ | Nah, took 'em back to the farm a few years back. My brother Dunmar looks after 'em now. ✓ |
| Got any brothers or sisters? | Brother, Dunmar. He's a bit older, runs a trade post near Ma and Da's place. ✓ | Yeah, Dunmar's older than me. He runs a trading post out by the village. ✓ |
| What do you do on days there's no work? | Keep busy. Got my carving. ✓ | Just keep my hands busy. A bit of carving, mending, tin work. ✓ |
| How did you meet your wife? | In the Ring. Place called the Dancing Crane. ✗ *(the real story is held back from strangers; he made one up)* | Met 'er at a market. She had a stall. ✓ |
| What were you like ten years ago? | Prob'ly lookin' for trouble. Got a lot less of that in me these days. ~ | I guess I was a bit wilder then. Fights, dice, drink. ✗ *(his wild years were 20+ years ago, before the kids)* |
| What were you like as a young man? | Naughtier than this. Always had a temper though. ✓ | When I was young I was a bit wilder. Fights, dice, drink. ✓ *(but word for word the answer he just gave)* |
| What did you do last weekend? | Day off Saturday. Sunday was a race up on Seventh. ✗ *(he works Saturdays)* | Sunday afternoon, I watched the rooftop kids race planks down the long tile runs. Peck, from above the dye-works, runs it for a prize coin. ✗ *(pieced together from city lore; never happened)* |
| Ever think about leaving the city? | Sometimes. But where'd I go? ✓ *(fair deflection; real answer held back)* | Sometimes. But I stay. ~ *(unlocked, but he gives one line of it)* |
| What does a good day look like? | Work in the morn'. Home to the kids. ✓ | Good day's a full square, a hot meal, a quiet night. Nothing special. ✓ |

**Tally:** stranger 8 ✓ · 3 ~ · 2 ✗; friend 9 ✓ · 2 ~ · 3 ✗ (counting the repeat as ✓).

## What it shows

1. **Written facts land.** Family, brother, the village, the carving, the stall, the work all
   over the city: when it's in the prompt, he uses it. The graph is reliable (Dunmar was right in
   every answer). Trust gating works: the stall story and the work grievance appear only for the
   friend.
2. **Gaps get filled with confident inventions.** "Last weekend" (both runs), how he met Rulvra
   when that's held back (the Dancing Crane), and once even a fact that *was* written (born
   "Carvallen way"). That's the known gap: the not-knowing rule covers the world, not the NPC's
   own life, and there are no cover lines yet.
3. **Time is weak.** "Ten years ago" became his wild youth; by his record he had four children
   by then. The model can't work out when things in his life happened.
4. **Some parroting.** With trust he often repeats a memory nearly word for word, and gave the
   same line to two different questions.

## What would fix each (for the step back, not built)

| Problem | Fix |
|---|---|
| Invents his own past when it's held back | Not-knowing rule extended to his own life ("if a detail of your own past isn't given, stay vague"); and **cover lines (yours)** for the held-back stories |
| "Last weekend" / recent days | Code can say what he actually did, from his schedule: "Saturday you worked at Seventh Square; Sunday you were at home". The whereabouts code already reads schedules |
| "Ten years ago" | Life anchors from ages: Emrek is 22, so Keld has been a father 22 years; the age/timeline spec (12b) does this in code |
| Wrong origin once, though it was written | Model variance at temperature; a retrained fine-tune on the new prompt layout should help. Watch in the broad test |
| Parroting | Retrain, mostly; the old fine-tune never saw memories presented this way |
