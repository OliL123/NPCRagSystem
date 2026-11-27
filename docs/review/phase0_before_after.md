# Phase 0: before and after

Same scripted conversations, run once on each version with the fine-tune (`hermes-npc`), each starting a fresh game in its own folder. Old = `main`; new = `phase0-fixes`. Sampling is random, so single replies vary run to run; the averages and the memory counts are the signal.

## Numbers

| Measure | Old | New |
|---|---|---|
| Replies logged | 14 | 14 |
| Average words per reply | 123.6 | 18.7 |
| Longest reply (words) | 445 | 32 |
| Average sentences per reply | 10.3 | 2.1 |
| Replies over 4 sentences | 11 of 14 | 0 of 14 |
| Sicart, turns 1-4 avg words | 72 | 25 |
| Sicart, turns 5-8 avg words | 284.5 | 18.8 |
| Average prompt size (tokens, est.) | 3478 | 3444 |
| Sicart: memories stored about you (incl. doubted) | 0 | 7 |
| Sicart: encounter summaries | 1 | 1 |
| Keld: memories stored about you (incl. doubted) | 1 | 1 |
| Keld: encounter summaries | 0 | 0 |
| Errors in the run output | none | none |
| Time for the whole script | 259 s | 110 s |

**What this shows**

- **Replies are about 6× shorter** (124 → 19 words on average) and never exceed 4 sentences. The old version also snowballed: Sicart's later replies averaged 285 words against 72 early on. The new one doesn't grow.
- **Memory works on the fine-tune.** Sicart kept nothing in the old version and 7 accurate memories in the new one. Keld kept one memory in each, but in the new version he files it as doubted, because his trust in a stranger is 0.1 and the credibility weighting now actually takes effect.
- **Encounter summaries stopped inventing.** Old: the player "vanished", "a twisted game or test". New: what was actually said, plus his real wariness.

**Caveats**

- **One run per version.** Individual replies vary between runs; read the averages and the memory counts, not single lines.
- **"Sicart, turns 5-8" only covers turns 5-6 in the new run.** He dismissed the player at turn 6 and walked off. The old Keld conversation ended early the same way.
- **Recall works but isn't reliable yet.** Asked "do you remember me?", the old Sicart denied everything; the new one used what he knew ("You're a chandlery down at the docks, aren't you? … Your brother's in some sort of trouble") while staying cagey about having met. But in an earlier test run he denied it despite having the memory, and Keld recalled nothing in either version (his one memory is doubted). The low-trust guard rules push NPCs toward denial, and trust can't rise yet. That's phase 1.

## What each NPC remembered

### Old

**Sicart** — memories:
- (none)

**Sicart** — encounter summary: I remember standing there, struck by how abruptly they turned and left me behind without so much as an explanation or farewell. It made my skin crawl, this sudden disappearance, like I'd done something to offend them even though we hadn't really spoken all that long. As they vanished into the distance, all kinds of unsettling thoughts swirled through my mind - had they meant to deceive me from the start? Was this some twisted game or test to see how far I'd follow along blindly? I couldn't shake the sinking feeling that our fleeting interaction had somehow put me at risk, vulnerable out here all alone.

**Keld** — memories:
- The traveller is new to the city and recently arrived at the docks.

### New

**Sicart** — memories:
- The traveller referred to me as 'the man who knows things'.
- In this city one can find out anything about anyone.
- The traveller has family operating a chandlery business at the docks.
- The traveller's brother seems important to them.
- The traveller suspects someone informed on their brother to House Bituris.
- The traveller offered payment, indicating they want information and are willing to negotiate the cost.
- The traveller asked if Sicart remembers them and what Sicart knows about their family.

**Sicart** — encounter summary: I chatted casually with the traveler until I decided it was time to end the conversation. They called me 'the man who knows things', hinting at my reputation for knowledge. When I pressed them about why they wanted information, they mentioned having family in a chandlery business down by the docks, and implied there may have been a betrayal within their ranks related to House Bituris. As we wrapped up our discussion, they flatly offered payment upfront, making clear that acquiring sensitive information was their goal all along. Throughout our exchange, I felt a growing sense of wariness and uncertainty.

