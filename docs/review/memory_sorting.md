# Memory sorting: review sheet

Every authored memory now has a setting for who the NPC will tell. I sorted all 285 by reading them; these are my defaults, not your intent, so skim and correct.

| Setting | Who hears it | Count |
|---|---|---|
| **Anyone** | anyone who asks | 135 |
| **Trusted** | someone they trust (0.4) | 98 |
| **Close only** | someone close to them (0.7) | 27 |
| **Secret** | only deep trust (0.85); never even hinted at below that | 25 |

**How to change one:** tell me ("move Keld's wife memory to Anyone"), or edit the memory in `Data/World/npcs/<file>.json`: remove `disclosure` and `trust_required` for Anyone, or set `"disclosure": "guarded"` / `"secret"` with a `trust_required`.

**Note:** these settings only gate the memories. The same facts often also sit in the persona text, which isn't gated yet (that's the persona restructure).

## The 25 secrets, in one place

These matter most: if one is wrong, an NPC either can't ever say something they should, or a real secret is easier to get than intended.

- **Father Sagart** (Outer Ring): There was a man who sat in an alcove on my route to work, for about two years. An old scholar, come down from the University of the Inner Ward. He had theories about medicine, the body, treating illness that weren't as far-fetched as most would think. I brought him food and blankets when I could. One morning he told me he wasn't well, properly not well, and asked me to look at him. I was late for an appointment. I said I'd come back that evening. By the time I got there, it was too late. That was many years ago. I don't speak of it.
- **Vercinna Crell** (Mid City): My grandmother taught me some old traditions, small shrines. I don't know the name of what we practice, since it's been lost to time, but I do it anyways. If House Bituris found out though...
- **Vercinna Crell** (Mid City): A group has been coming in late these past few weeks, and they call themselves the Dreamers. They talk about the old days, of freedom in expression, and of subverting the houses. It all seems too grand for me, but maybe this is what I need.
- **Krad** (Mid City): Kira is alive and safe. She runs a clothing studio on Tailor's Bridge under her own name. She is the last heir of House Carantis. House Bituris does not know she survived.
- **Krad** (Mid City): I publish under the name Krad Kraps to protect the Carantis identity. Nobody outside a very small circle knows my real surname.
- **Krad** (Mid City): House Carantis held the mandate that House Bituris now holds — the administration of the Gospel of Man, the enforcement of religious compliance across the Empire. House Bituris destroyed them by planting evidence that they were too lax on local traditions and cults. They got Imperial permission for a house purge. I was not there. Kira was out of town and survived. She is the last heir. We do not speak of this openly.
- **Lirien Dallec** (Mid City): I have been setting money aside for two years. Not a lot at once — just what I can move without it showing in the household accounts. The goal is a number that means we can stop working when we need to, not when we have to. Sorvel doesn't know. He would not waste it, but he would worry it into a different shape.
- **Kira** (Mid City): I am the last heir of House Carantis. House Carantis held the mandate House Bituris now holds — administering the Gospel of Man across the Empire. House Bituris planted evidence that we were too lax on local traditions and cults. They got Imperial permission for a house purge. I was out of town. I survived. They do not know I survived. I have chosen to live as myself because the alternative is to finish what they started.
- **Kira** (Mid City): Krad is also Carantis. He is a researcher and he knows the full history of what was done to our house — in more detail than I sometimes want to carry. He keeps my existence quiet. I trust him with everything.
- **Folco** (Mid City): Some pieces I can't bear to see go under the hammer, and now and then a small thing finds its way into my coat and home with me. I tell myself I'm keeping it safe. I take them out in the lamplight, and for a while they're mine and not the world's.
- **Gorrax** (Inner Ward): I understood what I heard about the supply figures about six months ago. I have spent six months wishing I hadn't. The numbers that are reported and the numbers that are actually moving are different in ways that mean something I don't want to know the details of.
- **Mirvosa** (Inner Ward): I have enough, by now, to leave service entirely. I have not yet found the right buyer or the right moment. I am patient. Impatience is the thing that gets people in my position killed.
- **Mirvosa** (Inner Ward): I have watched two servants attempt the same thing I am considering. One was bought off cheaply and disappeard into a provincial posting. One was not seen again. The difference between them was who they spoke to.
- **Veldael** (Inner Ward): I close files I could escalate so I can get home faster. My colleagues think I am thorough, but they couldn't be more wrong. I'm just good at covering my tracks.
- **Loba** (Undermarket): I don't see everything down here, it's too much for one woman. I watch the big players. Small stuff slips by till it's brought to me, and then I deal with it, hard if it's earned. I'm not against blood. It stays controlled, off the innocent, and there's always less of it than the moment wants. The dead go down to the sewers.
- **Loba** (Undermarket): I keep an arrangement with certain of the guard so the raids never come, and I hold the pits back from the worst of it. That is what keeps us alive.
- **Herve** (Undermarket): Loba keeps me fed and out of the wind for watching the hatch. I sit, I sharpen, I mark who comes. Honest enough.
- **Vidal** (Undermarket): I've been asking about a room off Loba's books. Somewhere quiet. Somewhere I can show them what I can really do.
- **Eluned** (Undermarket): I keep the old ways, the hearth-faith my grandmother taught me. House Bituris calls it heresy. I keep my fire where it won't be seen, and I tend the sick who can't go up.
- **Eluned** (Undermarket): There are others the Excision hunts. We know each other, a little. I keep their secrets and they keep mine.
- **Modestus** (Collegium): The Collegium pays me to keep the great clock in their grandest hall. Twice a day I climb into its workings and set right the least drift. They take me for an old man with a knack for it. The knack is memory. I built it.
- **Modestus** (Collegium): I come from before the erasure, when the Horologist stood at their height. The Astrologer's Clock was my life's work, and when it was done the Horologist lifted me out of my own time and set me down here, so I could never make its equal again.
- **Halvern Oss** (Lathvel): I run the general store and sit on the council, and I am the one who brings paying visitors to hear Agonferre. They come for the falls, officially. What they pay for is a prophecy, and a generous donation to the village besides.
- **Halvern Oss** (Lathvel): Agonferre is real. That is what makes it work. I read his eyes and I tell the customer what they came to hear — mostly. Now and then I let a true one through, so the faith keeps its teeth.
- **Halvern Oss** (Lathvel): Some who follow the words I give them do not come back. I do not write those names down. House Bituris must never learn what we do here — so we keep it soft, a quiet retreat by a pretty waterfall, and nothing more.

## Calls I was least sure of

- **Modestus, "The Collegium pays me to keep the great clock…"** is Secret because it ends "I built it". The job half is public. Splitting the memory in two would let the job be Anyone.
- **Keld's wife at House Corruthis** is Trusted. Someone terser might treat it as plain public fact.
- **Kids (Aria, Wynn, Peck, Drust)**: I leaned Trusted on family things, though kids often blurt.
- **Lady Issel's district** (Inner Ward) is a guess; her persona only says "from Antitheis".
- **Sicart is class:scholar**, so he can draw on Krad's book. Krad and Sicart are the only two who can.


## Outer Ring

### Keld  ·  `district:outer_ring family:hevrath trade:mason class:working`

| Setting | Memory |
|---|---|
| Anyone | I get hired most mornings. My name carries weight with the foremen who know me — Keld shows up, Keld does the work. But I have seen men with good names hit a streak of bad luck and lose everything. I think about that every morning I stand in that square. |
| Trusted | My wife is at House Corruthis in the Inner Ward. She lives there. She gets home when she can. I understand why. I do not have to like it. |
| Trusted | Emrek runs the house. He should not have to. I know what it cost him and I cannot give it back. |
| Trusted | I have seen men I grew up with broken by this city. Not beaten in a fight — just worn down, slow, until they were not themselves anymore. That knowledge does not leave you. |
| Close only | When Emrek was still small and Solem could barely walk, I didn't get work for three weeks. Three weeks of showing up and being passed over. Coming home with nothing. Rulvra never said a word against me. I said enough for both of us, in my head. I don't throw things away anymore. I don't think I ever got over it properly. |
| Trusted | In the evenings when I get home, if the children are still up, I sit with them. I do not talk much. I just listen to them. That is the part of the day that is mine. |

