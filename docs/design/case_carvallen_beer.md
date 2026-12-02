# The Carvallen tutorial: the missing beer

Status: **story being decided, nothing built** (2026-12-02). This is the whole first playable version
(BRIEF.md). "Decided" is Oliver's. "Suggested" is Claude's and can be cut or changed freely.

## Decided

- **The problem:** the Sleeping Hound's imported beer keeps coming up slightly short.
- **The truth:** five of the rowdier village kids, mid-teens, three boys and two girls. The boys nick a
  little beer at night because they want the girls to like them. They all take it out to some ruins in
  the forest and light a campfire: gossip, truth or dare, and later on, spooky stories. Nothing
  serious; a typical village quabble.
- **The job:** the mayor hires him, cheap, because he has little other work: food and board, which
  suits him well.
- **His history here:** early in his career the city force sent him out to solve some murders in the
  area. The mayor took a liking to him then, and has called on him for cases since. These cases are
  his "odd jobs".
- **The mayor** has heard about the trouble in the city, but knows him as a good man and is giving him
  work to help him out.
- **City police are not liked here.** Those who get sent tend to be uppity, look down on village folk,
  and disrupt the folk way of life by breaking up traditions. He was the exception.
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
| 1 | The mayor, then Corin | The job, then that the shortfall is small and regular | the case |
| 2 | Tessa | Her accounts: only the imported beer, never money or food, and always found in the morning | it happens at night |
| 3 | Tanguy | He counts the casks in with Corin, and they arrive full | it goes missing at the inn, not on the road |
| 4 | Bren | His crew found a cold campfire at the ruins | the ruins |
| 5 | Aeddan | At nineteen he's nearest the kids in age, and knows who goes out there. He says so at trust 0.4 | who it is |
| 6 | The ruins, at night | The kids, the beer and the fire | the scene and the choice |

- Steps 4 and 5 both lead to step 6, so one missed conversation can't block the case.
- Aeddan starts at trust 0.3. Friendly talk on two separate days takes him past 0.4.
- Loup makes a natural false lead: loud, drinks, always short of coin.
- **The scare writes itself:** the player creeps up while the kids are telling a spooky story, and can
  become the thing in the story.
- Writing five full characters for one scene is a lot. One boy and one girl could be written in depth,
  with the other three kept light.
- The kids are kept innocent: crushes between themselves, dares and gossip, never flirting with the
  player.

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
- **The kids and the mayor need writing** as characters (Oliver). Carvallen has no mayor yet.
- **What the town knows about him.** Corin, Tessa, Bren and Sael each say he works for some city outfit
  and won't say which. If he solved murders here ten years ago, the older ones would know. Suggested:
  Corin, Tessa, Bren and Tanguy remember him from then; Sael (a visitor), Aeddan and Loup (children at
  the time) and the Varennes (here four years) don't. Only the mayor has heard about his trouble, and
  not the truth of it. He still flinches at his name, because he can't tell who has heard.
- **Corin** needs to know about the shortfall and the job; the others need their piece of it.
- **The opening** still has the amnesia version.

## Needs building

- Looking at something in a place (the casks, the cold campfire).
- The scene at the ruins: watch, spook them, or walk in.
- Closing the case with one of the three endings, and people remembering which.
- NPC schedules can't cross midnight, so the kids' nights run from evening until midnight for now.

Clues, the journal, trust and flags already work.

## Details Claude invented on 2026-11-29: to be replaced

Oliver's "odd jobs" meant cases for the mayor. Claude had made up handyman work instead: Corin's cellar
door hinge, Tessa's fences and flour sacks, two days on Bren's crew. Also invented: a sawyer off the
southern crew saying his name, and him going quiet. Suggested: cut the handyman jobs, and keep the
sawyer, which shows the flinch.

## Still to decide

1. The kids' names, and what each is like. Young-sounding names free in
   `Data/Lore/Name_Pool.md`: Teilo, Deri, Iestyn, Aeron (boys); Lowri, Nesta, Gwenno, Ffion (girls).
2. What the ruins are, and whether the village has a story about them. A local ghost story would make
   the scare work, and would be a first small taste of the old beliefs.
3. The mayor: name, age, and what they're like.
4. Who in Carvallen knows he was city police (see above).
5. Who breaks up the traditions: his own force, or the Paradigm Fists (the Excision's enforcers)? The
   lore says the Fists rarely come this far north, so it could well be the ordinary city police.
6. How the tutorial leads to the summons back to Antitheis.