**Keld** — memories:
- (doubted) The traveller said they're new to the city and arrived via the docks.

## Reply by reply

A reply marked *not asked* means that NPC had already ended the conversation (dismissed the player) before the question came up.

### Sicart: I hear you're the man who knows things.

**Old** (24 words, 4 sentences):

> That depends on what you need to know. And who's asking. My information doesn't come cheap. What can I do for you? *shifts slightly*

**New** (15 words, 1 sentences):

> *raises an eyebrow* And what makes you think I'd tell a stranger like you anything?

### Sicart: They say you can find out anything about anyone in this city.

**Old** (48 words, 5 sentences):

> There may be ways to get certain kinds of answers. But nothing is free down here. Why don't you tell me exactly what kind of thing you're looking for? Then we'll discuss my fees. *leans back* Nothing is too trivial or too sensitive when you pay well enough.

**New** (32 words, 3 sentences):

> That's a tall claim. If you're looking to buy information, you'll need to speak to my people. *gestures vaguely behind you* I'm just here to make sure they don't talk too much.

### Sicart: I came up from the docks; my family runs a chandlery there.

**Old** (52 words, 4 sentences):

> A chandlery, hmm. That means ropes and sails mostly these days but once upon a time they'd sell everything needed to outfit a ship, including cannons and gunpowder if you had the coin. A lucrative trade. *glances toward the waterfront* So why leave that life behind and come hunting for secrets instead?

**New** (32 words, 3 sentences):

> You don't look like a sailor. *looks you up and down* But I suppose your family could have something I might be interested in. What kind of information are we talking about?

### Sicart: I need to know who informed on my brother to the House.

**Old** (164 words, 15 sentences):

> Informed on him? To which house did he speak ill, my friend? There are many ears listening and not all of them belong to people happy with their place in things. The docks breed ambition as much as salt breeds mussels under the wharf. *smiles thinly*
> 
> But no matter. If I can uncover that information for you, whether it's one of the local watchmen or someone higher up whose name has been whispered into more than one ear, it will cost you. Considerable sums of money change hands for certain kinds of knowledge down here. It depends on just how dirty that secret is. 
> 
> How much are you willing to spend to bring his betrayer to light?
> 
> *leans forward intently*
> 
> Do we have an agreement then? Because without a commitment from you to cover my expenses, what good am I to you? Speak plainly so there are no misunderstandings. Will it be enough to get you started? Shall we begin? Or would you prefer...

**New** (21 words, 3 sentences):

> *leans back* Your brother, eh? In trouble with House Bituris? I could find out for you, but it won't come cheap.

### Sicart: I can pay. Name your price.

**Old** (228 words, 19 sentences):

> Very well.
> 
> Your first step should be discreet inquiries at the taverns near where your family conducts business. A chandlery attracts all manner of men, sailors seeking tar and canvas, smugglers looking to offload contraband during daylight hours, laborers needing supplies. Someone who wanted to stay out of sight might use those same taverns to make contact with potential buyers or sellers. Talk to barmaids, listen carefully outside when men think they're alone. Sometimes even the lowliest wench overhears dangerous secrets in passing.
> 
> From there... *pauses, considering* From there things get expensive quickly. There are eyes everywhere in this city, but the kind of watcher paid to report directly on House activities doesn't work cheaply. My contacts among them will cost you dearly. But if you want results...
> 
> If I were you, I'd start tonight after dark. Slip down into that part of town and keep your ears open. And remember, anything you hear, anything you learn? Comes through me. The more information you gather for me to puzzle together, the better my chances of uncovering which snake slithered its way back to their masters with news of your brother's misdeeds.
> 
> The sooner we start, the faster we'll reach the end of this hunt. So it begins. 
> 
> When do you plan to set out on this search for truth?
> 
> *leans back again; crosses arms, watching you closely now*

**New** (19 words, 2 sentences):

> *narrows eyes* You've got to have something else, then. What's in this for you, sailor boy from the docks?

### Sicart: Please. He's all I have left.

**Old** (199 words, 19 sentences):