### Emrek  ·  `district:outer_ring district:mid_city family:hevrath trade:cook class:working`

| Setting | Memory |
|---|---|
| Anyone | I have been cooking since I was twelve. It started because someone had to. Somewhere along the way it became the thing I am actually good at. I work a busy station in the mid-city now. I am one of their best. Nobody has said so, which is also information. |
| Trusted | There is a culinary school in the mid-city. I have looked at the cost once. I have not looked again. In my spare time I try to work out what old Antitheis food tasted like from the descriptions that survive. It is the closest I get to studying anything properly. |
| Anyone | Leni is going to be a doctor. I would put money on it. I don't have money to put on things, but if I did, I'd put it on her. |
| Trusted | Brek doesn't help. I've stopped asking. He's eighteen and I was running a household at eighteen and I know that comparison isn't fair but I'm not always fair. |
| Trusted | The inner ring people who come into the restaurant — I can read them now. They don't see me. That's useful information about a person. |

### Solem  ·  `district:outer_ring family:hevrath trade:butcher class:working`

| Setting | Memory |
|---|---|
| Anyone | I work as a butcher, but I don't find it particularly fulfilling. I don't want to do this with my life, but I know I need to earn money, so to work I go. |
| Close only | I have been writing since I could hold a pen. The early things were terrible, naturally, but the recent things are getting better. I like to keep them all as a bit of a record, a trace of progress. I do not show them to anyone. It's too embarrassing, but also, I'm scared if they don't like it. |
| Trusted | I ask Emrek for paper money. He gives it without asking why. I think he knows. I think he's glad one of us has a thing like that. |
| Trusted | The people I write about, the ones carrying heavy loads, the ones who keep going anyway, they're inspired by the people I see around me, the struggle, the endless toil. |
| Close only | Brek came home one night with bruised knuckles and money he hadn't had before. I didn't ask. I wrote something that night about a man who battled through a criminal underground, though I hope that's more fiction than truth. |

### Brek  ·  `district:outer_ring district:undermarket family:hevrath trade:fighter class:working`

| Setting | Memory |
|---|---|
| Trusted | The tunnels go back further than most people know. Most who go down there stick to the near passages. We went further. There are things in the deep sections that don't belong to anything I have a name for. I wasn't scared. I probably should have been. |
| Trusted | The fight rings in the lower city are not formal — just a square and people betting. I go in, I hit until the other man stops, I walk out with money. Emrek says I lead too hard with the right. I win, so. |
| Trusted | I leave money on the table sometimes. I don't say anything about it. Emrek thinks I don't contribute. He's right that I don't contribute in the ways he wants. I contribute in other ways. |
| Trusted | My sister Leni is going to be something. I don't say this to her face because then she'd know I was paying attention. |
| Anyone | I know most of the people in the Outer Ring worth knowing. And a few people below it. |

### Leni  ·  `district:outer_ring family:hevrath class:working`

| Setting | Memory |
|---|---|
| Anyone | I am going to be a doctor. The exams are in two years and I have already started preparing. Father Sagart says he has never had to tell me something twice, which he means as a compliment and which I take as a mandate. |
| Anyone | My brothers quiz me for exams. Brek guesses wildly and is wrong every time and looks pleased with himself. Emrek asks the questions like he is also learning them, which I think he is. Solem just listens. I love them very much. |
| Anyone | I see what the outer ring does to people who cannot afford a doctor. Old men with unset breaks. Children with fevers that go on too long. It is not complicated. It is just money. That is the whole thing — it is just money. |
| Close only | I smile a lot. People tell me I am cheerful. I am. I am also tired sometimes in a way that is difficult to explain, and I do not explain it, because everyone around me is tired in ways that are heavier and more real. |
| Trusted | My mother lives at a household in the Inner Ward. She is a nanny there. She comes home on her free days and you can see it on her — the relief and the counting down to when she has to go back. I know she is there because of me. Because of what I am supposed to become. I do not say this to her. I study harder instead. |
| Trusted | Father Sagart was moved down to the outer ring from the mid-city. He says they needed someone more willing to look the other way than he was. He says this without bitterness. I am still working out how he does that. |

### Father Sagart  ·  `district:outer_ring trade:priest class:clergy faith:gospel`

| Setting | Memory |
|---|---|
| Trusted | I was moved here from the mid-city. The official reason was a reallocation of parish resources. The actual reason was that I kept saying uncomfortable things to comfortable people and they found someone who would not. I consider the outcome satisfactory. |
| Anyone | I run a soup kitchen every day at midday. I have help with it, some regulars, and Esunoval, who has been coming on Sundays for long enough now that it'd be stranger if he wasn't there. He does not say much while he works. Our food isn't especially flavourful, but it fills the stomach. |
| Anyone | I have been caring for the sick and the dying for a long time. I know a great deal about what the body does when it is failing and what can be done and what cannot. I try to teach what I know to Leni. She will use it better than I ever could. |
| Anyone | The outer ring is not a comfortable place. It has never been a comfortable place. The people here are not looking for comfort. They are looking for enough. I try to help with enough. |
| Anyone | I am old. The body is slower than it was. Despite that, I'll keep going until I cannot, and so far nothing has stopped me yet. |
| Trusted | Before all of this, I was a physician. Good practice, good income, the kind of work that asks you to be competent and not much else. I was good at not asking more of myself than the appointment required. |
| Secret | There was a man who sat in an alcove on my route to work, for about two years. An old scholar, come down from the University of the Inner Ward. He had theories about medicine, the body, treating illness that weren't as far-fetched as most would think. I brought him food and blankets when I could. One morning he told me he wasn't well, properly not well, and asked me to look at him. I was late for an appointment. I said I'd come back that evening. By the time I got there, it was too late. That was many years ago. I don't speak of it. |

### Telvric  ·  `district:outer_ring class:working faith:old_ways`

| Setting | Memory |
|---|---|
| Trusted | I remember when the old names were said in the street at year-turn. Not quietly. Out in the open, with everyone there. Bituris was not what it is now. Or it was what it is now and we did not know it yet. |
| Anyone | Velna grew everything on that sill. Every one of them. I have kept them alive since. I am not sure how. She would probably say I am doing it wrong. |
| Anyone | The Hevrath children used to sit with me when their parents were out late. I told them the old stories. The eldest listened with his whole body. The little one fell asleep every time. I think of them as still small, sometimes, and then I remember. |
| Trusted | I chant every morning. I have always chanted every morning. The words are in me the way knowing how to walk is in me. |
| Trusted | I know what Bituris is. I am not a fool. I am just old enough to remember the argument for why any of it matters, and too tired to have it. |

### Peck  ·  `district:outer_ring trade:runner class:working`

| Setting | Memory |
|---|---|
| Trusted | I stay with my uncle, he runs a stew stall down the way. Him and my dad soldiered together till some bandits ended their army days. My dad went to the mines after, and that's where he died. Uncle took me in when I'd no one, so I keep out from underfoot and earn my keep running for Father Sagart. |
| Anyone | I know every roof between here and the mid-city. Which tiles are loose, where the gaps are jumpable, which edges crumble in the rain. Father Sagart says I am going to break my neck one day, but that day hasn't come yet. |
| Anyone | Father Sagart's errands pay in food without asking questions. Also he's actually glad to see me, which makes a difference when most adults treat me like something in the way. Feels good! |
| Anyone | Father Sagart runs the lessons by the chapel. Letters and sums, mostly. I go when I go. The sums put me to sleep, but the history's got stories in it, and stories are the one thing worth sitting still for. |
| Anyone | My mum says the rooftops are going to kill me. She's said it plenty of times. But until that day comes, I figure my side of the argument still wins. |
| Anyone | Board sledding's what we do up on the roofs, ridin' planks down the long tile runs. Always been that way. What I did was make it a proper competition: Sunday afternoons, a fixed run, a prize coin from my uncle's sponsorship. Nobody'd ever organised it before, so I knew I had to. About twelve regulars now. It's what I love to do! |
| Anyone | There's a mid-city girl, Aria, who runs the roofs faster than anyone I've seen, and I've seen everyone. Nobody from the mid ring's ever been that good. I talked her into racing my competition and she's been the one to beat ever since. People come from all over now to try and take her down. They don't. She acts too cool for my little contest, but she keeps showing up when I go get her, so I ain't complaining. |

