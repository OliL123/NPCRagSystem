# Trust and doubt (built 2026-11-30)

Code: `State/Managers/PlayerTrust.cs`. Numbers: `Data/World/trust.json`. Tests: `TrustTests.cs`.

**Why:** until now trust could only go *down* (on an accusation), so every guarded or secret fact
(trust 0.4 to 0.85) was unreachable in play, and contradicting an NPC permanently deleted their
authored memory, so playing wore the personas away. Both fixed here. The model never sets trust:
code decides it from what the player does.

## How trust is earned

| Source | Default | Notes |
|---|---|---|
| Each exchange | +0.01 | at most +0.05 per NPC per game day |
| Coming back on a later day | +0.03 | |
| **Ceiling for talking alone** | **0.45** | enough for "trusted acquaintance" secrets (0.4), never the deep ones |
| Story events (`trust_events` on an NPC) | as authored | `{"flag": "found_leni", "change": 0.3, "note": "…"}`; once, when the player gains the flag; no ceiling. **This is how the mystery opens the deep secrets (0.7 to 0.85).** |

## How trust is lost

| Source | Default |
|---|---|
| Accusing the NPC | −0.15 × severity |
| Saying something they know is false | −0.05 × severity |

## Gaslighting: doubt, never deletion

When the player contradicts one of an NPC's **own authored memories**:

- the memory stays; it gains **doubt** = 0.35 × severity × (0.5 + gullibility) × (0.5 + trust in
  the player) × (1.5 − the memory's certainty). A gullible NPC and a trusted liar move faster; a
  firmly held memory moves slower;
- once certainty − doubt < 0.5, the knowledge gate shows it under "no longer sure";
- doubt **fades** by 0.1 a day, so left alone they come back to what they knew;
- a memory marked `"core": true` (they have children; their husband is alive) can't be doubted;
- **every attempt is logged** on the NPC (`gaslighting_log`), shown by the dev `stats` command.

Contradicting something the *player* told them earlier still marks that as a doubtful claim, as
before.

## Live check (hermes-npc, Keld, a stranger)

Three variations of "you've never gone a week without work". Two were caught (trust 0.11 → 0.04),
one slipped past the gullibility roll. One logged attempt added doubt 0.06 to a memory: Keld is
hard to fool (gullibility 0.1) and barely trusts this stranger, so one lie barely moves him. All
three of his memories are still there.

## Not yet (from the approved gaslighting design)

- The world catching the player out: someone confirming the truth clears the doubt and raises
  suspicion; gossip about the player's lies.
- Marking testimony from a doubted memory as tainted in the clue graph (needs the clue graph).
- **Which memory a lie targets is the claim detector's (model's) choice**: in the live run it hung
  "never a week without work" on Keld's hiring memory instead of his three-weeks memory.
- Kindness and respect raising trust: would need the model to judge the player's tone each turn;
  left out so trust stays code-decided. Moods settling back to normal is also still open.
