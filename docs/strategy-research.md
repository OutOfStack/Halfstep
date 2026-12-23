# Strategy layer research

**Current status · 2026-12-23.** This note describes the early prototype. The owner accepted [P16](proposals.md#status) for the once-per-match stim only. Stamina, ammunition and additional skills remain deferred. See the [game brief](game-brief.md#what-weve-decided) for the current rules.

**Claude (Opus 5.5) · 2026-12-20 · Research only, nothing implemented**

The owner asked how Halfstep could become more like checkers: give the duel some strategy, perhaps with skills such as slowing time or healing. This ties into [P13](proposals.md#p13--make-a-duel-last-longer), longer duels. This note collects ideas and precedents. None of it changes the [brief](game-brief.md). Each idea needs an owner decision before it becomes a proposal to try.

## What "checkers-like" can mean in a real-time duel

Checkers is strategic for four reasons. Halfstep already has a version of each, though most are thin.

| Checkers | What it gives the player | Halfstep today |
| --- | --- | --- |
| **The board** | Where your pieces stand limits what they can do next | No positions. Both fighters always return to the same spot ([P15](proposals.md#p15--replace-the-returning-lean-with-a-sidestep) would add three). |
| **Material** | Pieces to spend, trade or protect | HP only. The pitch also has ammo, stamina and limb penalties, but none are built. |
| **Tempo** | Making a move that forces a reply | The commit glint forces a dodge. A miss gives the defender a free counter. |
| **Open information** | You plan by reading the board, not by guessing hidden cards | Pose, glint and HP are visible. A remaining-resource count would fit this well. |

So the strategy layer doesn't need to slow the game down or make it turn-based. It needs **choices that cost something you can see, and that change what both fighters can do next.**

## What the brief and pitch already commit to

- The [original pitch](initial-pitch.md) already describes strategic material: "You have two rounds left. They still have four." It also lists stamina, slower reloads after an arm hit, slower dodges after a leg hit, armor that trades protection for dodge speed, and best-of-three rounds.
- The brief's open ideas include feints, a guard arm, weapon rhythm, platform-edge pressure, limb penalties and armor.
- The brief also says to tune firing, commitment, dodge and recovery "before adding equipment". In other words, the basic exchange should work before skills are layered on top.
- **Constraints:**
  - The bot and the player share the same rules.
  - The world is gritty and industrial, so a skill needs an in-world cause, such as an implant, a stim or a piece of gear.
  - Private online 1v1 is the next multiplayer goal, so nothing can slow time for one fighter only.

## Precedents

- **Yomi, or reading the opponent** ([Sirlin, "Designing Yomi"](https://sirlin.net/articles/designing-yomi); [Game Developer, "Know Thy Enemy"](https://gamedeveloper.com/design/know-thy-enemy-designing-for-yomi-in-games)). Sirlin built his card game *Yomi* on attack, block and throw beating each other like rock, paper, scissors. The design advice that follows: every option needs a counter, different attacks should need different counters, and one wrong guess shouldn't decide the whole fight.
  - **Lesson for Halfstep:** today the defender picks left, right or duck, and the shooter picks an aim point. Strategy deepens when each of those choices has its own counter, and that counter has a counter too. Feints, a guard and resources are the usual ways to add these layers.
- **For Honor's three-direction guard** ([Ubisoft, "The Art of Battle"](https://www.ubisoft.com/en-us/game/for-honor/news-updates/3i9GE9e7XGWHqKQH2wUtZc/for-honor-the-art-of-battle); [Game Developer deep dive](https://gamedeveloper.com/design/rock-paper-guard-breaks-a-mechanics-deep-dive-into-for-honor); [fan wiki](https://forhonor.fandom.com/wiki/Gameplay)). Fighters block left, right or top by reading the other fighter's stance. Feints, guard breaks and stamina keep either side from repeating one safe answer.
  - **Lesson for Halfstep:** it's very close to left, right and duck. Stamina is its brake on repeated defense, which is the problem Halfstep has now: Playtest 1 found dodging easy, and P12 found an alternating counter wins every round.
- **Counter-Strike's round economy** ([Xenopoulos et al., "Optimal Team Economic Decisions in Counter-Strike"](https://arxiv.org/abs/2109.12990v1); [Dignitas economy guide](https://dignitas.gg/articles/a-guide-to-the-economy-in-counter-strike)). Money carries over between rounds. Teams choose whether to spend now or save for a stronger round later, and the loser of a round gets extra money so it can recover.
  - **Lesson for Halfstep:** a best-of-three match (P13) becomes strategic if something limited carries over between rounds. A catch-up bonus for the loser keeps the match open.
- **Superhot's time rule** ([Wikipedia](https://en.wikipedia.org/wiki/Superhot); [Game Developer, on its origins](https://www.gamedeveloper.com/disciplines/the-origin-and-future-of-frozen-time-fps-hit-superhot-and-the-positive-crunching-behind-it)). Time runs at full speed only while the player moves. Standing still slows time but doesn't stop it. Reviewers describe the result as bursts of action between short planning moments.
  - **Lesson for Halfstep:** slowing time works because it creates a moment to plan, not because it makes reflexes easier. In a 1v1 that shares one clock, and later goes online, Halfstep can't slow time for one fighter. A "slow time" skill should instead lengthen that fighter's own warning or decision window.

## Ideas

Each idea notes what makes it strategic and what could go wrong. Starting values are guesses to measure with [the harness](../tools/duel-harness.cs), not decisions.

### 1. Dodge stamina: spend defense, don't spam it

Each dodge costs stamina, which recovers slowly while you stand still. With too little stamina, a dodge is slower or shorter. The bar is visible for both fighters.

- **Why it's strategic:** a dodge becomes material. You choose which shots to dodge and which to risk, and a shooter can drain the opponent's stamina with cheap shots before firing the one that counts. It directly limits the alternating counter that won 50/50 in P12.
- **From:** the pitch, which pairs stamina with a stomach-hit penalty, and For Honor.
- **Risk:** stalling. A fighter with low stamina may stop shooting until it recovers. Check it against the brief's "Stalling" idea.
- **Try first:** 3 full dodges on a full bar, recovering one dodge per 1.5 s. Each dodge on an empty bar takes twice as long.

### 2. Best-of-three match with carried resources (extends P13)

Rounds stay as they are, but some resources last the whole match instead of resetting each round.

- **Why it's strategic:** spending a skill to win round 1 means not having it in round 3, like trading pieces early in checkers.
- **From:** Counter-Strike's economy, and the pitch's best-of-three format.
- **Comeback rule:** the loser of a round gets one charge back, as Counter-Strike's loss bonus helps a losing team recover.
- **Risk:** players may hoard charges and never use them. Show charges on the HUD and count unused charges at the end of each playtest match.

### 3. Ammo and reload: limited shots, and openings on purpose

A six-round cylinder, plus a reload that leaves you briefly unable to fire or dodge.

- **Why it's strategic:** a missed shot costs a round as well as tempo, and the opponent can count your shots. Reloading is a planned risk, best taken when the opponent can't punish it. The pitch's "two rounds left" moment comes from this.
- **Risk:** the round goes quiet once both fighters run low. Check round lengths and shots per round with the harness.

### 4. Skills: a few charges, each with a tell and a counter

Use a small kit, the same for both fighters, with few charges per match and visible counts. Every skill shows a visible tell, so the opponent has an answer, as yomi design requires.

| Skill | What it does | In-world cause | Tell and counter | Strategic cost |
| --- | --- | --- | --- | --- |
| **Reflex boost** (the "slow time" idea) | For your next defense, you see the rival's commit 100 ms earlier, or your dodge is faster | Neural implant | Your visor flares when you trigger it. The rival can wait it out, since it covers only one defense | Spent on the wrong shot, it's gone for the match |
| **Patch** (heal) | Restores 20 HP over 1 s, during which you can't fire or dodge | Stim injector | The injection animation. A rival who sees it can punish you | Only safe while the rival is recovering, so it rewards reading their miss |
| **Feint** (in the brief) | Cancel a raise before commit, to bait a dodge | None needed | The raise starts but no glint follows. A patient defender ignores it | Costs stamina or a short delay before your next raise |
| **Brace** (the guard arm in the brief; see [P17](proposals.md#p17--off-hand-shield) for a shield version) | The forearm blocks chest shots, but you can't fire | Armor | The raised arm. Aim at the head or legs instead | Lost tempo |
| **Heavy round** | Your next shot does +50% damage but commits 80 ms longer | Loaded cartridge | A different glint color. The longer warning helps the defender | Raises the stakes of one shot |

- **Avoid:** skills that hide information, such as smoke or invisibility. They replace reading the opponent with guessing, which goes against the brief's "learn the other fighter". Also avoid skills that freeze or slow the shared clock.
- **Loadout:** pick two of these before the match and show both loadouts at the countdown, like seeing the whole board in checkers. Choosing a loadout becomes a strategic decision in itself.

### 5. Positions on the platform (P15)

Three or five positions, with edges.

- **Why it's strategic:** this is the actual board. At an edge, only some moves are possible, so you're cornered, like a piece trapped on the side of a checkers board. It combines naturally with stamina: a cornered fighter with no stamina has very few options.
- **Risk:** more inputs and more ways to aim wrong. P15 already lists the checks.

### 6. Damage that changes options (in the brief)

Leg hits slow your dodge and gun-arm hits lengthen your commit, each for one action.

- **Why it's strategic:** choosing a target becomes choosing which of the opponent's options to take away. Playtest question 3 asks whether players choose their targets deliberately.

## Suggested order

Add one idea at a time and measure it. Each step keeps the brief's rule that the basic exchange must work before equipment.

1. **Dodge stamina.** It fixes the problem the current measurements show and needs only one bar on the HUD. Harness check: the alternating counter should stop winning 50/50, and fixed aims shouldn't take over again.
2. **Best-of-three match (P13)** with the bot's learning carried over between rounds.
3. **Ammo and reload.**
4. **Two skills only**, Patch and Reflex boost, one charge each per match. Add a loadout choice only if players use them deliberately.
5. **Positions (P15)**, once stamina exists, so that edges matter.

## Open questions

These questions describe the original options and possible playtests. Give any new skill its own proposal ID if the owner chooses to explore it.

### Q1 · How grounded should skills be?

- **(a) Mechanical only.** Every skill is a physical thing: an implant, a stim, a special cartridge or armor. A "slow time" skill becomes a reflex implant that gives *you* an earlier warning or a faster dodge, while the clock stays the same for both fighters.
  - **Gains:** fits the brief's gritty industrial world and realistic proportions. Works unchanged in online 1v1, where both players share one clock. Each skill can have a visible part on the model, such as a glowing implant or an injector, which gives the opponent something to read.
  - **Costs:** less spectacular.
- **(b) Allow some unrealistic effects**, such as real slow motion for a moment.
  - **Gains:** more dramatic, and closer to what "slow down time" usually means.
  - **Costs:** slow motion for one fighter can't work online without changing both players' clocks. It also pulls the tone away from the brief.
- **Recommendation:** (a). The research found that slow motion matters because it creates a moment to plan, and an earlier warning gives that without breaking the shared clock.
- **Playtest:** do players describe the reflex boost as "slowing things down"? Do they plan when to use it?

### Q2 · Do skill charges last a round or a whole match?

- **(a) Per round.** Every round starts with a full kit.
  - **Gains:** simple, and works with today's single-round duel.
  - **Costs:** no planning across rounds. The best play is usually to spend everything early.
- **(b) Per match**, with one charge refunded to the loser of each round.
  - **Gains:** this is where the strategy comes from: spend now or save for the deciding round, as in Counter-Strike's economy. The refund keeps the losing player in the match.
  - **Costs:** needs the best-of-three match from [P13](proposals.md#p13--make-a-duel-last-longer). Players may hoard charges.
- **Recommendation:** (b), but only after P13 exists. Until then, (a) is the only option.
- **Playtest:** count unused charges at the end of each match. Ask players why they saved or spent a charge.

### Q3 · Can both fighters see each other's skills?

- **(a) Open.** Both kits and charge counts are on the HUD from the countdown, like the board in checkers.
  - **Gains:** planning and reading. You know the rival still has a heal, so you press before they can use it.
  - **Costs:** fewer surprises.
- **(b) Hidden until used.**
  - **Gains:** surprise.
  - **Costs:** guessing replaces reading, which works against the brief's "learn the other fighter". A bot with a hidden kit can feel unfair.
- **(c) Open kits, hidden counts.** You know which skills they have, but not how many charges are left.
- **Recommendation:** (a) to start. It's easiest to explain, and a playtest can show whether the duel needs more surprise.
- **Playtest:** do players mention the rival's remaining skills when explaining their choices?

### Q4 · Does everyone have the same kit?

- **(a) Same kit for everyone.** Both fighters get the same skills, for example a heal and a reflex boost.
  - **Gains:** the fairest way to test whether skills work at all, and matches the brief's mirror-match playtests.
  - **Costs:** no choice before the match.
- **(b) Pick a loadout**, for example two skills from five, before the match.
  - **Gains:** an extra strategic decision before the match, and it connects to the brief's fighters and equipment.
  - **Costs:** more balancing. A dominant pair is likely to appear.
- **(c) Fighter-specific kits** later. The gunslinger, officer and heavy robot from the brief each get their own kit.
- **Recommendation:** (a) for the first playtests. Move to (b) only if players use the fixed kit deliberately. Leave (c) for the character work in the brief.
- **Playtest:** compare matches with and without skills. Do skills change decisions, or only add noise?