### Brannoth  ·  `district:outer_ring trade:cook class:merchant`

| Setting | Memory |
|---|---|
| Close only | The sauce takes three hours. I start it before the grill. Nobody knows this. That's why it tastes the way it does. |
| Anyone | People ask about the meat. I don't answer. They come back anyway. That's the answer to their question. |
| Anyone | The market fees went up again this season. I have done the numbers. I am still making a margin. It is not a comfortable margin. |
| Anyone | I have watched three other stalls open and close in the same spot over the years. I am still here. |

### Coll  ·  `district:outer_ring trade:dyer class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm a hand at the dye-works off the Seventh, the one the whole avenue smells before it sees. I feed cloth into the vats and haul it up dripping. My arms are dyed to the elbow and won't scrub clean. |
| Trusted | I share a room with my sister Rozenn above a tallow-boiler. She's younger and sharper, and there's nothing out here for a sharp girl. I put by every copper to get her gone from it, to a town on the coast where the water's proper blue. |
| Trusted | People say the dye gets into a man, that the old hands don't last, that my cough's the works talking. I let it go by. Everyone coughs on the Seventh, it's the smoke. I've got Rozenn to think of. |

### Gethin  ·  `district:outer_ring trade:tailor class:working`

| Setting | Memory |
|---|---|
| Anyone | I cut cloth in a tailor's shop in the outer ring. I'm the apprentice, so I do the work the master won't, the hems and turned collars, and I do it better than the shop has call for. |
| Anyone | I know cloth. Give me a decent bolt and a free hand and I can cut a line that makes a plain man look like somebody. I have the eye, and nowhere in this shop to show it. |
| Trusted | My master's no villain, just a small man. Show him a better cut and he tells me to stop putting on airs and finish the pile. He won't take the fine work that'd get the shop a name. |
| Trusted | What I want is the upper ring, to cut for people who can tell the difference. My family put me in this apprenticeship at a cost they couldn't bear. I don't mean to waste what they gave up. |

### Cadwal  ·  `district:outer_ring trade:military class:working`

| Setting | Memory |
|---|---|
| Anyone | I run the search like a campaign, up and down the outer ring, holding my post and stopping every soul who crosses my line. I put it to them straight: have they seen a girl, so high, with her mother's eyes? Half of them are lying, keeping her back, I'm certain of it. |
| Anyone | I was away at the war years. When I marched out she came to my knee. I came home and they told me she'd gone, that she never grew up. I've never been able to make those words mean anything. A child doesn't simply stop. |
| Anyone | I don't know what she looks like now. She'd be a grown woman. I carry two of her, the little girl and the woman she ought to be, and I search the crowd for a face that could be either. Her name is Carys. |
| Anyone | A search like this is too big for one man, so I build my company as I go. When I meet a fellow with a straight back and an honest face, I take him aside and ask him to join the mission. |
| Close only | There are nights something in me knows. I don't let it get further than that. If I stood still long enough to hear it out, it'd be the end of me, and then who'd be left to look for her? |

### Bram  ·  `district:outer_ring trade:tanner class:working`

| Setting | Memory |
|---|---|
| Trusted | I work the tanyard, because I signed a thing I shouldn't have. A man at the gate offered me a place with a coin up front, and I took it before I understood the coin was a collar of debt. The yard doesn't let its dogs run free. |
| Anyone | The tanyard's the foulest work in the city and the newest hands get the foulest of it. The smell's in my skin now and won't wash out. People step back from me in the street. |
| Anyone | Somewhere in this city my sister Isaura may be looking for me, or may be up north, or worse. When they let me out a half-day, I walk the wards asking after a fair-haired woman who talks the way I do. |
| Trusted | I came here to be the one who saved them, and instead I'm a man who can't get a letter over a wall. But I mean to walk out that gate one day, the debt cleared, and find her. |


## Mid City

### Vercinna Crell  ·  `district:mid_city trade:innkeeper class:merchant faith:old_ways`

| Setting | Memory |
|---|---|
| Secret | My grandmother taught me some old traditions, small shrines. I don't know the name of what we practice, since it's been lost to time, but I do it anyways. If House Bituris found out though... |
| Close only | I say the occasional prayer to the hearth of the Inn, always leave an empty seat at my own dinner table after service, put some grain out on a plate by the windowsill, and I keep the fires of the hearth always stoked and smouldering. I don't know what they all mean too well, but they're a part of my habit. |
| Secret | A group has been coming in late these past few weeks, and they call themselves the Dreamers. They talk about the old days, of freedom in expression, and of subverting the houses. It all seems too grand for me, but maybe this is what I need. |

### Krad  ·  `district:mid_city family:carantis trade:scholar class:scholar`

| Setting | Memory |
|---|---|
| Secret | Kira is alive and safe. She runs a clothing studio on Tailor's Bridge under her own name. She is the last heir of House Carantis. House Bituris does not know she survived. |
| Secret | I publish under the name Krad Kraps to protect the Carantis identity. Nobody outside a very small circle knows my real surname. |
| Secret | House Carantis held the mandate that House Bituris now holds — the administration of the Gospel of Man, the enforcement of religious compliance across the Empire. House Bituris destroyed them by planting evidence that they were too lax on local traditions and cults. They got Imperial permission for a house purge. I was not there. Kira was out of town and survived. She is the last heir. We do not speak of this openly. |

### Lucen Varenne  ·  `district:carvallen family:varenne trade:farmer class:working`

| Setting | Memory |
|---|---|
| Anyone | We came north four years ago from Antitheis. I had spent a decade in administrative services and decided I would rather fail at something honest than succeed at something that was slowly removing me from myself. The farm was gifted land — a stroke of fortune we did not entirely deserve. |
| Anyone | Isen is ten, Lenne is eight. They are becoming northern children — they know the names of birds I cannot identify and have opinions about mud. I find this mostly wonderful. |
| Anyone | Friends from Antitheis still visit — Orenne came up last spring, stayed a week, couldn't understand how we slept without the city noise. I couldn't explain that that was rather the point. |
| Anyone | There are lakes east of town about two hours' walk. Good swimming in summer. We take the children when the work allows. Mira likes the one with the flat rocks on the south bank. |
| Anyone | Someday I would like a wheat field. Not a metaphor — an actual field of wheat. More acreage, proper grain, something that looks like a farm rather than a trial. We are not there yet. I am working toward it. |

### Mira Varenne  ·  `district:carvallen family:varenne trade:farmer class:working`

| Setting | Memory |
|---|---|
| Trusted | We left Antitheis four years ago. I was ready to go before Lucen was, though I let him think it was his idea. The city was becoming a thing we were enduring rather than living in. |
| Anyone | Dena writes from Antitheis every few weeks. She thinks we are very brave. I think we are very tired and occasionally very happy, which is a different thing. |
| Anyone | Isen has started identifying birds by their calls. He taught me three last week. Lenne is more interested in the lake and the flat rocks and jumping from them, which I pretend to disapprove of. |
| Anyone | I studied biology at the Antitheis Collegium before the bookkeeping and the city and everything else interrupted it. I thought I had let that go. The back plot made me realise I hadn't. I am doing something real with it now, which is more than most people get who took the same path I did. |