> Then don't waste time mourning what was lost last night before setting out today to find answers yourself. If you're going to undertake this mission, then undertake it properly.
> 
> Because nothing happens without a price here. Not on this side of the river anyway.
> 
> And so you should know from the beginning - if you unearth something that implicates someone with power or influence... Someone who could make life difficult for you or those closest to you... Well, those are the kinds of secrets even I won't dig up unless the coin is right in advance.
> 
> I'm not doing this for pity or charity. You hired me because nobody else can help you. Don't forget it. Now go.
> 
> *waves you off dismissively* Get started while you still have daylight. And remember everything you hear comes through me first. You understand? Do I need to repeat myself or will you heed my advice now?
> 
> *Narrows eyes at you*
> 
> You'd better leave before I change my mind about taking this case. *narrows eyes further* Now go on, get out of my sight. There's work to be done and you're wasting time standing around talking when there are streets to cover. 
> 
> Go already!

**New** (26 words, 2 sentences):

> *pauses, considering* You'd best talk to my people then. *stands up* But if your brother gets himself in deeper, don't come crying to me. *walks away*

### Sicart: Where did you learn to talk like that?

**Old** (266 words, 15 sentences):

> Like what?
> 
> The city doesn't care where its cutthroats learned their trade. What matters is whether they pull the knife out of your back quickly enough for the witnesses to miss which hand it came from.
> 
> If you want lessons in polite conversation, try the libraries near Collegium. If you're looking for a tutor in the finer points of debasement and humiliation, perhaps you should look in a mirror. 
> 
> Now if you'll excuse me, I have work to do. Unless you've paid me for your incessant chatter, then I suggest you find another mark to bleed dry with your endless questions.
> 
> *turns away* You didn't think I became successful by being soft, did you?
> 
> *Pauses, turns back slightly but not fully- facing you* Is there anything else, or shall I continue with my day now? The sooner we end this little chat, the faster I can return to real work - unlike yourself who seems content only to waste hours jawing aimlessly while others actually make coin doing something productive with their days. So... yes... any other reason why you haven't yet decided to leave, or am I permitted to be rid of you at last today?
> 
> *Leans heavily towards dismissive*
> 
> Are you finished now? Or does this never-ending stream of inanities still persist despite all prior indications that you are no longer welcome here? Make up your mind finally and decide once and for all! Because I don't have all bloody day to stand around waiting on stragglers like yourself to depart!
> 
> *Gestures aggressively toward door before turning completely away and focusing intently upon papers*

**New:** *not asked — the NPC had already ended the conversation*

### Sicart: Fine. Your price, the one you named. Now tell me about the informer.

**Old** (445 words, 29 sentences):

> My price doesn't change just because you're eager to get things moving without understanding what's involved.
> 
> *shakes head slowly as if considering whether to say more* 
> 
> The information brokers in the Mid City - they aren't affiliated with any house formally, compensated by multiple clients simultaneously for the same intelligence, careful about which of their clients they tell what. They operate there- in the bath houses and eating houses, positioned at the junction between the upper city's servant networks and the houses' appetite for knowing what their competitors are doing.
> 
> The major houses all maintain counter-intelligence operations, Briganar through its census network, Bituris through its formal informant apparatus, Yambal through its commercial contacts, and all of them are also trying to identify and either recruit or neutralise the independent information merchants.
> 
> *Pauses, looks off into distance*
> 
> There isn't enough coin in Ath to pry open those circles of trust and betrayal entirely. But if an outsider were to come along... Someone who wanted to stay out of sight might use those same taverns to make contact with potential buyers or sellers. Talk to barmaids, listen carefully outside when men think they're alone. Sometimes even the lowliest wench overhears dangerous secrets in passing.
> 
> From there...
> 
> *pauses again, considering* From there things get expensive quickly. There are eyes everywhere in this city, but the kind of watcher paid to report directly on House activities doesn't work cheaply. My contacts among them will cost you dearly. But if you want results...
> 
> If I were you, I'd start tonight after dark. Slip down into that part of town and keep your ears open.
> 
> *leans back again; crosses arms, watching you closely now* And remember, anything you hear, anything you learn? Comes through me. The more information you gather for me to puzzle together, the better my chances of uncovering which snake slithered its way back to their masters with news of your brother's misdeeds.
> 
> *leans forward intently*
> 
> The sooner we start, the faster we'll reach the end of this hunt. So it begins. When do you plan to set out on this search for truth?
> 
> *Nods towards door expectantly*
> 
> Go ahead- take some time to think about what I've said here before deciding how to proceed from here. Don't feel pressured to decide immediately - this is your case after all, not mine. Take as much time as you need to deliberate over everything discussed thus far before reaching a decision about next steps. 
> 
> Remember though: every second spent deliberating is another second where progress stalls. So don't dally too long- choose a direction and stick to it, or else abandon this whole endeavor entirely. Your choice. What say you?

