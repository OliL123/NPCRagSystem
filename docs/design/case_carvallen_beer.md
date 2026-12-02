# The Carvallen tutorial: the missing beer

Status: **story being decided, nothing built** (2026-12-02). This is the whole first playable version
(BRIEF.md). "Decided" is Oliver's. "Suggested" is Claude's and can be cut or changed freely.

## Decided

- **The problem:** the Sleeping Hound's imported beer keeps coming up slightly short.
- **The truth:** some of the rowdier village kids, mid-teens, sneak in at night and nick a little
  because the town bores them. They take it out to some ruins in the forest, light a campfire and get
  up to silly hijinks. Nothing serious; a typical village quabble.
- **The job:** the town already knows the detective from odd jobs. He's hired cheap, because he has
  little other work: food and board, which suits him well.
- **One inn only.** Corin trusts Tanguy, the carter. He doesn't suspect him; he just has no idea what
  is happening.
- **Catching them:** the player can spook the kids by pretending to be something in the woods.
- **The ending is the player's choice:**
  1. tell Corin;
  2. make the kids tell Corin themselves;
  3. leave it be, but warn them off. This is more likely to stick if they got a scare first.
- Corin's grandchildren are **not** part of this.

## Suggested: the trail

| Step | Who or where | What the player learns | Opens |
|---|---|---|---|
| 1 | Corin | The job, and that the shortfall is small and regular | the case |
| 2 | Tessa | Her accounts: only the imported beer, never money or food, and always found in the morning | it happens at night |
| 3 | Tanguy | He counts the casks in with Corin, and they arrive full | it goes missing at the inn, not on the road |
| 4 | Bren | His crew found a cold campfire at the ruins | the ruins |
| 5 | Aeddan | At nineteen he's nearest the kids in age, and knows who goes out there. He says so at trust 0.4 | who it is |
| 6 | The ruins, at night | The kids, the beer and the fire | the scene and the choice |

- Steps 4 and 5 both lead to step 6, so one missed conversation can't block the case.
- Aeddan starts at trust 0.3. Friendly talk on two separate days takes him past 0.4.
- Loup makes a natural false lead: loud, drinks, always short of coin.

## Suggested: how the endings play

| | Scared them first | Didn't |
|---|---|---|
| **Tell Corin** | He's relieved, and laughs about the "thing in the woods" | He's relieved, and the kids resent you |
| **They own up** | They go willingly | They need persuading |
| **Warn them off** | It stops | It stops for a while, then starts again |

## Needs changing in the world data

- **Tanguy** drives "the empty wagon back" from Antitheis in his persona and a memory. He needs to
  bring the beer.
- **No ruins exist near Carvallen.** They need a place in the forest, and a line or two on what they are.
- **No cellar exists as a place.**
- **The kids need writing** as characters (Oliver).
- **Corin** needs to know about the shortfall and the job; the others need their piece of it.
- **The opening** still has the amnesia version.

## Needs building

- Looking at something in a place (the casks, the cold campfire).
- The scene at the ruins: watch, spook them, or walk in.
- Closing the case with one of the three endings, and people remembering which.
- NPC schedules can't cross midnight, so the kids' nights run from evening until midnight for now.

Clues, the journal, trust and flags already work.

## Details Claude invented on 2026-11-29, for Oliver to keep or cut

Oliver asked for the town to know him for odd jobs. These specific jobs were Claude's:

- Corin: he fixed the bad hinge on the cellar door and wouldn't take a coin.
- Tessa: he mends fences and brings the flour sacks in off the cart.
- Bren: he covered two days on the crew when Dav turned his ankle.
- Bren: a sawyer off the southern crew said his name, and he went quiet.

If the hinge stays, it could be a joke: since he fixed it, nobody hears the kids going in.

## Still to decide

1. The kids: how many, their names, and what each is like. Young-sounding names free in
   `Data/Lore/Name_Pool.md`: Teilo, Deri, Iestyn, Aeron (boys); Lowri, Nesta, Gwenno, Ffion (girls).
2. What the ruins are, and whether the village has a story about them. A local ghost story would make
   the scare work, and would be a first small taste of the old beliefs.
3. Keep or cut the invented details above.
4. How the tutorial leads to the summons back to Antitheis.