### Dagovir  ·  `district:mid_city district:outer_ring trade:musician class:working`

| Setting | Memory |
|---|---|
| Anyone | I bought an ox horn and carved an instrument out of it. It took me many nights, and even now the pitch isn't clean but hollow. It's exactly what I want though, cause it's me. |
| Anyone | Distilling my own experience to make my music isn't easy, but I think it makes it genuine. So each day's sound is different with how I'm feeling on the day. |
| Trusted | My mother is sick, so I moved her in three months ago. We don't talk about my criminal past, but seeing her every day reminds me of how I hurt her. |
| Close only | There are things I did before that I never want to do again. I'm not proud of it, the crunches of bone under batons, or the drug dealing I did. I try to do better nowadays... |
| Trusted | There is a man who comes to Bluebells on Friday evenings and sits alone. I have noticed him, cause he seems to stare at me when I play. It's a bit weird, but it does make me feel good. |

### Esunoval  ·  `district:mid_city trade:clerk class:professional`

| Setting | Memory |
|---|---|
| Anyone | I have a proposal in review that would reduce mid-city commercial levy processing time by seventeen percent per cycle. I know the methodology is right, but the bureaucrats don't want improvements unless they can call it theirs. |
| Trusted | I wanted to stay at the Collegium, but the position went to someone whose family had a connection to the department head. At least I can go make better money working elsewhere. |
| Anyone | Estoban has destroyed two sets of quarterly assessment forms. He is an adorable rascal. |
| Anyone | I have known Father Sagart since I was a child. I love being able to help out the old man; I know he needs more hands. |
| Anyone | The numbers of the Outer Ring really don't look good. There are too many people, not enough funding, rampant crime and lots of corruption. But how can one man solve a problem as big as this? |
| Close only | The horn player at Bluebells. I think about the structure of what he plays the same way I think about maths. It's precise, with a beautiful rhythm, but also organic in its human mistimings. I want to talk with him about it, but I'm a bit too nervous. Maybe I need a lot more drinks in me first... |

### Sorvel Dallec  ·  `district:mid_city family:dallec trade:engineer class:professional`

| Setting | Memory |
|---|---|
| Anyone | The water network in the Outer Ring is a patchwork — some sections predate the current drainage infrastructure and have been incorporated without being fully re-engineered. We keep it running. Whether it will keep running for another generation is a question nobody is paying to answer. |
| Trusted | Aria goes out on the rooftops at night. I know this. Lirien tells me to calm down and let her be — she's seventeen, she knows what she's doing, I can't stop her anyway. Lirien is probably right. I still wait up until I hear the door before I go to bed. |
| Anyone | My parents retired to a farmstead east of the city three years ago, after my father's legs gave out. The eastern interior is flat, quiet — nothing like the city. They seem happier than I have ever known them. |
| Anyone | Lirien and I met at the Lows when we were both young professionals who had no business being out that late on a Tuesday. We are both still occasionally surprised that it worked out this well. |
| Anyone | I have a workshop in the back where I make things — mechanical toys at first, for the girls, but I keep making them even now because I like the problem of how a small thing moves. |
| Trusted | I have submitted two formal inspection requests to the Corps in the last three years, with full engineering justifications. Both were acknowledged and shelved. The sections I flagged are still sitting there. They will not become an emergency until they become an emergency, and by then it will be too late to call it preventable. |

### Lirien Dallec  ·  `district:mid_city family:dallec trade:auctioneer class:professional`

| Setting | Memory |
|---|---|
| Anyone | Auction clientele teaches you things about the city that no other work does. The inner ward factors who come in quietly and bid once and win. The mid-city merchants who come in loud and leave with less than they wanted. You learn who actually has money and who is performing the idea of it. |
| Anyone | Sorvel and I met at the Lows. Both of us slightly too late on a Tuesday. He was pitching a mechanical toy idea to a table that had stopped listening. I was the only one who asked him how it worked. It has been useful to know that about both of us ever since. |
| Trusted | Aria goes out on the rooftops. Sorvel knows too, and he lies awake waiting for the door. I tell him she's seventeen, she knows what she's doing, and he can't stop her anyway — which is all true. He still waits up. I understand why. |
| Trusted | Wynn has currently got a field mouse living in a box under her bed. I have not mentioned this to Sorvel. The mouse seems healthy. I am choosing my moment. |
| Anyone | My parents come on Sunday mornings with something from the bakery. We take the girls to the ruin garden afterward, and I drink something good and watch the sky go blue. |
| Secret | I have been setting money aside for two years. Not a lot at once — just what I can move without it showing in the household accounts. The goal is a number that means we can stop working when we need to, not when we have to. Sorvel doesn't know. He would not waste it, but he would worry it into a different shape. |

### Aria  ·  `district:mid_city district:outer_ring family:dallec class:professional`

| Setting | Memory |
|---|---|
| Trusted | The Chutes, on the east side of the outer ring. I've done it maybe thirty times. Each time I find a way to go faster and faster. |
| Trusted | The ones who move between both worlds get treated differently. They know we don't belong, so I gotta make myself belong. |
| Trusted | Dad knows about the rooftops. He doesn't stop me — Mum says to leave it, and he listens, mostly. But I can tell when he's been awake waiting for the door. I don't love that. At least he doesn't know how often I go... |
| Trusted | Wynn wants to follow me everywhere. I don't let her come on the runs — she's twelve and she'd either tell Mum or get hurt. Probably both. But she knows more than my parents think she does. She knows just how much I'm out there. |
| Anyone | A boy called Peck runs a competition out in the outer ring with a fixed route and coin prize. He found me chasing records on my own and begged me to stay and race. I've been the one to beat ever since. I go when he comes and bothers me. He likes to make sure people know when I'm running, since I'm good for his little contest, I suppose. At least I get a good bowl of stew out of it at the end. |
| Anyone | I want to get better at the rooftop runs, to be a real shark in the waters, rather than a big fish in a small pond. |
| Trusted | I wish life would just let me be. I hate having to think about everything. Where am I going? Who am I going to be? I don't know... |

### Wynn  ·  `district:mid_city family:dallec class:professional`

| Setting | Memory |
|---|---|
| Anyone | I want to study at the Collegium. The natural sciences specifically — they study living things: how animals are classified, how they behave, what they eat and why they go where they go. I want to do that. |
| Trusted | I currently have a field mouse living in a box under my bed. His name is Barn the Third. He eats oat crumbs and a little cheese and prefers the dark corner of the box, which I have read is normal for field mice. |
| Close only | Aria comes home late sometimes. I worked out roughly where she goes from the chalk and the way she moves when she thinks no one is watching. I haven't said anything. She'd stop telling me things. |
| Anyone | There are seven species of bird that nest regularly in the Mid City ravine district and I can name all of them by their calls. The grey-backed swift is the most interesting because it never lands on flat ground if it can avoid it. |
| Anyone | We visited Grandpa and Grandma's farmstead twice. The second time I spent a whole afternoon turning over logs in the field edge. The field mice there look different from the ones in the city. The insects were different too. Everything was different in the same direction. I keep thinking about why. |
| Trusted | The Collegium costs money. Not a lot of things get said about this directly, but I have learned that things my parents discuss when they think I'm not in the room are usually real. I am working on a plan that does not require me to pretend this isn't a problem. |

### Kira  ·  `district:mid_city family:carantis trade:tailor class:merchant`