**New:** *not asked — the NPC had already ended the conversation*

### Sicart: Do you remember me? What do you know about my family?

**Old** (75 words, 6 sentences):

> *looks away* I can't say that I do. Your name doesn't ring any bells and we've certainly never done business together before as far as I recall. As for what I might know about your family... *pauses* I don't keep track of personal information like that. My world's full of secrets, but most of those belong to strangers passing through. If there's something specific you're looking for, I'm afraid I won't be able to help.

**New** (28 words, 3 sentences):

> You're a chandlery down at the docks, aren't you? Can't say I remember meeting you before, but it's a big city. Your brother's in some sort of trouble.

### Sicart: Are you alright? You look done in.

**Old** (61 words, 5 sentences):

> *sighs* Just tired out from another long day down here in the Undermarket. It takes a lot of mental energy to keep track of all the comings and goings around these parts. Don't worry about me though - I'll rest soon enough. Right now I need to focus on work. *glances back up at you* Was there something specific you needed today?

**New** (2 words, 1 sentences):

> I'm fine.

### Keld: Morning. Any work going today?

**Old** (27 words, 5 sentences):

> *glances up* Mm-hmm, maybe. Foreman Gahris usually brings masonry work if there's any. Can't promise though. *pauses* How 'bout you, traveler? Looking for a job yourself?

**New** (18 words, 2 sentences):

> *pauses, glances up at the overcast sky* Workin' goes if you get it. Gotta git there early though.

### Keld: You look like you've been at this a while.

**Old** (39 words, 5 sentences):

> Ah, yeah, just passing time here till the square opens. *shifts weight to other foot* Nothing else really for a man like me in this city. It's all we got. *shrugs* You looking to get started soon too or... ?

**New** (10 words, 2 sentences):

> Been at it since mornin'. Ain't had me break yet.

### Keld: I'm new in the city, came up from the docks.

**Old** (79 words, 9 sentences):

> Oh, yeah? Where exactly were you before Antitheis then?
> *scoffs* Never seen many travelers come through these parts. Usual crowd stays around the waterfront, don't much wander out this way.
> 
> Well good luck I guess. *pauses* If you're looking for work, masonry can be alright depending what sorta shape they put ya in. Depends who ya know mostly though. 
> 
> But yeah, best of luck. Don't think I'll see ya round here again likely.
> *turns back towards hiring square entrance*

**New** (12 words, 2 sentences):

> Docks. *glances at you, unimpressed* Ain't no dock work for me then.

### Keld: What's the hardest part of the job?

**Old:** *not asked — the NPC had already ended the conversation*

**New** (12 words, 2 sentences):

> The hardest part's always the end. By the end you're just tired.

### Keld: Tell me about your family.

**Old:** *not asked — the NPC had already ended the conversation*

**New** (13 words, 2 sentences):

> My wife lives up in the Inner Ward. Ain't seen her in days.

### Keld: Remember me? Where did I say I came from?

**Old** (24 words, 4 sentences):

> *glances up* No, don't remember ya. First time seein' ya here. Can't recall where ya said yer from either. *pauses* What's it matter anyways?

**New** (22 words, 2 sentences):

> *looks up from his work, squints at the traveler* I ain't rememberin' every person what passes through here. What's it matter anyhow?
