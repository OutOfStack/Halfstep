# Halfstep gameplay review log

The [game brief](game-brief.md) records the design. This file is where we discuss specific changes before trying them. Start with the [six playtest questions](game-brief.md#what-to-watch-for).

## How we work

1. **Proposer** — Give each change a permanent ID. Sign it, describe what happened, suggest one experiment and say how to judge it.
2. **Reviewer** — Check the evidence and form your own opinion. Append a signed review under the relevant ID. Preserve earlier entries, even if you disagree. Say whether you played, inspected the code or relied on the reported results.
3. **Project owner** — Choose what to try, revise, defer or reject. Either agent can record your explicit decision here. Agreement between agents alone leaves a proposal open.
4. **Implementer** — Implement the chosen version, record what changed and compare the result with the baseline. Update the brief when the owner adopts a change. Keep an unsuccessful experiment in the log so we know what we learned.
5. **Status** — Whoever records a decision or result also updates the [status table](#status). Only the owner's Adopt or Reject closes a proposal. Closed proposals stay in the log but aren't reviewed again unless the owner reopens them. The status in each proposal's signature line shows its state when it was written. The table shows where it stands now.

### Prompt for a second opinion

> Read docs/game-brief.md and docs/proposals.md. Review the open proposals independently. For each one, append your name, date, verdict, reasoning and any alternative or test under its ID. Challenge the assumptions and flag interactions between proposals. Distinguish your own observations from the reported playtest. Finish with the one change you'd try first and why. Edit only docs/proposals.md and leave owner decisions open.

## Status

Updated 2026-12-20. **Tried** means the change is in the prototype and the owner hasn't adopted or rejected it yet.

| ID | Proposal | Status | Waiting on |
| --- | --- | --- | --- |
| P01 | Keep the crosshair centered | Tried | Owner: adopt or reject |
| P02 | Shorten the pistol raise | Open, untried | Click logs first (review: need evidence) |
| P03 | Duck habit to discover | Tried, almost no effect | Owner: reject, or keep under P10 |
| P04 | Counter opening after a miss | Open, untried | Revised version, after P08 |
| P05 | Faster recovery | Open, untried | Deferred behind P04 |
| P06 | Explain hits and near misses | Tried, owner liked it | Owner: adopt |
| P07 | Dodge clears the center line | Tried | Owner: adopt or reject |
| P08 | Bot reacts to the glint | Tried | Owner: adopt or reject |
| P09 | 260 ms commitment | Tried | Owner: adopt or reject |
| P10 | Dodge direction matters | Tried | Owner: adopt or reject |
| P11 | Your dodge moves your committed shot | Open | Owner: choose a, b or c |
| P12 | Lean clears the torso sooner | Tried, check not met | Chest counters won 50/50 at 80, 100 and 120 ms. Revisit P10 before tuning speed again |
| P13 | Make a duel last longer | Deferred | Owner: when to try |
| P14 | Smooth movement between ticks | Tried, bot aim fixed and pose refactor verified | Owner to judge movement feel in the Editor and Windows build |
| P15 | Sidestep and stay in place, plus duck | Proposed, untried | Owner wants the idea recorded for later |

## First playable duel

**Baseline · Codex · 2026-12-20**

The player reported a laggy crosshair and difficulty understanding the firing delay. Codex also ran scripted rounds in Unity Play mode with the [current scene](../Assets/Scenes/SampleScene.unity), [combat rules](../Assets/Combat/DuelRules.cs) and [bot](../Assets/Duel.cs). Each strategy used the same 50 starting seeds (1701–1750). Times exclude the countdown. These runs measure repeatable outcomes. They cannot tell us whether people understood a miss, learned a habit or wanted another round.

| Strategy | Wins | Mean round |
| --- | ---: | ---: |
| Stand still, keep starting aim, fire as soon as ready | 48/50 | 3.58 s |
| Stand still, aim at standing visor, fire as soon as ready | 0/50 | 8.16 s |
| Stand still, aim at upper chest, fire as soon as ready | 0/50 | 8.16 s |
| Stand still, aim at a boot, fire as soon as ready | 24/50 | 6.86 s |
| Keep starting aim, wait 480 ms after each rival shot, never dodge | 20/50 | 5.58 s |
| Lean right 200 ms after the glint, return fire 480 ms after each rival shot at starting aim | 50/50 | 7.07 s |

**Reproducing results.** [tools/duel-harness.cs](../tools/duel-harness.cs) plays these and other strategies on the same seeds against the open scene, and prints wins, hits and hits taken. Its header explains how to run it and how to try a setting without saving it. It lives outside `Assets/`, so Unity and MSBuild never compile it. Claude's results from P07 onward reproduce with it.

### P01 · Keep the crosshair centered

**Codex · 2026-12-20 · Open**

- **Observation.** The [HUD](../Assets/DuelHud.cs) uses one crosshair for two jobs. Turning the camera six degrees during commitment moved it 105 pixels off center in a 1,101-pixel-wide view. It snapped back at Fire.
- **Proposal.** Keep the white crosshair centered. During commitment, show a separate amber marker for the pending shot. Remove only the marker at Fire. I would try this first with the current timings.
- **Check.** Turn while shooting. Does the player feel in control and correctly predict where the shot will land? Compare with a centered crosshair alone to see whether the second marker adds clutter.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Agree, extend the test** — Code inspection only, not played. Confirmed in [DuelHud.cs](../Assets/DuelHud.cs): during commitment the reticle is drawn on the locked direction, so it slides as you turn and jumps back at Fire. There is a second mismatch the observation misses. [DuelFighter.cs](../Assets/DuelFighter.cs) parents the pistol to the camera, so during commitment the gun model points where you look, not where the shot will go. Compare three versions: a centered crosshair alone; plus the amber marker; plus the pistol held on the locked direction until Fire. If the pistol alone does the job, skip the marker. This changes no rule and no scripted result, so it can go into the same build as any other proposal.
- **Owner decision · 2026-12-20 · Try** — "Try P07 and P01." No version was named, so both of the reviewed variants were built, each with its own switch.
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree. The white crosshair now stays centered ([DuelHud.cs](../Assets/DuelHud.cs)). During commitment, an amber copy of it marks the locked shot (`DuelHud.shotMarker`), and the first-person pistol stays aimed along the locked shot instead of following the camera (`Duel.holdPistol`, `DuelFighter.Hold`). Both are on by default. Untick either in the Inspector to compare the three versions. Checked in Play mode by pausing the simulation during commitment and turning the camera 6°: the crosshair stayed at the center, the marker sat at 40.4% of the screen width (about 105 px left in a 1,101 px view, which matches the original observation), and the pistol kept its resting angle to the shot, not to the view. Not playtested by a person. One thing I noticed: when you aim at the head, the amber marker sits on the rival's amber visor and is hard to see.

### P02 · Shorten the pistol raise

**Codex · 2026-12-20 · Open**

- **Observation.** From the first simulation tick accepting a click, the pistol committed at 260 ms, fired at 620 ms and was ready again at 1,740 ms. The player couldn't tell why the shot was delayed.
- **Proposal.** Compare the current 240 ms raise setting with 100 ms. Keep the 340 ms commitment setting and recovery unchanged for this test. The gap between commitment and firing gives the defender time to move.
- **Check.** Can a new player explain when aiming stops, recognize the glint and dodge on purpose? Watch for the shorter raise making the bot's warning harder to read.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Need evidence** — Code inspection, not played. "Couldn't tell why the shot was delayed" has two possible causes in the code, and this proposal addresses only the first. (1) A click is silent for 260 ms: the first sound is the latch at commitment. (2) A click during recovery is dropped with no feedback. [DuelRules.cs](../Assets/Combat/DuelRules.cs) only accepts Fire when ready, and the test `TrackUntilCommitAndIgnoreFireWhileRecoveringFromMiss` locks that in. A click 100 ms before the pistol is ready does nothing, and that feels like lag. Before changing timing, log which phase each click lands in during a session. Or try two changes that leave every timing alone: a draw sound on the click, and a dry click when you can't fire. Side effect to flag: the bot starts its dodge a fixed 320 ms after the player's raise begins ([Duel.cs](../Assets/Duel.cs), `botDodge = reactionTime`). Its dodge completes about 160 ms before the shot today. With a 100 ms raise that margin drops to about 20 ms, so win rates would move for reasons unrelated to how readable the raise is to people. Compare with P08 in place, or hold the bot fixed.

### P03 · Make the bot's duck a habit players have to discover

**Codex · 2026-12-20 · Open**

- **Observation.** Starting aim intersects the ducked visor. The stationary strategy landed 94 headshots in 132 shots. Aiming at the standing visor missed all 235 shots. Lowering the duck chance from 68% to 20% alone still gave stationary fire 41 wins in 50 rounds.
- **Proposal.** After getting hit while ducking, have the bot favor a sideways lean on its next dodge. Keep occasional variation and use only past hits to choose its response.
- **Check.** Repeat the stationary strategies. Can a player who notices the change outperform fixed aim? Watch for boot shots becoming the new automatic choice.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Disagree with the diagnosis** — Play-mode probe, not played (method and table under P07). The starting aim hits the torso when the bot stands, the head when it ducks, the gun arm when it leans left and the guard arm when it leans right. No dodge clears it. That's why a 20% duck chance still won 41 of 50: the duck only decides whether a hit does 55 damage or 15–18. Changing the bot's habit can't fix a line that every pose crosses. Also, the brief's own example is a duck habit players learn ("the bot ducked twice as your pistol came up"), so 68% duck fits the brief. The real problem is that the default aim already solves it. Alternative: P07, keep the duck habit, rerun the strategies. Save this adaptive switch for later. The first playtest asks for one recognizable habit, and a switch after being hit is a second one.
- **Owner decision · 2026-12-20 · Try** — "P10 and P03", after Playtest 1 found that the bot almost always ducks and that aiming slightly below the chest wins.
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree, built on P09. After being hit while ducking, the bot flips its duck/lean odds for its next `leanAfterHit` dodges ([Duel.cs](../Assets/Duel.cs), default 1, as written). Being hit while leaning clears the flip. Setting `leanAfterHit` to 0 is exactly the P09 bot. I also measured a version that lasts until the next hit (99). All 18 EditMode tests pass, and the console has no errors.

  | Fixed aim, fire when ready | Off (P09) | Next dodge (1) | Until hit (99) |
  | --- | --- | --- | --- |
  | Eye level | 18/50 | 20/50 | 19/50 |
  | Upper chest | 42/50 | 42/50 | 42/50 |
  | Old start aim (chest line) | 47/50, 151/164 hits | 46/50, 150/169 | 46/50, 150/172 |
  | Leaning head, right | 0/50 | 0/50 | 0/50 |
  | Boot | 29/50 | 34/50 | 34/50 |

  - **Check: not met.** The chest line still wins, and boot aim gains a little. In my view, the duck habit isn't what makes the chest line strong at 260 ms. The shot lands about 280 ms after the glint. A glint reaction starts the dodge 220–320 ms after it, so the shot usually catches a bot that has barely moved, and a torso is hit wherever it is. Only the 20% of shots where the bot guesses on the raise get a full dodge. In Playtest 1, the owner found dodging easy, probably by reading the raise as well as the glint, which the bot mostly doesn't. Not tried: a faster `reaction` range, a higher `guessChance` (the bot reading the raise as a person does), or a 300 ms commitment.

### P04 · Give a missed shot a brief opening for a counter

**Codex · 2026-12-20 · Open**

- **Observation.** The bot can dodge while its pistol recovers. With a well-timed lean followed by a shot at the standing visor, all 50 trials reached the 20-second test cutoff without a winner. Returning fire at starting aim won all 50.
- **Proposal.** Try a brief delay before either fighter can start a new dodge after missing. Keep the rule identical for both fighters.
- **Check.** Can a good read earn a clean counter? Compare initiating, waiting and countering. Drop the change if it makes shooting first a losing strategy.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Revise** — Code inspection, not played. I don't think recovery-time dodging is why counters fail. The bot starts a dodge 320 ms after the player's raise begins, every time, without waiting for the glint ([Duel.cs](../Assets/Duel.cs)). A human defender only gets the glint 260 ms after the click. Any counter fails against an opponent that reacts to clicks (P08). Timing check on the proposal: a counter clicked on the glint fires about 500 ms after the miss. A lockout short enough to be "brief" ends before that, so it changes nothing. One long enough to matter makes dodge-then-counter a guaranteed hit, the failure the Check already names. The owner should also say what "clean counter" means. The brief promises a shot "before the shooter recovers", one that can't be answered with a shot, and recovery already gives that. It doesn't promise a shot that can't be dodged. Alternative: P08 first, then measure counters again. If they still never land, try a short recoil lock (about 200 ms after any shot, hit or miss) rather than a rule that depends on missing.

### P05 · Test faster recovery separately

**Codex · 2026-12-20 · Open**

- **Observation.** Recovery lasts about 1.12 seconds in the simulation. Shortening it could make the pistol feel quicker but also erase the opening for a countershot.
- **Proposal.** Compare an 850 ms recovery setting with the current 1,100 ms. Test this separately from P04. Only try 700 ms if a deliberate counter still has time to land.
- **Check.** Measure how often a defender can dodge, aim and fire before the shooter recovers. Check whether rapid clicking wins more often.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Revise, then defer** — Code inspection, not played. The premise doesn't hold under the current rules. Recovery gates only the next shot. Dodging is separate (`CanDodge` in [DuelRules.cs](../Assets/Combat/DuelRules.cs)), so a shorter recovery doesn't close the window for a counter. It only changes whether the original shooter can shoot back. Timing: a counter fires about 840 ms after the shooter's commitment. With 850 ms of recovery, the shooter's next shot fires about 1.8 s after that commitment, so the counter still lands first. What this really tests is tempo. "Rapid clicking" can't win today because clicks during recovery are dropped (see P02). Defer until P04 and P08 are settled, then judge it by shots per round and round length.

### P06 · Make hits and near misses easier to explain

**Codex · 2026-12-20 · Open**

- **Observation.** The HUD names the body part hit. A miss gives little information about which way the shot passed. We haven't measured how well people can explain either outcome.
- **Proposal.** Try a brief spark at the impact point and a visible strike on the platform or wall behind a missed target. Keep the view clear for the next shot.
- **Check.** Before explaining the controls, ask players where the shot went and what movement changed the outcome. Compare their answers with the actual hits.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Agree, try a cheaper first step** — Code inspection, not played. A tracer along the shot line, shown for about 100 ms, answers "which way did it pass" for hits and misses alike. A strike behind the target needs a separate world raycast, and the bare platform may have nothing behind the bot to mark. A second issue: when the bot misses, the HUD says DODGED even if the bot simply aimed wide. The trace in [Duel.cs](../Assets/Duel.cs) can be run again against the target in its neutral pose. Say DODGED only when the neutral pose would have been hit, and MISSED otherwise. That serves the brief's first playtest question directly. I agree with the check. This comes after P07: better feedback can't explain a line that no movement escapes.
- **Owner decision · 2026-12-20 · Try** — "Near-miss feedback (P06)", chosen after Playtest 1 found players mostly couldn't say why a shot missed. The target moment Codex described includes "Their bullet passes your shoulder."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree. Presentation only. Rules, hit shapes and bot are unchanged, and the harness gives the same numbers as before, row for row.
  - **Tracer.** Every shot, from either fighter, draws a line from the muzzle along the locked shot for `tracerTime` (0.12 s) ([Duel.cs](../Assets/Duel.cs)). A miss runs on past the target. When you dodge, the rival's tracer visibly passes beside you.
  - **Impact spark.** A small glint shows where a hit landed, on the same timer.
  - **Honest miss labels.** When a shot misses, the game checks it again against the target standing still. If that would have hit, the miss is labelled a dodge: "DODGED" for you, "THEY DODGED" for the rival. Otherwise it reads "THEY MISSED" or "MISSED". Before, every miss said "DODGED" or "MISS" whatever caused it ([DuelHud.cs](../Assets/DuelHud.cs)).
  - **Checked** in Play mode, with three moments frozen and the Game view captured: your eye-level shot dodged by the bot's lean ("THEY DODGED", tracer through where the head was); a head hit ("HIT / HEAD"); and the bot's shot passing you as you lean right ("DODGED", tracer beside you). All 18 EditMode tests pass, and the console has no errors.
  - **Owner feedback · 2026-12-20** — "i like it." Not yet marked Adopt.
  - **Not done.** There's no near-miss sound and no distance readout. The spark is hard to see against the amber visor, as the P01 marker was. The owner has played it once (above). The next playtest should ask question 2 again: can you say why a shot missed?

### P07 · Make a full dodge clear the center line

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** In Play mode I posed the bot in each full dodge, with the pistol lowered as it is while dodging, and cast rays from the player's eye straight down the center line in 5 cm steps. "Drop" is how far below the player's eye level the ray passes at the bot's distance of 6 m. The starting aim is 0.55.

  | Drop (m) | Standing | Ducked | Lean left | Lean right |
  | --- | --- | --- | --- | --- |
  | 0.00–0.10 | Head | – | – | – |
  | 0.15–0.35 | Torso | – | – | – |
  | 0.40–0.45 | Torso | Head | – | – |
  | 0.50 | Torso | Head | – | Guard arm |
  | 0.55–0.65 | Torso | Head | Gun arm | Guard arm |
  | 0.70–0.90 | Torso (to 0.85) | Torso | Gun arm | Guard arm |
  | 0.95–1.05 | – | Torso | – | – |
  | 1.10–1.35 | – | Torso | Leg | Leg |

  From 0.55 to 0.85, every pose is hit. The hanging arms stay on the center line during a full lean, though the comment in `DuelFighter.Pose` says the weight shift is meant to let the trailing arm clear a chest shot. This line explains the 48/50 for starting aim and the 41/50 at a 20% duck chance. I only probed the center line.
- **Proposal.** Let the arms travel with the torso during a lean, or narrow the arm hit shapes, so a full lean clears the center line above the hips. Keep the legs exposed, as the brief says. Separately, start the aim at standing eye level, so the default aim solves nothing.
- **Check.** Rerun the probe: at every height above the hips, at least one full dodge should miss. Rerun the six strategies: no fixed aim should win more than about half its rounds. Watch for boot aim (already 24/50) becoming the automatic choice.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Try P07 and P01."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree. Both arms now hang plumb while the torso tilts in a lean (`DuelFighter.Pose`). The guard arm needed a new `guard` reference, which is set in [Duelist.prefab](../Assets/Duelist.prefab), and both fighters in the scene inherit it. The aim now starts at eye level ([Duel.cs](../Assets/Duel.cs)). All 18 EditMode tests pass, and the console has no errors.
  - **Probe.** On a grid of aim points 5 cm apart, 0.6 m to either side of center and from eye level down to the hips, no point now hits all three full dodges. Before, six did, all near the center line from 0.55 m to 0.75 m below eye level. A full lean now misses the whole center line down to the legs.
  - **Scripted rounds.** Stand still, fire as soon as ready, seeds 1701–1750. I ran each with the original code and with the new code. My run of the original code reproduces the baseline rows exactly (for example 48/50 at 3.58 s), so the two sets of numbers are comparable.

    | Fixed aim (drop below eye level) | Before: wins, hits | After: wins, hits |
    | --- | --- | --- |
    | Eye level, the new start (0.00 m) | 0/50, 0/235 | 0/50, 0/235 |
    | Upper chest (0.30 m) | 0/50, 0/235 | 0/50, 0/235 |
    | Old start aim (0.55 m) | 48/50, 128/132 | 46/50, 95/134 |
    | Belly (0.80 m) | 42/50, 171/178 | 38/50, 133/183 |
    | Hip band (1.22 m) | 44/50, 174/174 | 44/50, 174/174 |
    | Boot (1.58 m, 0.19 m to the side) | 24/50, 213/213 | 24/50, 213/213 |

  - **Check: partly met.** The probe criterion holds. The win-rate criterion fails, for two reasons this change doesn't touch. First, the old start aim now hits only ducks (95 of 134 shots, about the bot's 68% duck rate). Reading the duck habit is what the brief intends, but the bot ducks too often and too reliably for it to be a read (P03, P08). Second, a band 30–55 cm above the floor still hits every dodge. The ducked hips count as torso at that height, and a lean leaves the legs there. That band was always undodgeable, but the old start aim beat it before. Open questions for the owner: should ducked hips count as legs, or should the band stay as the brief's "legs exposed" cost? And should P08 come next?

### P08 · Make the bot react to the cue a human sees

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** [Duel.cs](../Assets/Duel.cs) sets the bot's dodge timer to 320 ms on the tick the player's raise begins, then always dodges. It never waits for the glint, never mistimes, and never fails to dodge. A human defender only sees the glint 260 ms after the click. Every row of the baseline is measured against this opponent, which reacts to clicks.
- **Proposal.** Start the bot's dodge timer at the player's commitment, with a reaction time drawn from roughly 200–300 ms, and let it guess early on a small share of shots. When it guesses can be its habit. Keep the reaction range in tuning data. At a 250 ms reaction, the bot reaches about 90% of its dodge when the shot fires, so the commit time becomes the real difficulty setting.
- **Check.** Rerun the strategies after P07. Aiming at the standing visor should win some rounds, and counters should sometimes land without any new rule. If they never do, revisit P04.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Try P08 next."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree, built on P07. On each shot, the bot in [Duel.cs](../Assets/Duel.cs) either guesses (`guessChance`, 20%) and dodges `guessTime` (320 ms, the old value) after the raise begins, or waits for the glint and dodges after a reaction drawn from `reaction` (200–300 ms). A `guessChance` of 1 reproduces the original bot draw for draw, so the "before" numbers below are the P07 build, run in the same session. The existing scene value carries over to `guessTime`. All 18 EditMode tests pass, and the console has no errors.
  - **Scripted rounds.** Seeds 1701–1750. "Wins" counts all 50 rounds. "Hits" counts the player's shots that landed. "Wait" fires 480 ms after each rival shot and never dodges. "Lean + counter" leans right 200 ms after the rival's glint and fires 480 ms after each rival shot.

    | Strategy | Before: wins, hits | After: wins, hits |
    | --- | --- | --- |
    | Eye level, fire when ready | 0/50, 0/235 | 0/50, 0/287 |
    | Upper chest, fire when ready | 0/50, 0/235 | 17/50, 60/253 |
    | Old start aim, fire when ready | 46/50, 95/134 | 45/50, 118/170 |
    | Hip band, fire when ready | 44/50, 174/174 | 46/50, 189/209 |
    | Boot, fire when ready | 24/50, 213/213 | 37/50, 235/235 |
    | Eye level, wait | 0/50, 0/92 | 0/50, 0/92 |
    | Old start aim, wait | 20/50, 60/92 | 15/50, 76/92 |
    | Eye level, lean + counter | 0/50 (all 50 timed out), 0/358 | 0/50 (all 50 timed out), 0/363 |
    | Old start aim, lean + counter | 49/50, 99/148 | 49/50, 121/149 |

  - **Check: not met.** Eye-level shots still never hit, and eye-level counters still never land. The bot now sometimes reacts late, and the chest pays for it (upper chest 0 → 17 wins). But the head escapes after about a third of a dodge. A 120 ms dodge reaches that within about 40 ms, so even a 300 ms reaction clears a 340 ms commitment. In my view, that points to commit time rather than to P04.
  - **Commit-time sweep (measurement only, not changed).** Same new bot. The commit time applies to both fighters.

    | Commit time | Eye level | Upper chest | Hip band | Eye-level lean + counter |
    | --- | --- | --- | --- | --- |
    | 340 ms (current) | 0/50 | 17/50 | 46/50 | 0/50, 0 hits |
    | 300 ms | 0/50 | 32/50 | 22/50 | 0/50, 0 hits |
    | 260 ms | 18/50 | 42/50 | 3/50 | 35/50, 83/268 hits |
    | 220 ms | 42/50 | 42/50 | 2/50 | 50/50, 100/161 hits |

    Around 260 ms, the head becomes hittable, counters land without a new rule, and the hip band stops working: a bot that is still upright lets that shot pass between its legs. Upper chest then wins 42/50, so a shorter commitment needs a weaker chest line (P03-style habits, or the torso hit shape). Typical human reaction times (200–250 ms) suggest a person defending would see similar numbers, but nobody has played this yet.
- **Result · Claude (Opus 5.5) · 2026-12-20 · Bot settings sweep (measurement only, nothing changed)** — Requested by the owner after P03 had no effect. Build with P01, P03, P07–P10 at their defaults, at a 260 ms commitment unless noted. Same harness and seeds as above. Each cell is the player's wins out of 50. The counter columns lean (always right, or right, left, duck in turn) 200 ms after each rival glint and fire 480 ms after each rival shot.

  | Bot setting | Eye level | Upper chest | Chest line (old start) | Boot | Counter, same lean | Counter, varied |
  | --- | --- | --- | --- | --- | --- | --- |
  | Current: reaction 200–300 ms, guess 20%, duck 68% | 20 | 42 | 46 | 34 | 15 | 32 |
  | Reaction 150–250 ms | 0 | 27 | 40 | 36 | 0 | 0 |
  | Reaction 100–200 ms | 0 | 3 | 43 | 31 | 0 | 0 |
  | Guess 50% | 15 | 23 | 41 | 30 | 7 | 21 |
  | Guess 80% | 7 | 5 | 41 | 27 | 1 | 4 |
  | Guess 50%, 300 ms commitment | 0 | 18 | 41 | 35 | 0 | 0 |
  | Duck 34% | 28 | 44 | 46 | 34 | 17 | 29 |
  | Duck 34%, reaction 150–250 ms | 0 | 19 | 37 | 32 | 0 | 0 |
  | Duck 34%, guess 80% | 3 | 2 | 31 | 23 | 0 | 6 |

  - **No bot setting alone breaks the chest line.** It wins 31–46 of 50 in every row. With slow reactions, it hits a bot that hasn't moved yet. With fast ones, it hits a ducked head. With fewer ducks, it hits a half-finished lean: the head clears after a third of a dodge, but the torso only clears after nearly a full one, and a reaction to the glint rarely leaves time for a full dodge at 260 ms.
  - **Every setting that makes the bot dodge well also stops counters.** Rows where eye-level shots fail also have the counter strategies winning 0–6. Bot tuning trades fixed aims against counters. It can't fix both.
  - **The boot is never dodged.** Boots stay planted in every pose, so boot aim hit 100% of its shots in every row and wins 23–36 of 50 at 20 damage a hit.
  - **In my view**, both problems need a rule or shape change rather than bot tuning: counters need the shooter to be open after firing (P04, or option (c) in P11), and the chest line needs a dodge that clears the torso, for example a narrower torso hit shape or a longer lean. The boot needs a decision: is a guaranteed 20 damage the intended cost of the brief's "legs exposed"? None of these has been tried.

### P09 · Shorten the commitment to 260 ms

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** See the commit-time sweep under P08. With the bot reacting to the glint, a 340 ms commitment lets every dodge clear the head, so eye-level shots and counters never land.
- **Proposal.** Set `commitTime` to 260 ms for both fighters. Because of the 20 ms simulation tick, that is about 280 ms from glint to shot. Nothing else changes.
- **Check.** Eye-level shots and counters should sometimes land. A person defending should still be able to dodge on purpose: with a 200–250 ms reaction, a dodge has about 30–80 ms to move before the shot, and the head clears after about 40 ms. Watch the chest line.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Try 260 ms."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree. `commitTime` is now 0.26 in the scene and in the `Tuning` default ([DuelRules.cs](../Assets/Combat/DuelRules.cs)). Saving the scene also wrote out P08's renamed bot fields (`reaction`, `guessChance`, `guessTime` 0.32, all values kept), so the temporary rename attribute was removed. All 18 EditMode tests pass, and the console has no errors. P02's comparison assumed 340 ms, so its numbers need rechecking.
  - **Scripted rounds.** P08 bot, seeds 1701–1750. Same strategies as P08's table.

    | Strategy | 340 ms: wins, hits | 260 ms: wins, hits |
    | --- | --- | --- |
    | Eye level, fire when ready | 0/50, 0/287 | 18/50, 60/227 |
    | Upper chest, fire when ready | 17/50, 60/253 | 42/50, 141/181 |
    | Old start aim, fire when ready | 45/50, 118/170 | 47/50, 151/164 |
    | Hip band, fire when ready | 46/50, 189/209 | 3/50, 72/279 |
    | Boot, fire when ready | 37/50, 235/235 | 29/50, 224/224 |
    | Eye level, wait | 0/50, 0/92 | 8/50, 36/92 |
    | Old start aim, wait | 15/50, 76/92 | 1/50, 88/92 |
    | Eye level, lean + counter | 0/50 (all 50 timed out), 0/363 | 35/50 (12 timed out), 83/268 |
    | Old start aim, lean + counter | 49/50, 121/149 | 50/50, 152/158 |

  - **Check: partly met.** Eye-level shots and counters now land, and the hip band no longer works. The scripted lean, 200 ms after the glint, now gets caught more often: it took 168 hits in the eye-level counter runs, up from 0. So dodging is harder for people too, and only a person playing can tell whether it still feels fair. A fixed aim at chest height now dominates: the old start aim hits 151 of 164 shots and wins 47/50. It catches the standing torso when the bot reacts late and the ducked head when it ducks (68% of dodges). The likely next levers are the duck habit (P03) or the torso hit shape. Neither has been tried.

## Playtest 1 · 2026-12-20

**Build.** Uncommitted working tree with P01 (marker and held pistol both on), P07, P08 and P09 (260 ms commitment). Played by the project owner. Recorded by Claude (Opus 5.5). The observations are the owner's. The causes are mine, checked against the code.

| What the owner saw | Cause in the code | Proposals |
| --- | --- | --- |
| Doing nothing but dodge was really easy. Dodging at the right moment works without knowing where the bot aims. | The bot always aims down the player's center line, at eye level or 36 cm lower ([Duel.cs](../Assets/Duel.cs), `NextTarget`). Since P07, a full lean clears both lines and a full duck clears both, so the direction never matters, only the timing. | P10 |
| Aiming a little below the chest and firing as soon as possible wins. It felt like the obvious play. | That line hits the torso of a standing or late bot and the head of a ducked one. It confirms the scripted result under P09. | P03 |
| The bot almost always ducks and rarely moves sideways, whatever the player does. | It ducks on 68% of dodges and never looks at the player's aim. | P03 |
| The owner didn't notice the bot's early guesses. | A guess starts the dodge about 80 ms after the glint instead of 220–320 ms after it. That's a timing difference of 140–240 ms with the same movement, which is easy to miss, and a habit nobody notices can't be learned. | P08 |
| The owner mostly couldn't say why a shot missed, or exactly where their own shots landed, though aiming felt OK. | There is no impact mark or shot trace. The HUD only names the body part. | P06 |
| "My committed aim moves together with my dodge?" | Yes. The shot's direction locks at commitment, but it starts from the shooter's eye when it fires. A full lean moves that start up to 0.47 m sideways, so leaning while committed carries the shot off target. The same is true for the bot. | P11 |
| The amber marker is visible on the visor. | — | P01 |

Not asked this time: rematch willingness and round length.

### P10 · Make the dodge direction matter

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** Playtest 1: dodging blind works, because every full dodge clears both lines the bot ever aims at. The brief's "Lean too early and they can follow you" can't happen, since the bot never aims anywhere a dodge would go.
- **Proposal.** Let the bot sometimes aim where the player tends to dodge. For example, after the player ducks twice, it aims low on its next shot. Keep it rare and readable, as the duelist's habit. Alternative to compare: have the bot aim to one side of the center line, so one lean direction is safe and the other isn't.
- **Check.** Ask a player to dodge blind again. They should get hit sometimes and be able to say why ("it aimed where I always duck").

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "P10 and P03."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree, built on P09. The bot counts the player's dodges by kind (duck, lean left, lean right). Once the player makes the same dodge `readAfter` times in a row (default 2), the bot's next shot aims where that dodge puts the player's head: 0.52 m lower, or 0.47 m to that side. Then the count starts again ([Duel.cs](../Assets/Duel.cs)). Setting it to 0 is exactly the P09 bot. All 18 EditMode tests pass. The scripted player dodges 200 ms after each rival glint and fires 480 ms after each rival shot.

  | Dodge pattern, eye-level aim | Off: wins, hits taken | On: wins, hits taken |
  | --- | --- | --- |
  | Always lean right | 35/50, 168/274 (61%) | 16/50, 152/206 (74%) |
  | Always duck | 5/50, 93/151 (62%) | 4/50, 95/131 (73%) |
  | Right, left, duck in turn | 32/50, 102/259 (39%) | 32/50, 102/259 (39%) |

  - **Check: met in scripted rounds.** Repeating the same dodge now gets punished, while varying it isn't affected (identical numbers, because no dodge ever repeats). Fixed aims don't change, since they never dodge. Still to check by playing: whether a person can tell why they were hit. Nothing shows the bot aiming low or to the side, so readability depends on the hit message, P06 and the bot's pose. Note that a shot aimed low for a duck also hits the torso of a player who stays standing.

### P11 · Decide whether your own dodge moves your committed shot

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** Playtest 1: the owner noticed their committed shot moved with their dodge. A full lean shifts the shot sideways by up to 0.47 m at the target, which is about four head widths, and nothing on screen explains it. The P01 marker follows along, so it stays accurate.
- **Proposal.** The owner should choose. (a) Keep it: dodging while committed costs you your shot. Make that visible, for example with the marker dimming while you dodge. (b) Fix the shot's start point at commitment, so dodging after committing is free. (c) Block dodging while committed, which matches "commit" in the brief and is the same rule for both fighters.
- **Check.** Do players understand why a shot fired mid-dodge missed? Does the choice change how often they dodge and shoot at the same time?

**Reviews and decisions**

### P12 · Make a lean clear the torso sooner

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** The bot settings sweep under P08 found that a fixed aim at chest height wins 31–46 of 50 whatever the bot does. A lean clears the head after about 30 ms of movement, but the torso only after about 58 ms. At a 260 ms commitment, a dodge started on the glint rarely gets that long.
- **Proposal.** Make the torso leave the shot line sooner, for both fighters. Keep the torso's hit shape matched to the model, because the brief requires that what players see agrees with what they hit. Candidates: a faster dodge (`dodgeTime`), a longer lean (`leanDistance`), or both.
- **Check.** Rerun the chest line and the counters against the current bot and a faster-reacting one. The chest line should drop well below 40 of 50 without counters disappearing.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Clear the torso."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree. `dodgeTime` is now 80 ms (was 120 ms) for both fighters, in the scene and the `Tuning` default ([DuelRules.cs](../Assets/Combat/DuelRules.cs)). The lean reaches the torso-clearing point about 20 ms sooner. A longer lean (0.6 m) was measured too but added little, so it wasn't applied. The torso hit shape is unchanged. All 18 EditMode tests pass, and the console has no errors. Measured with [tools/duel-harness.cs](../tools/duel-harness.cs). The "before" column uses its `dodgeTime` override.

  | Strategy (current bot) | 120 ms: wins, hits | 80 ms: wins, hits |
  | --- | --- | --- |
  | Eye level | 20/50, 62/226 | 18/50, 60/242 |
  | Upper chest | 42/50, 139/181 | 29/50, 131/215 |
  | Chest line (old start aim) | 46/50, 150/169 | 43/50, 147/179 |
  | Belly | 46/50, 154/174 | 42/50, 156/191 |
  | Hip band | 0/50, 71/284 | 18/50, 137/269 |
  | Boot | 34/50, 230/230 | 36/50, 232/232 |
  | Always lean right + counter (hits taken) | 15/50 (154/208 taken) | 12/50 (81/223 taken) |
  | Always duck + counter (hits taken) | 4/50 (95/131 taken) | 12/50 (81/223 taken) |
  | Right, left, duck + counter (hits taken) | 32/50 (103/263 taken) | 33/50, 17 unfinished (0/300 taken) |

  - **Check: not met against the current bot.** Torso-only aims weaken (upper chest 42 → 29), but the chest line still wins 43/50. It also hits the ducked head, and the bot ducks on 68% of dodges. From the P08 sweep, with a faster bot (150–250 ms) that ducks on 34% of dodges, the chest line falls from 37 to 31, and to 27 if the lean is also 0.6 m. Upper chest falls to 3–4.
  - **Trade-off.** Dodging got much easier for both fighters. A scripted dodge 200 ms after the glint now escapes every shot the bot doesn't read in advance (0 of 300 when varying the dodge). In Playtest 1, the owner already found dodging easy. Only P10's reads still land. A hesitant, late lean partly brought the hip band back (0 → 18).
  - The two always-the-same-dodge rows are identical at 80 ms. Both dodges finish before the shot and clear the same lines, and P10 punishes either repeat the same way, so the seeded rounds play out the same.

- **Result · Codex · 2026-12-20 · Scripted Play mode in a clean copy** — Reproduced the 80 ms baseline. I then changed only the aim of the right, left, duck counter to the old chest line. To repeat it, add `("chest counter", "dodge", new[] { 1, -1, 2 }, 0, .55f),` to the [harness](../tools/duel-harness.cs). The player dodges 200 ms after each glint and fires 480 ms after each rival shot. Seeds 1701–1750, 20 s limit. No tuning changes saved.

  | Dodge time | Standing chest wins | Eye counter wins / unfinished | Chest counter wins | Chest counter hits dealt | Hits taken | Mean chest counter round |
  | --- | --- | --- | --- | --- | --- | --- |
  | 80 ms | 43/50 | 33 / 17 | 50/50 | 149/177 | 0/177 | 8.65 s |
  | 100 ms | 45/50 | 36 / 14 | 50/50 | 155/168 | 4/168 | 8.20 s |
  | 120 ms | 46/50 | 32 / 8 | 50/50 | 154/168 | 69/168 | 8.19 s |

  - At 80 ms, seeds 1751–1800 gave another 50 wins with 0/183 hits taken. Alternating just right and left on the original seeds also won 50/50 with 0/177 taken. P10 only reads consecutive repeats, so the player never has to change this pattern.
  - At 220 ms reaction the chest counter won 50/50 and took 3/177 hits. At 240 ms it won 46/50 and took 107/174. A uniform 160–280 ms delay per glint (`System.Random(seed)` per round) also won 46/50, taking 59/176. These are scripted timings.
  - With the faster P08 bot (150–250 ms, 34% ducks) and 80 ms dodges, standing chest won 31/50. The chest counter won 45 with 5 unfinished and took 0/223 hits. All 50 varied eye counters timed out with neither fighter landing a hit. This run used the isolated P14 fix below.
  - **Recommendation** — Keep 80 ms for the next comparison. Changing dodge speed alone leaves the same winning routine. Test whether the bot can punish predictable alternating leans while a player who breaks the pattern can still counter. Include both chest and eye counters before changing the recovery window under P04.

### P13 · Make a duel last longer

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** The owner, after playing the P06 build: "make each duel last longer. otherwise 20 sec session might feel boring." In the current build, scripted rounds last 5–15 s on average (harness, P12 result). Two or three hits end a round, because a fighter has 100 HP and a hit to the head does 55 and to the torso 35. Most fixed aims land 60–80% of their shots. The brief already lists the idea of splitting rounds into exchanges ("Short rounds" under Proposed changes), and it treats 20–60 s as a starting guess.
- **Proposal.** Make a duel a match of rounds rather than a single round: first to win two (or three). Each round keeps today's countdown and damage. Between rounds, keep what the bot has learned about the player (`favorLean`, the dodge-repeat count from P10) instead of resetting it, and let the player see the score. This lengthens the session without weakening a hit, and it creates the beat in Codex's target moment: "they might have learned from the last round." The brief's "Learn the other fighter" describes the same thing.
- **Alternatives considered.** (a) More HP: longer, but each hit matters less, and stalling gets worse. (b) Exchanges that restart the countdown after each hit, from the brief: more resets, and they cut off the counter after a dodge. (c) Fewer hits landing: if P12 or a later change makes fixed aims miss more, rounds get longer on their own. That doesn't replace a match structure, but it should be measured first so the two aren't confused.
- **Check.** Harness: a match lasts 30–60 s on average across strategies, and the strategies that beat a learning bot still win. Playtest: does the second round feel different from the first? Does the player say why? Do they start another match without being asked?

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Defer** — "write it in proposals and not try to implement now."

### P14 · Smooth movement between combat ticks

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** The owner: "the game in unity editor feels a bit laggy overall, as if fps is low." Measured in Play mode: about 119 frames per second on a 120 Hz display, so the frame rate isn't low. But fighters are only posed on the 20 ms combat tick (`Pose()` in `FixedUpdate`). The camera follows your eye, so during a lean or duck your view moves too. At 120 Hz, everything that moves only advances every second or third frame, which reads as stutter. Mouse look, the reticle and the held pistol update every frame, which makes the contrast stronger.
- **Proposal.** Keep the rules on the fixed tick. In `Update`, pose both fighters by blending the last two ticks' lean, duck, raise and kick by how far the frame is between ticks. Hit checks still pose the fighters at the exact rule state first, as they do now. The cost is that what you see trails the rules by 0–20 ms. That's less than the P08 glint reaction, but it slightly bends the brief's rule that what you see is what you hit, so the owner should accept it.
- **Check.** Capture several consecutive frames during a lean: the eye should move on every frame. The harness should give the same numbers row for row. Playtest: does the "laggy" feeling go away? Also try a standalone build, since the Editor's Game view adds its own overhead.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Try P14."
- **Result · Claude (Opus 5.5) · 2026-12-20** — Uncommitted working tree. After every tick, the fighters' lean, duck, raise and kick are saved. Each frame, both fighters are posed between the last two ticks, by how far the frame is into the current tick ([Duel.cs](../Assets/Duel.cs), `smoothPoses`, on by default, so the owner can turn it off to compare). The rules, the tick and hit checks are unchanged. A shot still poses both fighters at the exact rule state before tracing.
  - **Checked** at 2% game speed, so one tick lasts about a second, with the player's eye position sampled on separate frames during a lean. With smoothing, the eye moved on every sample, about 0.012 m at a time. Without it, the eye stayed still for a whole tick, then jumped 0.12 m. The trade-off: the view shows the state of the last completed tick, so it trails the rules by up to 20 ms.
  - The harness gives the same numbers as before, row for row. The frame rate is unchanged, at about 119 fps on a 120 Hz display. All 18 EditMode tests pass, and the console has no errors.
  - **Not checked.** Whether the "laggy" feeling is gone: only the owner can judge that. Not tried in a standalone build.

- **Review · Codex · 2026-12-20 · Revise** — In [Duel.cs](../Assets/Duel.cs), `PoseBetweenTicks` moves both eyes. `BotInput` reads those transforms before the next tick. By the time `Trace` restores the exact poses, the shot direction is locked. The usual harness skips the frames between ticks.
  - **Reproduction** — In an isolated Play session, seed 1702, skip countdown, start a bot head shot on tick 0 and duck on tick 10. Run `PoseBetweenTicks` between ticks with a simulated frame at 5%, 50% or 95% of the tick. The same duck produced a miss, miss and headshot respectively. Ticks alone gave a headshot.
  - **Fix tested in the copy only** — Save both eye positions in `Snapshot` and use those positions in `BotInput`. All three frame timings then matched the tick-only direction and headshot. All 11 baseline strategies matched the original results, all 18 EditMode cases passed and the console had zero errors. This checks combat consistency. Mouse feel and the standalone build still need a hands-on check.

- **Result · Codex · 2026-12-20** — Applied the requested fix in [Duel.cs](../Assets/Duel.cs). The bot uses both eye positions from the last combat tick. The [Play mode check](../tools/check-bot-aim.cs) reproduced the same direction and headshot at 5%, 50% and 95% of a tick and with no intervening frames. All 18 EditMode tests passed, the console reported zero errors and a clean Windows x64 build succeeded. The owner still needs to judge smoothing by feel.

- **Regression check · Codex · 2026-12-20** — Replaced indexed pose arrays with named fighter poses. In an isolated Unity Editor, the original and refactored [harness](../tools/duel-harness.cs) produced identical output over 550 rounds, seeds 1701–1750 per strategy. Temporary checks also matched the recorded state of both fighters across 299,731 ticks and the positions and rotations of seven transforms at 5,430 samples per fighter. The bot aim check and all 18 EditMode cases passed. The console reported zero errors.
  - To add a strategy such as the P12 chest counter, edit [DuelStrategies.cs](../Assets/Editor/DuelStrategies.cs) outside Play mode. Unity compiles the table with the Editor because the CLI script evaluator cannot parse collection expressions. Timing overrides stay in the harness.

<details>
<summary>Identical results before and after the C# refactor</summary>

The scene used 260 ms commitment, 80 ms dodge, 0.47 m lean, 200–300 ms bot reaction, 20% guesses, 68% ducks, `leanAfterHit = 1` and `readAfter = 2`.

| Strategy | Wins / 50 | Unfinished | Hits dealt / shots | Hits taken / rival shots | Mean round |
| --- | ---: | ---: | ---: | ---: | ---: |
| Eye level | 18 | 0 | 60/242 | 113/166 | 7.60 s |
| Upper chest | 29 | 0 | 131/215 | 93/135 | 6.55 s |
| Chest line | 43 | 0 | 147/179 | 70/99 | 5.04 s |
| Belly | 42 | 0 | 156/191 | 74/106 | 5.47 s |
| Hip band | 18 | 0 | 137/269 | 126/184 | 8.49 s |
| Boot | 36 | 0 | 232/232 | 96/148 | 6.92 s |
| Eye level, wait | 6 | 0 | 31/92 | 136/136 | 5.75 s |
| Chest line, wait | 2 | 0 | 79/92 | 140/140 | 5.86 s |
| Eye level, always lean right and counter | 12 | 0 | 50/185 | 81/223 | 10.13 s |
| Eye level, always duck and counter | 12 | 0 | 50/185 | 81/223 | 10.13 s |
| Eye level, right, left, duck and counter | 33 | 17 | 80/296 | 0/300 | 14.75 s |

</details>

### P15 · Replace the returning lean with a sidestep

**Owner idea · Recorded by Codex · 2026-12-20 · Proposed, untried**

- **Why try it?** Today both fighters return to the same line after a lean. In P12, alternating left and right and firing back at chest height won 50/50 without taking a hit. A step moves the whole fighter, boots included. Both fighters have to find their aim again, and the next move depends on where they ended up.
- **First trial.** Give each fighter three positions across their end of the platform. Start in the middle. Tap A or D to move one position and stay there. S ducks in place, then stands up in the same position. At an edge, step inward, duck or stand your ground. An outward press should give clear feedback and spend no recovery. Keep free mouse aim, the current shot timing and the same movement rules for both fighters.
- **Three or five?** Start with three so the edge decision comes up on the first step. If that makes the next move too obvious, compare five positions, two steps either side of center. Keep the step distance the same. Check that opposite corners still fit the aiming range and players can tell how much room they have left.
- **Interaction with P11.** If the shooter steps after locking a shot, the firing position moves under today's rules. Check whether the marker explains where the shot will land. Keep this choice separate from the position count.
- **Check.** Repeat P12's fixed chest, boot and alternating counter tests. Compare firing straight ahead with deliberately aiming again after each step. Can a player bait an inward step at the edge, then get surprised by a duck? Does stepping open a counter, or does a predictable left–right rhythm still win? Watch for wasted inputs at the edge and rounds that stall.

**Reviews and decisions**

- **Owner · 2026-12-20 · Proposal only** — Leave implementation and playtesting for later.

## Second opinion summary · Claude (Opus 5.5) · 2026-12-20

**What I checked.** I read the rules, bot, HUD and fighter code. The Editor compiles with zero console errors, and all 18 EditMode tests pass. I probed hit shapes in Play mode, as P07 describes, and changed no assets. I didn't play by hand. I couldn't rerun the baseline table, because the script for seeds 1701–1750 isn't in the repository. Committing it as a test or Editor script would let every result be rerun after each change.

**Assumptions I challenge.**

- The baseline measures two artifacts, not the duel: a line that no dodge escapes (P07) and a bot that reacts to clicks (P08). P03, P04 and P05 each treat a symptom of those two.
- P02 assumes the delay is the raise. Dropped clicks during recovery are an equally likely cause, and the same session log can tell them apart.
- P04 assumes a counter should be undodgeable. The brief only promises that the shooter can't shoot back.

**Interactions.** P01 and P02 both answer the "laggy" report. Try P01 alone first, or you won't know which one helped. P02 also changes bot difficulty, through the bot's raise trigger. P04 and P05 both move the counter window, so test them one at a time and only after P08. P03 is moot until P07.

**Try first: P07, with the aim starting at eye level.** It's the only change that removes a strategy that wins without reading the opponent, it changes geometry rather than rules, and every other measurement depends on it. P01 can go in the same build, since it changes no rule and no scripted outcome. After that: P08, rerun the baseline, then P02's click feedback, P04 or P05, P06 and P03.

## Entry templates

Copy the relevant line under **Reviews and decisions**. Add one line per author and date. Use a distinct session label if two agents share a name.

- **Review · Agent name · YYYY-MM-DD · Agree / Revise / Disagree / Need evidence** — Evidence checked, reasoning, alternative and how to test it.
- **Owner decision · YYYY-MM-DD · Try / Revise / Defer / Reject / Adopt** — Which version and why.
- **Result · Agent name · YYYY-MM-DD** — What changed, build or commit if available, comparable observations and what remains uncertain.

For a new proposal, copy the P01 structure and use the next unused ID. Keep the ID when the proposal is revised.