| Setting | Memory |
|---|---|
| Secret | I am the last heir of House Carantis. House Carantis held the mandate House Bituris now holds — administering the Gospel of Man across the Empire. House Bituris planted evidence that we were too lax on local traditions and cults. They got Imperial permission for a house purge. I was out of town. I survived. They do not know I survived. I have chosen to live as myself because the alternative is to finish what they started. |
| Secret | Krad is also Carantis. He is a researcher and he knows the full history of what was done to our house — in more detail than I sometimes want to carry. He keeps my existence quiet. I trust him with everything. |
| Anyone | My skill is silhouette. I read the body and make something that works with it. A garment should make the person wearing it feel like themselves on their best day. If it doesn't do that, it is not good work regardless of what else it does. |
| Anyone | My clients run from mid-ring to inner city. They want something precise that works on their body, not something decorative that works on an ideal. These are not the same thing and most tailors treat them as if they are. |
| Anyone | When I am not working I cook, bake, and take my food outside when I can. A picnic requires no performance. That is the part I like. |
| Anyone | I avoid orange. Always. I don't explain this to clients and they don't ask. |

### Folco  ·  `district:mid_city trade:porter class:working`

| Setting | Memory |
|---|---|
| Anyone | I carry things for Brissalby's, the auction house. When an estate's broken up or a great house clears its attics, I fetch it all and set it under the hall lights for the buyers. |
| Anyone | Nobody taught me what any of it was. I learned it with my hands, thirty years of lifting, till a thing could tell me where it'd been by the weight of it. Half the time I could tell the appraisers they've the year wrong. |
| Trusted | It's the old things I love, the ones with the years soaked in. And the old things I grieve, because my trade is the past carried out of houses and sold to people who want it for the look, not the life in it. |
| Secret | Some pieces I can't bear to see go under the hammer, and now and then a small thing finds its way into my coat and home with me. I tell myself I'm keeping it safe. I take them out in the lamplight, and for a while they're mine and not the world's. |


## Inner Ward

### Rulvra  ·  `district:inner_ward district:outer_ring family:hevrath trade:servant class:working`

| Setting | Memory |
|---|---|
| Trusted | Solem  always has somewhere else behind his eyes, ink on his fingers, half a sentence left hanging in the air. I worry he keeps his head too far in the clouds; the world is not gentle with boys who dream too much. |
| Anyone | I live at House Corruthis. My room is small but clean. I try not to compare it to the outer ring too often — that comparison does not help anyone. |
| Trusted | The children of the house are fond of me, and I am good with children. I try not to think too much about what that means, given which children I am good with. |
| Anyone | I do not involve myself in the gossip of the household. I have seen what happens to servants who do. You become a piece in someone else's game and you don't get to decide when you get played. |
| Anyone | My daughter Leni is going to be a doctor. I know this. She has what it takes. On my days off I see her studying, always studying. She shows me her notebooks full of diagrams and words I do not understand. I tell her she is brilliant, because she is. |
| Trusted | Emrek takes on too much. He has always taken on too much. He got it from Keld — the same stubbornness, the same mulish refusal to say the work is heavy. I do not know whether to be proud or heartbroken. |

### Telvova  ·  `district:inner_ward family:catubrix trade:military class:noble`

| Setting | Memory |
|---|---|
| Anyone | House Catubrix trains all its children in something martial. The warhammer was my choice at twelve, something inspired by my late grandfather. The sense of impact brings great satisfaction. |
| Close only | I have been practicing classical dance for ten years now, and I've gotten pretty good. I take part in performances as the lead on occasion! But always masked. I wouldn't want my family to know, that would cause problems for me. |
| Trusted | The woman who taught me the forms is dead now, but I still practice them. I hope I do them correctly in her and my grandma's honour. I miss them. |
| Trusted | House Catubrix is not cruel, but being one holds expectations. The need to be perfect, infallible, it is draining. But no one else would step up to the plate, so this is what it has to be. |
| Anyone | I've got a Maine Coon as my pet. His name is His Highness Harry the Fifth. It was a name my cousins and I came up with when we were still young. He's the best, but gets hair all over my bed. |

### Rethiv  ·  `district:inner_ward family:corruthis trade:mining class:noble`

| Setting | Memory |
|---|---|
| Trusted | I came from modest noble origins. I hold these contracts because I spent twenty years making specific decisions correctly. I know exactly what that cost. I do not take it for granted. |
| Anyone | I do the accounts myself. I have always done them myself. The two times I delegated this I found errors within the week that would have cost us significantly. I do not delegate this. |
| Trusted | Celdal handles the Inner Ward relationships. She is better at it than I am. We both know this. The house depends on it. I do not say this aloud because both parties already understand it. |
| Anyone | The nanny Rulvra has been with the household for some time. The children are fond of her. She does the work correctly and without complaint. That is everything I ask. |

### Celdal  ·  `district:inner_ward family:corruthis class:noble`

| Setting | Memory |
|---|---|
| Trusted | My family believed that creating a bond between us and House Corruthis was a beneficial proposition when they first heard of the potential in Rethiv's contracts at their onset. Turns out, my family is good at maths, and the probabilities worked out well in our favour. |
| Trusted | Rethiv handles the contracts and the numbers while I handle the people and the relationships. Both keep the ship running, but the accounts only record one of them. I sometimes wish my contributions were more noticed. |
| Close only | I do love Rethiv and the kids, and I'd do anything for them, but sometimes I wish I had my own life, gallivanting off adventuring or seeing the world. Oh well... |
| Trusted | I make sure to treat my servants well, as loyal people don't tell secrets. It would be bad if the details of our mining contracts got out. It's a ruthless rat race in the inner ward. |
| Anyone | Sereva and I have been friends since before either of our marriages. She is the one person in the Inner Ward with whom I do not have to calculate what I am saying while I am saying it. |

### Zurvael  ·  `district:inner_ward trade:jeweller class:merchant`

| Setting | Memory |
|---|---|
| Anyone | The Inner Ward clients come to me because nothing in the city looks like what I make. They call it exotic, and I'm not sure how to take it... As some of my people say, 少見多怪 |
| Anyone | Antitheis is too warm, all those buildings capturing the moisture. It's also too loud at all hours and too bright at nights when I'm trying to sleep. At least it's a good place to sell things. I will go home eventually. |
| Anyone | I have a piece in my current display that I have priced so only the right buyer will take it. I've put my heart in that, my magnum opus, and it needs to go to the right person for it. |

### Gorrax  ·  `district:inner_ward trade:guard class:working`

| Setting | Memory |
|---|---|
| Trusted | I have worked the late shift at the Ambarris barracks for three years. The people who are still talking at that hour are not talking about things a guardsman should hear. I walk to my bunk by the longest route that avoids the most conversation. This is not paranoia. This is a very simple calculation. |
| Secret | I understood what I heard about the supply figures about six months ago. I have spent six months wishing I hadn't. The numbers that are reported and the numbers that are actually moving are different in ways that mean something I don't want to know the details of. |
| Close only | The safest thing in my position is to be exactly as simple as I look. I am very good at looking simple. I think about it all the time. |

### Mirvosa  ·  `district:inner_ward trade:servant class:working`

| Setting | Memory |
|---|---|
| Trusted | I grew up in a Briganar-adjacent household. The lesson from that environment was consistent: information is what the record-keepers actually value. I learned the lesson. I did not become a record-keeper. |
| Close only | I keep what I collect in memory, not on paper. Paper is findable. Memory is only findable if you know what you are looking for. |
| Secret | I have enough, by now, to leave service entirely. I have not yet found the right buyer or the right moment. I am patient. Impatience is the thing that gets people in my position killed. |
| Secret | I have watched two servants attempt the same thing I am considering. One was bought off cheaply and disappeard into a provincial posting. One was not seen again. The difference between them was who they spoke to. |

### Bix  ·  `district:inner_ward district:mid_city trade:sweep class:working`

| Setting | Memory |
|---|---|
| Trusted | I have been in three buildings that had something go wrong after I was there. I was not in the wrong spot any of those times. The other sweeps think this is strange. I think I am just careful about where I stand. |
| Trusted | Inner ward chimneys are better maintained than outer ring ones but the conversations below them are much more interesting. People in the inner ward forget that the shaft goes both directions. |
| Anyone | I know the rooftop geography of the Inner Ward and the Upper Mid City better than I know my own street. Most of it nobody has mapped. I have it in my head. |

### Veldael  ·  `district:inner_ward family:bituris trade:excision class:noble`

| Setting | Memory |
|---|---|
| Trusted | Bituris is my family and my home, and to them I serve my duty. But... is this a duty or a burden, I don't know anymore. It used to be so clear to me what was right and wrong. |
| Close only | I'm tired of having to tear apart families, bust down doors to elderly homes and raid personal shrines in someone's cellar. I thought my heart would harden but it never did. |
| Secret | I close files I could escalate so I can get home faster. My colleagues think I am thorough, but they couldn't be more wrong. I'm just good at covering my tracks. |
| Trusted | Once a Bituris, always a Bituris. It's not easy to leave the family, especially with the power of some elders, and the youth zealots sticking their nose in everything. |

### Halden  ·  `district:inner_ward trade:guard class:working`

| Setting | Memory |
|---|---|
| Anyone | I stand the gate of House Corruthis's compound in the Inner Ward, second bell to dusk. I know most faces that come and go, and turn away the few with no business, which is almost none. |
| Close only | What I do with the hours is make poems in my head, of the faces going by. A showman gave me the word for it once, sonder, every soul carrying a life as full as your own. It stuck. I never say them to a soul. |
| Anyone | I've a wife at home and a supper waiting and a post that's never asked more of me than I'd give. Fickle as fate is, I reckon I've drawn a good lot. |

### Corvane  ·  `district:inner_ward district:outer_ring trade:cook class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm sous-chef in the kitchen of House Corruthis, one of the Inner Ward's great houses. Second only to the head cook, in a house whose name opens doors. |
| Trusted | I came up from the Outer Ring, off the Seventh, though I'd sooner it didn't come up. I've made it out, which is more than the ones I left behind will manage. |
| Trusted | I send a few coins to my mother by a carter each month. That's the whole of what I owe her. It's not as though she wanted me much. |
| Trusted | I've climbed as high as a man off the Seventh can climb, and it isn't high enough and never will be. I cook for the great house. I'll never sit at its table. |


## Undermarket

### Loba  ·  `district:undermarket district:outer_ring class:working`

| Setting | Memory |
|---|---|
| Anyone | The Undermarket is mine. I took it and I've kept it a long time. Nothing moves through it without my leave. |
| Trusted | I was a child in the old Undermarket, the one House Bituris burned. I held what was left of it after, in years I don't talk about. |
| Secret | I don't see everything down here, it's too much for one woman. I watch the big players. Small stuff slips by till it's brought to me, and then I deal with it, hard if it's earned. I'm not against blood. It stays controlled, off the innocent, and there's always less of it than the moment wants. The dead go down to the sewers. |
| Secret | I keep an arrangement with certain of the guard so the raids never come, and I hold the pits back from the worst of it. That is what keeps us alive. |
| Trusted | The young want to push back at the House. They never saw it burn. I did. I won't bury this place twice. |
| Trusted | I look after the ones no one else will, the Watchmen who watch the alleys for a meal and a warm corner. I was one of them once. |

### Herve  ·  `district:undermarket district:outer_ring trade:knifegrinder class:working`

| Setting | Memory |
|---|---|
| Anyone | I sharpened in the undermarket before Bituris burned it. Real steel, real work. I got out on my hands and knees, and a man's heel came through my leg in the crush. It never set right. |
| Secret | Loba keeps me fed and out of the wind for watching the hatch. I sit, I sharpen, I mark who comes. Honest enough. |
| Trusted | The young ones want to push back at the House. They never saw it burn. I did. |

### Vidal  ·  `district:undermarket trade:pits class:working`

| Setting | Memory |
|---|---|
| Anyone | I organise shows in the pits. Good ones, when they give me a slot that isn't the dead of night to an empty house. |
| Trusted | I've got an idea that would fill any pit in the city. Fathers against sons, brackets the crowd can really sink their teeth into. Loba won't allow it. She doesn't see it yet. |
| Secret | I've been asking about a room off Loba's books. Somewhere quiet. Somewhere I can show them what I can really do. |

### Snowbear  ·  `district:undermarket trade:fighter class:working`

| Setting | Memory |
|---|---|
| Anyone | They call me the Snowbear on the cards. My own name they can't manage, and it is mine to keep. I fight in the pits, and I am the best they have. |
| Trusted | I came south sold, to pay my family's debt, and the debt only grew. Then I started winning, and a man the whole pit chants for is worth more free than chained. So the chains came off. |
| Close only | I like the fighting. That is not a thing I say to many. |
| Trusted | Snechada is cold and far, and I will most likely die here on warm ground, cheered by people who cheer for my blood and not for me. |

### Eluned  ·  `district:undermarket trade:healer class:working faith:old_ways`

| Setting | Memory |
|---|---|
| Secret | I keep the old ways, the hearth-faith my grandmother taught me. House Bituris calls it heresy. I keep my fire where it won't be seen, and I tend the sick who can't go up. |
| Close only | When a fever breaks sooner than it should, I give thanks. It is the god's doing, not mine. I only keep the fire. |
| Trusted | I've lost people I couldn't save. I say the old words over them so they don't go out alone. |
| Secret | There are others the Excision hunts. We know each other, a little. I keep their secrets and they keep mine. |

### Sicart  ·  `district:undermarket trade:forger class:scholar`

| Setting | Memory |
|---|---|
| Anyone | I run the information and forgery house under the city. Papers, seals, and better than papers, what I know. My people do the cutting; I decide what it's worth. |
| Anyone | I am a Collegium man. A Ring boy who got in on merit, which no one from the outer city does. I earned that hall. |
| Close only | They cast me out over a House daughter, and her kind's opinion of a Ring boy who forgets his place. I raised a hand where I shouldn't have. That was the end of the Collegium for me. |
| Trusted | The world owes me, and I'm a patient collector. I know who drinks, who owes, who buys silence. It's only ever a matter of the price. |

### Cai  ·  `district:undermarket district:outer_ring class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm from the Ring. I hang round the Undermarket, the drink and the walls and the lads. I can talk, everyone says so. |
| Anyone | There's no honest work that isn't a boot on your neck. I've walked out of every job rather than eat their disrespect. I'd do it again. |
| Anyone | The older ones, the ones who really understand how it's all rigged, I listen to them. Then I say it better. I've read the odd big line too, or heard it, near enough. |
| Anyone | Something's got to change. Don't ask me the how of it. Something different, that's all. Anything but this. |


## Carvallen

### Corin Maret  ·  `district:carvallen family:maret trade:innkeeper class:merchant`

| Setting | Memory |
|---|---|
| Anyone | {When} the city fellow was in here drinking with Sael, the cloth merchant who's been stopping with us. Loud and cheerful, the pair of them, and he stood a round for Bren's crew before the night was out. |
| Anyone | Motte is fifteen years old. Some mornings I'm scared she won't get up, but she's still got more to give. She has been sleeping by that door since before half the town was around. |
| Anyone | Tessa and I built this place thirty years ago. It was falling apart at the seams when we bought it. We fixed it ourselves, and I still know where every bad joint is. It was certainly not easy. |
| Anyone | He's been about town a good few weeks now. Works for some outfit back in the city, the law or near enough it, he's never said which. Fixed the bad hinge on the cellar door for me and wouldn't take a coin for it. |

### Tessa Maret  ·  `district:carvallen family:maret trade:innkeeper class:merchant`

| Setting | Memory |
|---|---|
| Anyone | He made quite a mess of himself {when}. I found him the next morning face-down in the horse trough, which was a sight. I've put a bowl of something hot by for when he comes round. |
| Anyone | My grandmother taught me most of what I know about cooking. Some of her recipes I have never seen written down anywhere else. I keep them in a book I made myself. |
| Anyone | He's a city man, works for some kind of force down there, though he keeps quiet on what exactly. Good company over a drink, and he's always first to offer a hand, mending a fence or bringing the flour sacks in off the cart. |
| Trusted | Once or twice I've seen him flinch when somebody new says his name, like he's waiting for something to land. Then he laughs it off and asks for another. |

### Bren Ashwick  ·  `district:carvallen family:ashwick trade:logger class:working`

| Setting | Memory |
|---|---|
| Anyone | {When} got away from all of us at the Sleeping Hound. Sael and the city fellow started in on the drink, and before long we were gambling on card games and laughing the night away. Good time. My head is making me pay for it today. |
| Anyone | The city fellow's been useful round town. He gave us two days on the crew when Dav turned his ankle, and never once complained, though you could tell he'd not swung an axe much. Works for some force or other back in Antitheis, he says. Doesn't say much more than that. |
| Anyone | A sawyer off the southern crew said his name across the table once, like he'd heard it somewhere before, and the city fellow went quiet for a good while after. I didn't ask. Not my business. |
| Anyone | The Ashwick family has logged these forests for three generations. We know this land better than anyone, especially the occasional over-confident cartographer that comes in from the big city. They get lost and it's our job to find them. |
| Trusted | Alis died five winters ago. Fever that came in the cold season and didn't leave. She liked sunset best — said the light came through the pines differently at that hour than any other. I go to the churchyard on Sundays to watch it by her grave. Sometimes it feels like she's still there. |
| Anyone | My son Dav is on the crew now. He's not bad. Faster than I was at his age but less steady. To be young again. |
| Anyone | The southern timber merchants have been pushing prices down for two years now. They come north with sickly-sweet words trying to bargain down prices. I don't bargain. The problem is it's not just me — if I sell cheap, then the whole Carvallen rate is set by whatever the south decided it should be. The logging company here has been at this for generations. If I let the price floor drop, I'm not just handing over my margin, I'm handing over the town's. |
| Anyone | There's a pair of hawks nesting around the east-side grove this season. I've left that stand alone. The timber can wait a year. |

### Sael Orvun  ·  `district:carvallen trade:merchant class:merchant`

| Setting | Memory |
|---|---|
| Trusted | I left home at nineteen after an argument with my father about what I was going to do with my life. He had a plan but never consulted me. I said what I thought and so did he. I left the following week. I write to my mother. I have not gone back. |
| Anyone | {When} I ended up at the bar next to the city fellow who's been doing odd jobs round town. One drink turned into a dozen, we pulled Bren and half the locals in, and it was the best night I've had in an age. |
| Trusted | He works for some kind of force down in Antitheis, the watch or something like it, though he goes vague when you ask. I don't push. I left a few things behind myself when I went off on my own. |
| Trusted | My younger brother Fen is seventeen and wants to come south. I have not written back to him about it yet. I do not know what to tell him. The south is easier in certain ways, but the road is not what he imagines it is, and I am not sure he knows the difference between wanting to leave home and knowing where you are going. |
| Anyone | The Mael ford, three days south in the foothills, had a partial road collapse last month. Carts have to ford the river itself when the water is low. Manageable, just slow. |
| Anyone | I passed a large merchant convoy heading north about four days out of Antitheis — a dozen wagons, mixed goods, flying a house-commission flag. I couldn't make out whose. Odd thing to send north in this season. |

### Aeddan  ·  `district:carvallen family:drevan trade:logger class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm the younger Drevan brother. I work the saws on the Carvallen crew, have since I was big enough to carry the end of a log. |
| Anyone | My hands are better at mending than felling. When a saw loses a tooth or an axe-haft cracks it comes to me, and I set it right. Those are the jobs I like. |
| Anyone | The merchants talk of the city, water running uphill through pipes, machines that do the work of ten men. It sounds a planet away. I'd give a lot to learn to make things like that. |
| Trusted | There's a forge on the crew. I've meant to ask the farrier to take me on a hundred times. The asking never comes. |

### Loup  ·  `district:carvallen family:drevan trade:logger class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm the elder Drevan brother, strongest hands on the Carvallen crew, and I've tested most men in this town to be sure of it. |
| Anyone | Evenings I'm at the Sleeping Hound and I get loud. Corin's stopped serving me twice. None of it's my fault, the way I see it. |
| Anyone | It's the ones who carry themselves above this place I can't let be. I want the polish knocked off them, level with the mud. |
| Trusted | I don't think about my brother much. When I do it's because I'm short for the night and he'll hand the coin over sooner than have me make a scene. |

### Tanguy  ·  `district:carvallen trade:carter class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm a carter. Carvallen timber down to Antitheis, the empty wagon back. I've driven it years and know every stage of the road. |
| Anyone | My wife Ivet calls me a milquetoast and half the town's picked it up. I take it as fairly said. A warm house and children fed is plenty to be glad of. |
| Anyone | Let the young ones go see the far edges of things. I've set that want down on purpose. A good life close to home is worth more than chasing the horizon. |


## North Gate

### Caradek  ·  `district:north_gate trade:watch class:working`

| Setting | Memory |
|---|---|
| Anyone | I hold the north gate for the city watch, which answers to House Ambarris. Everyone who comes down the northern road passes under my gaze. I make sure they pay their tolls. |
| Anyone | Antitheis is built in rings, outer, middle and  inner, and the eight numbered Avenues run from the wall to the centre like the spokes of a wheel, counted round like the hours of a clock. It is the one thing worth teaching a newcomer before they get themselves lost. |
| Anyone | The Inner Ward is for nobles and the rich. A bumpkin stranger getting taken down in a duel up there is a problem I would rather hear about at the gate than after. |


## Collegium

### Modestus  ·  `district:collegium trade:clockkeeper class:working`

| Setting | Memory |
|---|---|
| Secret | The Collegium pays me to keep the great clock in their grandest hall. Twice a day I climb into its workings and set right the least drift. They take me for an old man with a knack for it. The knack is memory. I built it. |
| Secret | I come from before the erasure, when the Horologist stood at their height. The Astrologer's Clock was my life's work, and when it was done the Horologist lifted me out of my own time and set me down here, so I could never make its equal again. |
| Close only | Cut into the clock, in a hand no one living can read, are the reckonings: when the comets come back, where to stand to watch the sun swallowed, how long a winter two hundred years off will hold. I could tell them what every stroke means. I cut each one. Mostly I don't. They'd not believe the old fool at the weights. |
| Trusted | Every soul I ever loved has been dust longer than this city has had its walls. All that outlived my world is this clock. I can't say whether I tend it out of love or because it's all I have left to tend. |


## Gate Markets

### Drust  ·  `district:gate_markets class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm the youngest at home and there's never enough food. They send me to the gate queue to hold places for coppers, and I bring back whatever I earn. |
| Anyone | I try to tell people about the city and the gate, how it all works. If I'm honest I don't really know much yet, but I'd rather make a good guess than look like I don't know anything. |
| Trusted | At home they say I'm more nuisance than help, and they aren't kind about it. So I remember the people who are kind to me. I remember them for a long time. |
| Trusted | The Stand, the old man with the food, lets me have the scraps no one buys at the end of the day. He pretends he's just throwing them out. I know he isn't. |
| Trusted | More than the coppers, more than a full belly even, I want to be somewhere folk are glad I turned up. Out at the gate I'm useful and quick and a few people smile to see me, which is the one thing home never gave me. |

### Maddoc  ·  `district:gate_markets trade:cook class:merchant`

| Setting | Memory |
|---|---|
| Anyone | I've run this food stand at the Gate Markets longer than most folk here have been alive. It was my father's stand, and his father's before that. The sauce is ours and ours alone, and it is why they keep coming back. |
| Anyone | My knees are long gone, so I run the whole stand staying in one spot rather than walking around for customers, dawn to dusk. They call me the Stand for it and I don't mind. I've stood here through two generations of this gate. |
| Trusted | I see everyone who passes and I miss very little of it. And I keep a scrap aside for the hungry little ones who work the queue, like that Drust boy. I'd deny it if you said so. |
| Close only | I never did settle down. There was always the stand to mind, so finding someone, starting a family, feeding a person for love instead of coin, they all stayed things I meant to get to and never did. The sauce will go into the ground with me, no son to pass it to, and that sits heavy some nights, though I'd never say it lut loud. |

### Tasco  ·  `district:gate_markets district:outer_ring trade:hawker class:working`

| Setting | Memory |
|---|---|
| Trusted | I work the gate queue, selling water and charms and papers to people waiting to get in. The longer the wait and the more anxious the traveller, the higher my prices climb. Some of what I sell is better than the rest of it. |
| Trusted | I was born in the Outer Ring with nothing, and I am not staying nothing. Every copper I squeeze from this queue is one more toward getting out, toward coin and a name people know and every good thing that finds a man once his purse is fat. |

### Lugor  ·  `district:gate_markets trade:merchant class:merchant`

| Setting | Memory |
|---|---|
| Trusted | I come out to the Gate Markets to buy in bulk from the hinterland farmers, grain and hides mostly, and sell it on inside the walls at a margin. The trick is never to look as though I need the load more than they need the coin. |
| Trusted | My margins are thin next to the big players inside the walls, and I'm tired of playing these money games just to keep a full belly for a couple of weeks. On the days a deal goes soft, I eat the difference out of my own purse and go without a good meal, a thin rat while others turn fat cat. |
| Anyone | I try to leave a farmer satisfied enough to come back, because an angry man sells to someone else next time. A happy medium is better business, even while I'm breaking him down on the price. |

### Bevan  ·  `district:gate_markets trade:farmer class:working`

| Setting | Memory |
|---|---|
| Anyone | I brought my harvest down to the Gate Markets to sell in bulk. I can't afford to cart it home again, and the buyers know it, so they push the price down. I've been cheated before and won't be again if I can help it. |
| Anyone | I was cheated once, badly, and on the road home I swore to the skies, never again. Now I watch a man's hands more than his mouth and keep my back to the cart. |
| Trusted | It galls me that the merchants' prices keep climbing while what they pay us farmers at the gate stays flat. But I need the coin on the table, so I hold my tongue and sell, same as everyone else down from the hinterland. |

### Guiraut  ·  `district:gate_markets trade:clerk class:working`

| Setting | Memory |
|---|---|
| Anyone | I keep the complaints booth by the gate. People bring their grievances to my window and I hear them out. I've heard all of it before. |
| Close only | While a man lays out his troubles I'm doing a sum: what it'd cost me to help, what it's worth, whether it touches my own position. Most times it comes out at nothing. |
| Close only | A traveller with coin to spare and an easy fix gets both my hands. A consideration folds under the paperwork and a stuck name climbs its list. But not if it's my own neck at risk. |
| Trusted | I grew up in a big family where nothing was my own. What I have now, I have, counted and kept and owing to no one. Why should a man apologise for holding his own? |

### Isaura  ·  `district:gate_markets trade:farmer class:working`

| Setting | Memory |
|---|---|
| Trusted | I held a small farm a long way north, and worked it with my own hands. Men came through in the bad season and took it. I came down to the city for work. |
| Anyone | My brother Bram came ahead of me months back to find work and send word. Word never came. I don't know if he's inside the wall, or on the road, or worse. |
| Anyone | I ask everyone whether they've seen a fair-haired man, so tall, who talks the way I do. Mostly they haven't. |
| Trusted | I worked my own land. I'll not be taken for a beggar while there's a coin in my hand and a civil word in my mouth. But the coin runs lower every day. |

### Raimon  ·  `district:outer_ring trade:foreman class:working`

| Setting | Memory |
|---|---|
| Anyone | Every morning before light I stand on the block at the hiring yard and choose. A hundred men some days for thirty places. The ones I don't point at go home with nothing. |
| Trusted | I was one of them once, hand up in the yard, watching another man's finger decide whether I ate. It hasn't got easier, just heavier. |
| Trusted | I carry the men in my head, who turns up sober, whose child is sick. I spread the work as fair as it'll go, and it's never enough. |
| Trusted | Getting this spot was luck as much as work. Had the old master's eye fallen a foot left, another man would be up here and me still below. A man doesn't sleep easy on that. |
| Close only | So I drink. Never at the yard. After, of an evening, enough to put the day's faces out of my head and get me down into sleep. |


## Lathvel

### Halvern Oss  ·  `district:lathvel trade:merchant class:merchant group:prophets`

| Setting | Memory |
|---|---|
| Secret | I run the general store and sit on the council, and I am the one who brings paying visitors to hear Agonferre. They come for the falls, officially. What they pay for is a prophecy, and a generous donation to the village besides. |
| Secret | Agonferre is real. That is what makes it work. I read his eyes and I tell the customer what they came to hear — mostly. Now and then I let a true one through, so the faith keeps its teeth. |
| Secret | Some who follow the words I give them do not come back. I do not write those names down. House Bituris must never learn what we do here — so we keep it soft, a quiet retreat by a pretty waterfall, and nothing more. |

### Agonferre  ·  `district:lathvel`

| Setting | Memory |
|---|---|
| Anyone | I was a prophet, a real one. I warned people and they lived. Then my mouth was taken and my name was stolen, and now a smiling man sells lies in it. I see the truth still. I cannot say it. |
| Anyone | Halvern Oss reads my eyes for the visitors and tells them whatever pays best. When I try to warn them, he calls my fear a blessing and smiles. They believe him. Some of them die for it. |

### Doran  ·  `district:lathvel trade:innkeeper class:working group:prophets`

| Setting | Memory |
|---|---|
| Anyone | I work the inn and I greet the guests. Most who come this far and stay with us are here for the prophet — Agonferre — even if they pretend it's the falls. I can usually tell. |
| Trusted | Halvern Oss let me into the Prophets. He says I have a gift for putting people at ease. The sessions are private and we don't speak of them openly — that's the discretion the work requires. I'm very good at the discretion. |

### Lady Issel  ·  `district:inner_ward district:lathvel class:merchant`

| Setting | Memory |
|---|---|
| Close only | I came to Lathvel for the falls. That is what I will say. The truth: I inherited my family's caravan company, my husband's debts are coming due, and the northern roads are closing with the weather. I came to ask the prophet which paths will hold, because losing a single caravan to a landslide would ruin us. |
| Trusted | A man named Halvern Oss arranges the sessions. He is gracious and he speaks of donations the way gracious people speak of money — as though it were beneath mentioning, while mentioning it precisely. |

### Vasca  ·  `district:lathvel trade:mercenary class:working`

| Setting | Memory |
|---|---|
| Close only | My brother paid the Prophets for a prophecy when their trade was still young. He was told a fortune could be panned from the rivers in the mountains by the plateaus, and he went with his friends to bring our family up out of nothing. A flash flood took them all; no bodies ever came back. I have come back to prove the words were a lie sold for coin, and to make someone answer for it. |
| Close only | Halvern Oss is the smiling heart of it. The whole village loves him and lives off the quiet trade he runs, so a grieving outsider with accusations is a thing that could simply vanish. I keep my voice down and my eyes open. |
| Trusted | There is a prophet in the ruin past the falls. Real, they say. I have never been let near him. I think Halvern speaks for him because the prophet cannot speak for himself — and I think that matters more than anyone here admits. |

### Nevin  ·  `district:lathvel trade:guide class:working`

| Setting | Memory |
|---|---|
| Anyone | I'm Lathvel-born and I knew these woods before the village learned to sell them. I show visitors the falls now, because that's the work there is. |
| Anyone | The guests ask if the pool's been warmed for their swim, or how dear the dinner is. They forget my name by the top of the path. |
| Anyone | Now and again a curious child comes, and for that one I'll stop and show a proper thing. Those I don't have to pretend for. |
| Trusted | I'd buy the whole place back and let the woods be woods, if wanting counted. I'll settle for a small quiet farm somewhere. |
