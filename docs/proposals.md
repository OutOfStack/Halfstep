# Halfstep gameplay review log

The [game brief](game-brief.md) records the design. This file is where we discuss specific changes before trying them. Start with the [six playtest questions](game-brief.md#what-to-watch-for).

## How we work

1. **Proposer** — Give each change a permanent ID. Sign it, describe what happened, suggest one experiment and say how to judge it.
2. **Reviewer** — Check the evidence and form your own opinion. Append a signed review under the relevant ID. Preserve earlier entries, even if you disagree. Say whether you played, inspected the code or relied on the reported results.
3. **Project owner** — Choose what to try, revise, defer or reject. Either agent can record your explicit decision here. Agreement between agents alone leaves a proposal open.
4. **Implementer** — Implement the chosen version, record what changed and compare the result with the baseline. Update the brief when the owner adopts a change. Keep an unsuccessful experiment in the log so we know what we learned.
5. **Status** — Update the [status table](#status) when recording a decision or result. Only the owner can accept or reject a proposal. The table takes precedence over earlier entries, which keep their original wording.
6. **Reopening** — Skip closed proposals in routine reviews. When the owner asks to revisit one, keep its ID, append a dated note describing what felt off and mark it **Testing**. Limit the review to the affected behavior.

### Prompt for a second opinion

> Read docs/game-brief.md and docs/proposals.md. Review the open proposals independently. For each one, append your name, date, verdict, reasoning and any alternative or test under its ID. Challenge the assumptions and flag interactions between proposals. Distinguish your own observations from the reported playtest. Finish with the one change you'd try first and why. Edit only docs/proposals.md and leave owner decisions open.

## Status

**32 accepted · 3 rejected · 3 open** as of 2026-12-28. The decisions cover the versions in the table. Earlier reviews and experiments below preserve their original wording.

**Delegated decision · Codex · 2026-12-24.** The owner tried the build, found it satisfactory and delegated the readiness decision. Accept P31–P34 for the offline duel with matching equipment. Keep the current damage values. The pistol rewards a precise headshot. The shotgun can reach the same 40 damage across several body parts and still deal partial damage when part of the spread misses. The [mixed equipment results](#muted-weapon-comparisons) favor the shotgun when both fighters aim low. Recheck that matchup before allowing independent weapon choices.

**Owner decision · 2026-12-23 · Recorded by Codex.** Accept P02, P05, P09, P11 option A, P16's single stim and P20 including movement memory across rematches. Reject P04's extra movement delay after a miss. This closes P01–P30. Other skills, stamina and ammunition remain deferred.

**Owner decision · 2026-12-23 · Recorded by Codex.** Accept the current playable versions of P22–P30 together. The scope column identifies the accepted behavior. Earlier experiments and alternative settings remain in the history. P02, P05 and P09 still cover pistol timings separately.

**Owner decision · 2026-12-22 · Recorded by Codex.** Apply the previous review's recommendations. Accept P01, P06, P07, P08, P10, P13, P14, P18 and P19 alongside P15 and P17. Reject P03's one-dodge odds flip and P12's faster lean as a balance fix. Keep P09, P16 and P20 open for the three [balance experiments](#balance-experiments). Those measurements preceded the [removal of P03 and P12](#removal-of-p03-and-p12).

| ID | Proposal | Status | Scope |
| --- | --- | --- | --- |
| P01 | Keep the crosshair centered | Accepted | Separate marker shows the committed shot |
| P02 | [Shorten the pistol raise](#p02--shorten-the-pistol-raise) | Accepted | Both fighters raise the pistol in 100 ms. |
| P03 | Flip the bot's dodge preference after a hit | Rejected | Removed. The bot still learns the player's movement |
| P04 | [Delay movement after a miss](#p04--give-a-missed-shot-a-brief-opening-for-a-counter) | Rejected | The extra 300 ms delayed movement without improving the usual counter. |
| P05 | [Shorten recovery](#p05--test-faster-recovery-separately) | Accepted | Set pistol recovery to 750 ms for both fighters, hit or miss. |
| P06 | Explain hits and near misses | Accepted | Keep tracers, impacts and hit labels |
| P07 | Dodge clears the center line | Accepted | Keep the hit shapes and eye-level starting aim |
| P08 | Bot reacts to the glint | Accepted | The early guess rate can still change |
| P09 | [Shorten commitment](#p09--shorten-the-commitment-to-260-ms) | Accepted | Set commitment to 260 ms for both fighters. |
| P10 | Make dodge direction matter | Accepted | Repeated dodges are punishable. P20 covers free movement |
| P11 | [Show how movement shifts a shot](#p11--decide-whether-your-own-dodge-moves-your-committed-shot) | Accepted | Option A only. Keep the shot direction locked as the muzzle moves. Connect the original aim diamond to the live amber cross. |
| P12 | Clear the torso sooner during a lean | Rejected | Restored 120 ms leans. Ducks and steps still take 80 ms |
| P13 | Make a duel last longer | Accepted | First to three with a visible score and draw replays |
| P14 | Smooth movement between combat ticks | Accepted | Keep hit checks on combat ticks |
| P15 | Sidestep, stay in place and duck | Accepted | Keep lateral movement and ducking |
| P16 | [Stim injector](#p16--add-a-strategy-layer) | Accepted | One charge per fighter per match restores up to 20 HP over one second. The player chooses when to inject. |
| P17 | Off-hand shield | Accepted | On by default. G toggles it |
| P18 | Move freely along a line | Accepted | Held A/D is the default. Speed is tunable |
| P19 | Hide the rival's aim height | Accepted | Keep lateral information and leave height uncertain |
| P20 | [Bot reads free movement](#p20--bot-reads-free-movement) | Accepted | Predict repeated responses and retain movement memory across rematches. F or G clears it. |
| P21 | [Standing head and belly fire](#p21--standing-head-and-belly-fire) | Accepted | Implemented lower shield coverage, less predictable guarding and a shorter bot pause after recovery |
| P22 | [Dodge and counter](#p22--dodge-and-counter) | Accepted | Strafe from center to edge in 260 ms. The bot sometimes aims lower after an evasion. |
| P23 | [Aim against early ducks](#p23--aim-against-early-ducks) | Accepted | Aim at standing chest height against an early duck and keep learned predictions. |
| P24 | [Lower pistol damage](#p24--lower-pistol-damage) | Accepted | [Current damage table](game-brief.md#first-playtest). Two headshots leave 20 HP. |
| P25 | [Feint before commitment](#p25--feint-before-commitment) | Accepted | One feint per fighter per round. [Drawing the bot's shield](#p25--reward-for-drawing-a-defense) spends its planned guard. |
| P26 | [Lean while strafing](#p26--lean-while-strafing) | Accepted | Lean independently while standing or moving in free movement. |
| P27 | [Remember one early trigger press](#p27--remember-one-early-trigger-press) | Accepted | Queue one shot in the last 150 ms of recovery. |
| P28 | [Shield cooldown on partial raises](#p28--shield-cooldown-on-partial-raises) | Accepted | Only a full raise costs cooldown. Retry partial raises immediately. |
| P29 | [Raise the shield out of a duck](#p29--raise-the-shield-out-of-a-duck) | Accepted | Start guarding immediately while standing up. Keep dodge recovery. |
| P30 | [Bot response to rapid fire](#p30--bot-response-to-rapid-fire) | Accepted | Gradually shorten the bot's wait, favor sideways dodges and guess more often. Keep normal glint reactions. |
| P31 | [Longspur revolver](#p31--longspur-revolver) | Accepted | Redesigned model for both fighters, distinct report, six shots and a 1.8 s automatic cylinder swap. |
| P32 | [Rattler shotgun](#p32--rattler-shotgun) | Accepted | Two seven-pellet blasts, 2 s reload. Rivals duck on at most 12% of shotgun dodges. Glint reaction stays at 200–300 ms. |
| P33 | [Weapon rotation](#p33--weapon-rotation) | Accepted | R cycles fixed weapons and rotation. Both fighters get the same weapon each round. |
| P34 | [Quick Hands](#p34--quick-hands) | Accepted | T trades the stim for one accelerated recovery or reload per match. |
| P35 | [Shared loadout screen](#p35--shared-loadout-screen) | Accepted | Preview weapons and choose a fixed gun or rotation, skill and shield setting for both fighters. |
| P36 | [Bounty Run](#p36--bounty-run) | Testing | Three contracts, travel, the Warden, gear and banked scores. Standalone duels remain available. |
| P37 | [High Noon](#p37--high-noon) | Testing | Two-player private rooms, shared equipment, first to three, rematches and a running score. |
| P38 | [Bot difficulty and shared rules](#p38--bot-difficulty-and-shared-rules) | Testing | Easy or Standard for bots. Show who controls gear and when the host can edit it. |

### P38 · Bot difficulty and shared rules

**Codex · 2026-12-28 · Owner approved a trial.** The owner often couldn't clear all three contracts and found the private lobby's shield control ambiguous. Standard preserves the existing bots. Easy adds up to 38 cm of horizontal aim error sampled once per target, adds 200 ms to the bot's decision time and multiplies the chance of anticipating a raise by 0.35. No changes to player timing, damage, shared shield rules or the network protocol.

**Muted comparison with 3c6f122.** The [duel harness](../tools/duel-harness.cs) reproduced the full Standard report for 14 pistol strategies, 50 single rounds each, seeds 1701–1750, 20 s combat cap. Chest aim with right, duck, left and re-aim went from 17/50 on Standard to 42/50 on Easy. Across all strategies the cap caught 0/700 Standard and 41/700 Easy rounds. Some stationary tactics became strong on Easy, including upper chest at 43/50.

**Scripted pistol checks.** [Against each rival](../tools/check-difficulty.cs), resetting memory for each seed, the player won 29/50 versus Rust Jack, 15/50 versus Sable and 14/50 versus the Warden on Standard. Easy gave 50/50, 40/50 and 46/50 respectively. All rounds finished. The player tracked every 160 ms, tried firing every 220 ms, ducked on alternate shots and feinted against the Warden.

In full runs with the same tactic, seeds 1701–1720, fixed pay, stim and no purchases, Standard lost all 20 at Jack. Easy cleared 15/20 and lost five at Sable. With smaller Easy aim errors of 28 and 33 cm the script cleared 4 and 8 runs. These are scripted comparisons. Check whether a human can finish Easy and still needs to read each opponent.

**Menus.** Verified preview cancellation, saved difficulty, guest read-only controls, host editing before ready and after cancellation, and a guest ready reset on a shield change over a local LAN connection on one PC.

### P37 · High Noon

**Codex · 2026-12-25 · Owner approved implementation.** [How to play](game-brief.md#high-noon). Claude recommended private matches before expanding the roster. Its networking review flagged timing drift, stalls and disagreement over borderline shots. Both players send simultaneous inputs at the combat tick rate. Each sees their local movement immediately through prediction. The host resolves all pellets against confirmed poses and the guest uses those results for damage.

**Muted playtest · Codex and two guest agents.** Cinder hosted separate Windows review players on one PC. Two agents ran Juniper as Sable, using scripted commands through the live duel. Each pair played a first-to-three match with rotation and stim, then a rematch with Quick Hands. Juniper won all four matches 3–0. Both clients agreed on final HP and score in every round. The LAN run matched all 134 recorded events. A separate [relay](../tools/HighNoonRelay/README.md) run with 50 ms added in each direction measured 111–128 ms round trip and matched all 77 events, allowing either order for two misses on the same tick. The check covered feints, shields, movement, reloads and both skills. These were scripted opponents with different tactics, so the scores alone say little about host advantage.

**Editor checks.** Joined a separate host through the delayed relay. Ducking after 51–57% of commitment produced matching shotgun damage and pellet counts on all six shots. Verified the 0–1 series score, rematch with a skill change, exit to the loadout and an invalid relay URL. The EditMode suite includes simultaneous lethal shots with 120 ms simulated round trip and a drawn round advancing rotation. The offline Bounty Run check still completed in 24 rounds with 113/115 hits.

**Cross-platform play.** The owner confirmed playing High Noon between a Windows PC and a MacBook. The exact build revisions and host direction were not recorded.

**After the network fixes in [PR #10](https://github.com/OutOfStack/Halfstep/pull/10).** Two muted Windows players on one PC played a scripted first-to-three match through a local relay with 50 ms added each way. They alternated who advanced first, waiting 0.6 and 3 seconds at each recap. Both rotated from pistol to revolver to shotgun, agreed on all 36 events in order, final HP each round and the guest's 3–0 win, then returned to the lobby. Observed round-trip times ranged from 111 to 126 ms.

**Further checks.** Swap hosts, compare close dodges and watch for voluntary rematches over a real internet route with jitter and packet loss. Keep Bounty Run equipment out of private rooms.

### P36 · Bounty Run

**Codex · 2026-12-24 · Owner approved implementation.** [Rules and payouts](game-brief.md#bounty-run). Claude's design review suggested reducing pay for a narrow high-stakes win and scoring the unspent bank. This keeps the final wager meaningful and lets a player recover after one loss.

**Muted Play mode checks.** The [campaign check](../tools/check-bounty.cs) uses real combat ticks, aiming the Rattler 0.69 m below the rival's current eye, firing when ready, moving after 48% of commitment and mixing in a duck. It buys Flash Coil and Double Bluff and feints against the Warden. Seeds 1719–1722 all cleared with six match wins each. The runs lasted 169–203 seconds of countdown and combat, excluding travel, menus and results. Seed 1719 landed 82 of 83 shots in 19 rounds. Rotation at a 0.68 m drop and 42% reaction point cleared 6–1 in 262 seconds on seed 1719. This reinforces the [existing low-aim concern](#muted-weapon-comparisons). No weapon changes were made. Check ordinary human duration and difficulty separately.

The regular [duel harness](../tools/duel-harness.cs) on the default standalone pistol still produced 17 wins in 50 with the right, duck, left and re-aim script. An additional scripted UI pass exercised both payouts, the shop, a boss guard spent on a feint, the summit, failure, replay and abandoning a run. The best-score preference was restored after automation.

### P35 · Shared loadout screen

**Owner decision · Accepted · 2026-12-24 · Recorded by Codex.** Keep the [loadout screen](game-brief.md#controls-and-hud) before the countdown. Press L to reopen it. Start Duel applies the choices to a fresh match. Esc returns without applying edits. Independent loadouts remain deferred.

**Showcase verification · 2026-12-24.** The rival selector keeps the same equipment on both sides. On the working tree at `32e9198` plus the showcase changes, Sable's first strafe continued past aim lock. Moving her stride between shots kept P11 intact. Against an idle target in [50 seeded openings per gun](../tools/check-rivals.cs), pistol and revolver hits rose from 33 to 50. The shotgun hit all 50 in both runs. Rust Jack hit all 50 with each gun.

The [muted harness](../tools/duel-harness.cs) used pistols, free movement, shields and stims, 20 ms ticks, and seeds 1701–1750 per strategy with one memory reset per 50 rounds. Unfinished rounds fell from 3/700 to 0/700. The largest change was the stationary chest-line script. Its wins fell from 32/50 to 3/50, hits from 217/331 to 145/287, hits taken rose from 178/280 to 194/267 and mean time fell from 7.11 to 6.45 seconds. Re-aiming after right, duck and left won 12/50 against Sable and 17/50 against Jack. These scripts omit player feints, shields and independent leans. They measure repeatability and weaknesses, not human difficulty.

### P31 · Longspur revolver

**Owner decision · Try · 2026-12-24.** Give both fighters a second weapon with its own model, animations, recoil and firing mechanics. Keep the pistol available. A loadout screen comes later.

**Trial · Codex.** The revolver trades a longer commitment and recovery for higher damage. Three unhealed torso hits finish a round. Two headshots leave 4 HP. See the [weapon comparison](game-brief.md#controls-and-hud) for the settings. The hammer pulls back as the weapon rises. The cylinder advances one chamber per committed shot. The trial keeps unlimited shots, the original inputs and the same shot buffer.

**Muted Unity comparison · Codex.** The [standard harness](../tools/duel-harness.cs) ran 50 rounds per strategy with seeds 1701–1750, free movement, shields and stims. All 14 pistol summaries matched the pre-change baseline. Each side used the same weapon. Every round finished.

| Across 14 strategies | Pistol | Revolver |
| --- | ---: | ---: |
| Scripted player wins | 138/700 | 74/700 |
| Player hits / shots | 1,809/3,746 | 1,077/2,942 |
| Rival hits / shots | 2,735/3,780 | 2,312/3,088 |
| Mean round excluding countdown | 7.69 s | 7.30 s |

The longer warning gives the bot more time to evade predictable shots. Fixed eye-level aim fell from 21 to 3 wins in 50 rounds. Fixed belly aim rose from 13 to 15. The standard scripts mostly stand still or react to the glint.

In a separate first-to-three comparison, a moving script won 61/100 pistol matches and 66/100 revolver matches. A temporary 310 ms revolver setting won 69/100. All matches finished. Keep the more distinct 350 ms trial for now. At 50 Hz the shot fires 18 ticks (360 ms) after the glint. Recovery takes exactly 45 ticks (900 ms) after correcting a rounding error that added one tick.

The moving script aimed at the chest with up to 12 cm error per axis, tried to fire every 200 ms, reversed every 14–40 ticks and ducked every 50–110 ticks after an initial 25–84 ticks. Seeds were `2392101 + 100 × match index + round index`, starting at zero. Bot memory reset every five matches. Check whether the player recognizes a counterattack opportunity after a revolver miss.

**Owner request · 2026-12-24 · Codex.** Give the revolver its own sound and reload after six shots for both fighters. The sixth shot now starts a 1.8 s two-handed cylinder change in place of recovery. The rival's reload is called out on screen. Watch whether moving during the reload keeps the player involved and whether the hand stays clear of the crosshair. The original pistol still deals 40 head and 25 torso damage.

**Owner decision · Redesign accepted · 2026-12-24 · Recorded by Codex.** The original Longspur looked too much like the pistol. Keep the [new model](art-and-assets.md#longspur-revolver) with its round barrel, exposed fluted cylinder, high hammer and curved walnut grip in the preview and on both fighters. Combat values stay unchanged.

### P32 · Rattler shotgun

**Trial · Codex · 2026-12-24.** The owner asked to try a third gun. Claude CLI suggested two barrels, a fixed center pellet and a hexagon of six outer pellets at 2.1°, with the same raise, glint and ordinary recovery as the Longspur. After blast two, the barrels open and the off hand loads a pair of shells. Each pellet can miss, hit or be blocked independently.

**Review · Claude CLI, summarized by Codex.** Test torso targeting before changing timings. Compare stationary belly fire with varied movement and check mixed weapons with the same policy on both sides. Claude reviewed the numbers and suggested experiments. Codex ran the simulations.

**Result · Codex.** With 6 damage per pellet, fixed belly fire won 132 of 200 rounds. Removing the bot's 40% chance to aim at the head dropped that to 101. Widening the ring to 2.6° raised it to 111 and increased hip wins from 68 to 114. At 2.1° and 42 cm below eye level, belly fire won 96. The trial keeps that aim and gives the center pellet 10 damage and the others 5 each. Belly fire then won 91/200 and hip fire 62/200. All used seeds 1701–1900. Test whether a centered blast feels sufficiently different from a grazing hit.

**Reopened · Codex · 2026-12-25.** The owner asked why low aim worked so well in [Bounty Run](#p36--bounty-run). A hit can be a single pellet. Against Rust Jack the stationary belly script hit 175/179 blasts and won just 19/50 rounds. With a well-timed dodge, even aiming at a fixed point 69 cm below the starting eye won 43/50. Tracking alone doesn't explain it.

**Cause.** Bots normally choose a duck on 68% of dodges, falling to 24% at full rapid-fire response. A full duck lowers the eyes by 52 cm. A shot locked 80 cm below standing eye level now passes 28 cm below the eyes, through the upper body. In the 80 cm baseline, 639 of 1,201 blasts caught a bot more than 60% ducked and averaged about 37 of 40 damage. At 42 cm a full duck can take the head under the center pellet.

**Muted Unity trials · Codex.** [Replay the round comparison](../tools/shotgun-aim.cs) from a fresh muted loadout. Each cell below shows **round wins out of 300** and **campaign clears out of 50**. Columns measure aim below the rival's current eye. Each row uses the same seeds and player actions. Only bot dodge selection and the time bots wait after the glint varied.

| Bot response to the Rattler | 42 cm, chest | 69 cm | 80 cm |
| --- | ---: | ---: | ---: |
| Live, 200–300 ms | 110 / 1 | 274 / 50 | 285 / 50 |
| Cap duck choice at 12%, 200–300 ms | 204 / 50 | 214 / 49 | 201 / 48 |
| Same cap, 160–240 ms | 166 / 31 | 157 / 42 | 161 / 34 |

Rounds used seeds 4101–4200 per rival, resetting memory every 50 rounds. Fire when ready, move at 48% of commitment, duck every third response, use the normal skill policy and feint against the Warden. The campaign sweep repeated the [standard route](../tools/check-bounty.cs) on seeds 1719–1768 with Flash Coil and Double Bluff. The intermediate 180–260 ms cap trial cleared 42, 48 and 45 runs respectively. The 160–240 ms version still hit 1,417/1,473 blasts at 80 cm, but damage per blast including misses fell from about 29 to 21, close to chest aim.

**Alternatives.** On seeds 1701–1750 against Jack, tightening spread from 2.1° to 1.5° left 37/50 wins at 80 cm and 42/50 at 115 cm. Cutting limb damage to 5 center and 2 outer left 45/50 at 80 cm. It also cut the Rattler from 105 to 36 wins in 200 side-swapped matches against the revolver at 55 cm. With live damage the Rattler won 85/200 when only it aimed at 80 cm and 130/200 when both did. Those mixed-weapon simulations used identical scripted movement on both sides without the rival AI. Independent loadouts still need their own check.

**Review · Claude CLI, summarized by Codex.** Claude reviewed the setup and numbers, suggested measuring damage per blast and testing fixed aim, then recommended the cap alone. It warned that faster reactions tuned to perfect tracking could punish ordinary play and that frequent strafes could become predictable.

**Follow-up · Codex.** Repeated the campaign sweep with up to 12 cm of horizontal and vertical aim error, firing 80–200 ms after becoming ready and moving at 42–74% of commitment. These delays belong only to the simulated player. In column order above, the live game cleared **0, 44 and 50** runs out of 50. The cap alone cleared **16, 17 and 11**. Faster reactions plus the cap cleared only **0, 1 and 2**. Human difficulty remains unmeasured.

**Recommended trial · Codex.** Cap the chance of choosing a duck at 12% when evading a shotgun blast. Use the existing lateral movement and lean choices otherwise. Keep the 200–300 ms glint response, weapon stats and input timings. Check whether players can predict the next sidestep. All overrides were temporary. The original seed 1719 campaign check still passed in 19 rounds with 82/83 hits.

**Delegated decision · Accepted · Codex · 2026-12-25.** The owner authorized implementation and delegated the verdict. Keep the 12% cap alone. It applies after the bot accounts for firing rhythm and only while the Rattler is active. The live code reproduced all 2,700 rounds of the comparison above on the Bounty Run working tree at `af722f0`. Chest and low aim won 204 and 201 of 300 respectively. The 69 cm aim won 214. That closes the large advantage without speeding up the bots.

**Regression checks.** All 162 EditMode tests passed. The muted [duel harness](../tools/duel-harness.cs) completed 14 strategies × 50 rounds per weapon on seeds 1701–1750. All pistol and revolver results matched the baseline. Stationary shotgun belly fire dropped from 19 to 7 wins despite hitting 191/194 shots, while chest fire at 55 cm rose from 4 to 15. The [campaign check](../tools/check-bounty.cs) cleared seed 1719 in 24 rounds with 113/115 hits in 258.7 s, including countdowns. The simulations measure outcomes and leave human perception of sidestep predictability untested.

### P33 · Weapon rotation

**Trial · Codex · 2026-12-24.** The owner asked to try changing weapons each round. R selects a fourth mode that cycles pistol → revolver → shotgun on both sides, including after a draw. Starting a new match restarts the sequence. A skill charge still lasts one match. Check if the countdown gives enough warning and whether the player saves a skill for a particular weapon.

### P34 · Quick Hands

**Trial · Codex · 2026-12-24.** The owner invited a skill experiment. Claude CLI proposed trading the stim for faster handling. T switches both fighters. E doubles recovery or reload speed for up to 600 ms once per match. It leaves the warning and shot timings alone. The bot spends it at the start of a reload or when the rival has at most one ordinary torso hit left. The round log records activation. Check if taking an earlier countershot is worth giving up healing. Keep the stim as the default.

### Muted weapon comparisons

**Codex · 2026-12-24.** Unity SampleScene, working tree on `a01ed9f`, 20 ms combat ticks, free movement and shields. The [standard harness](../tools/duel-harness.cs) used seeds 1701–1750 per strategy. All 14 pistol summaries matched the original baseline. The [moving script](../tools/weapon-matches.cs) played 200 first-to-three matches per selection with the P31 seed and movement schedule. Each side got the same equipment. All final runs finished.

| Weapon | Standard wins with stim | Player hits/shots | Bot hits/shots | Mean round | Moving wins with stim | Moving wins with Quick Hands |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Pistol | 138/700 | 1,809/3,746 | 2,735/3,780 | 7.69 s | 122/200 | 126/200 |
| Longspur with reload | 66/700 | 1,059/2,888 | 2,322/3,074 | 7.30 s | 135/200 | 138/200 |
| Rattler | 36/700 | 1,613/2,431 | 2,650/2,693 | 7.55 s | 90/200 | 93/200 |
| Rotation | — | — | — | — | 118/200 | 132/200 |

Shotgun hits include single-pellet grazes. The moving script averaged 16.99 damage per blast before capping at remaining HP. In the initial flat-damage, head-aim version it won 127/200 moving matches and two of 700 standard rounds reached the 20 s limit. The current bot punishes standing still much more than the pistol bot. The scripted skill policy used the stim just 8 times in 200 moving shotgun matches versus the bot's 125. Avoid inferring skill strength from those wins alone.

**Reload hit-zone fix · Claude · 2026-12-24.** The table above predates this fix. Reloading used to turn only the rival's arms, so a hit on the player's arm could count as a torso hit. Both rigs now turn alike, confirmed by the [reload check](../tools/check-reload.cs). I reran the moving script with stims and the same 200 seeds. The Longspur won 144 (was 135) and the Rattler 92 (was 90), with every match finished. I didn't rerun the standard harness, Quick Hands or rotation.

**Mixed equipment experiment · Codex.** A temporary simulation paired the combat rules and scene hit zones at 6 m with identical moving policies, alternating sides over 100 seed pairs per matchup. Both aimed 55 cm below eye level with up to 12 cm error, pressed fire every 10 ticks with independent offsets, moved and ducked as above and used stims. No shield, lean or feint inputs. Seeds started at 7290100 and 9247000, plus 100 per pair and the round index. This comparison bypassed the adaptive bot. The playable modes still use matching equipment.

- In the first 200 matches per pairing, a flat 6 per pellet gave the shotgun 117 wins against the revolver and 113 against the pistol. A flat 5 reduced those to 64 and 57. With 10 at the center and 5 on the ring, the shotgun won 104 and 105.
- Across both seed sets with the current settings, the pistol won 193/400 against the revolver. The shotgun won 212/400 against the revolver and 211/400 against the pistol.
- **Open risk.** With both sides aiming 80 cm low in the first seed set, the shotgun won 134/200 against the revolver and 140/200 against the pistol. This favors a low target shared by standing and ducking poses. Test independent aim policies before enabling mixed loadouts.
- With equal weapons and different skills, Quick Hands won 103/200 pistol, 108/200 revolver and 110/200 shotgun matches against the stim in the first seed set. These small differences are provisional.

## Pistol timing trials

**Codex · 2026-12-22 · Muted Unity Play mode.** Keep the current timings for now. I tested P02, P04 and P05 separately using temporary versions of the [duel harness](../tools/duel-harness.cs). The game defaults stayed unchanged. **Claude CLI** proposed the rapid-fire and counter comparisons, then independently reviewed the first 50-match results. Claude also advised against adopting any of the three. I ran the simulations and follow-up checks. Neither review measures human input feel.

Each cell gives **match wins out of 200**. Times in parentheses are median match lengths including countdowns. Each match used free movement, shields and stims, with bot memory cleared every five matches. Round seeds were `1701 + 100 × match index + round index`, both indices starting at zero. No match hit the 60 s per-round limit.

| Change from current build | Fire when ready | Click 5 times/s | Dodge and counter |
| --- | ---: | ---: | ---: |
| Current | 188 (25.9 s) | 179 (31.5 s) | 200 (47.2 s) |
| P02 · 100 ms raise | 191 (24.2 s) | 192 (24.7 s) | 200 (44.0 s) |
| P04 · 300 ms delay after missing | 188 | 179 (31.5 s) | 200 |
| P05 · 850 ms recovery | 195 (23.5 s) | 187 (27.7 s) | 200 (48.9 s) |

Both firing scripts stood still, tracked sideways and alternated head and belly aim. The counter script moved 200 ms after the glint, ducking one third of the time and otherwise reading the horizontal marker. It tracked the chest and clicked 480 ms after the rival fired. P04's ready-fire and counter runs were split into 50 and 150 matches. Each batch matched its control, so no pooled median is reported.

**Sensitivity check.** With up to 12 cm of aim error on each axis, 160–260 ms dodge reactions and 400–560 ms counter delays, the counter won 93/100 at baseline, 91 with P02, 93 with P04 and 90 with P05. Five clicks per second with the same aim error won 80, 86, 80 and 88 respectively. Precise scripts make both strategies look very strong. The next comparison should test why standing still and alternating targets works so well before speeding up the pistol.

## Removal of P03 and P12

**Codex · 2026-12-22.** At the owner's request, removed the change in dodge odds after a hit and restored the original 120 ms returning lean for both fighters. The [harness](../tools/duel-harness.cs) now separates `leanTime` from `dodgeTime` (80 ms ducks and fixed steps). Free movement still takes 200 ms from center to edge.

**Muted regression check.** I ran 14 strategies × 50 rounds with shields and stims on, seeds 1701–1750, and a 20 s combat limit. Before cleanup I tested all three movement modes with the odds flip on and off. After cleanup I tested the three defaults and repeated leans with an 80 ms override. At matched timings, all 42 strategy rows exactly reproduced the old flip-off results. All 56 EditMode tests and the render timing check passed.

- In free movement, removing the flip changed fixed boot aim from 4 to 14 wins and belly aim from 35 to 37 out of 50. Alternating left and right with chest re-aim stayed at 4/50.
- With the flip off, alternating leans with chest re-aim took 0 hits in 265 shots at 80 ms and 98 in 260 at 120 ms. It still won 50/50 at both speeds. The returning lean remains a comparison mode.

## Balance experiments

**Codex · 2026-12-22 · Muted Unity Play mode.** Keep the current 200 ms travel time, bot memory across rematches and manual stim for now. I ran temporary variants of the [duel harness](../tools/duel-harness.cs). No tuning or scene changes were saved. The results describe scripts with precise tracking. They cannot establish how the controls feel.

### Movement · P09 and P18

Match wins out of 200 per cell. Both fighters moved at the listed speed. The middle two columns use identical duck rolls and avoid pressing outward at an edge. Only the marker reader reacts to the rival's horizontal aim.

| Center to edge | Random | Avoid edges | Read marker | Alternate left/right |
| --- | ---: | ---: | ---: | ---: |
| 200 ms | 105 | 151 | 167 | 2 |
| 170 ms | 112 | 154 | 177 | 5 |
| 140 ms | 157 | 192 | 194 | 30 |

At 140 ms, simple edge awareness already won 192/200. At 200 ms the marker added 8 percentage points over edge awareness. At 170 ms it added 11.5 points. After adding aim and counter timing errors, the gains were 10, 5.5 and 2 points at 200, 170 and 140 ms respectively. The middle speed had no consistent advantage. Keep free movement and use 200 ms as the control.

### Bot memory · P20

Resetting memory every match versus carrying it through five matches changed the alternating script from 13 to 2 wins out of 200. The marker reader went from 173 to 167. Switching from alternating to random after round one went from 116 to 121.

**Can you recover after the bot learns your habit?** In a separate paired test, each script alternated for a whole match and the first round of the rematch. All three lost that opening round on the same 68 of 100 seeds. Continuing to alternate won **0/68** of those rematches, switching to random won **26/68**, and reading the marker won **53/68**. Keep the memory for now. This checks adaptation across one rematch, leaving much longer sessions open.

### Stim strategy · P16

Match wins out of 200 per cell with fresh memory each match. Each policy waits for an eligible opening after a rival shot. The bot always takes the first opening.

| Player strategy | First opening | At 55 HP or less | Rival has 2 wins | Only at 2–2 | Never |
| --- | ---: | ---: | ---: | ---: | ---: |
| Random | 113 | 110 | 106 | 110 | 95 |
| Alternate first round, then random | 116 | 124 | 127 | 130 | 116 |
| Read marker | 173 | 172 | 165 | 171 | 167 |

Saving for 2–2 helped the switching script here. In another 100 matches with different seeds and five-match memory, that script won 43 times saving versus 44 spending immediately. No spending rule consistently won. Keep manual timing and the existing bot policy. The tests compared safe openings only.

**Second opinion · Claude CLI · summarized by Codex.** Claude reviewed the first batch of results and recommended keeping 200 ms, memory and the bot's current stim policy. It flagged perfect re-aim and sensitivity to a single tick. I followed up with a second seed set, a midpoint speed, a controlled comeback test and the aim-error comparison above.

<details>
<summary>Method and checks</summary>

- Free movement, shields enabled, first to three, 260 ms nominal commitment, 60 s combat limit per round. Scripts never guarded. All 14,100 match runs finished, including repeated controls and training matches. No audio assertions or console errors. The Editor's mute and auto-tick settings were restored.
- Round seed = base + 100 × match index + round index. Main comparisons use 100 matches each at bases 1701 and 31701. Movement runs reset memory every five matches. The follow-up stim run used base 61701. Comeback runs used 100 two-match sessions at base 81701 per strategy.
- Reaction varied uniformly from 8 to 13 ticks (160–260 ms) per shot using a separate random stream. Random chooses left, right or duck uniformly. The edge-aware script reverses outward moves at the boundary. The reader moves away from an offset amber tick and can stay at the edge if the rival leads inward. Both otherwise use the same choices. Direction presses last one center-to-edge travel time. Aim tracks horizontal position and counters at chest height after 24 ticks. The error check added independent horizontal and vertical offsets of ±10 cm, uniform per shot, and 19–29 ticks to counter. These ranges are sensitivity checks, not measured player inputs.
- Fixed-delay probes used 50 matches per condition at 160, 180, 200, 220 and 240 ms. At 140 ms travel and 160–180 ms reaction, the marker reader took hits on only 2% of shots. The 200 ms travel control was sensitive to the last tick, dropping from 50 wins at 220 ms delay to 12 at 240 ms. The standing belly control won 35/50 at 200 ms travel and 30/50 at 140 ms. With aim error it won 59/200 and 58/200.
- Approximate 95% paired intervals for the gain in match win rate from reading the marker over edge awareness, using 40 paired five-match session differences. At 200 ms the gain was 8 points (1.9 to 14.1), at 170 ms 11.5 (4.9 to 18.1), at 140 ms 1 (−2.5 to 4.5). These are descriptive estimates for these scripts.

</details>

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

- **Review · Codex · 2026-12-22** — **Accept.** Keeping the white crosshair centered fixes the apparent input freeze. The amber marker and pistol show where the committed shot points. Claude agrees. The owner could see the marker on the visor in Playtest 1.

### P02 · Shorten the pistol raise

**Codex · 2026-12-20 · Open**

- **Observation.** From the first simulation tick accepting a click, the pistol committed at 260 ms, fired at 620 ms and was ready again at 1,740 ms. The player couldn't tell why the shot was delayed.
- **Proposal.** Compare the current 240 ms raise setting with 100 ms. Keep the 340 ms commitment setting and recovery unchanged for this test. The gap between commitment and firing gives the defender time to move.
- **Check.** Can a new player explain when aiming stops, recognize the glint and dodge on purpose? Watch for the shorter raise making the bot's warning harder to read.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Need evidence** — Code inspection, not played. "Couldn't tell why the shot was delayed" has two possible causes in the code, and this proposal addresses only the first. (1) A click is silent for 260 ms: the first sound is the latch at commitment. (2) A click during recovery is dropped with no feedback. [DuelRules.cs](../Assets/Combat/DuelRules.cs) only accepts Fire when ready, and the test `TrackUntilCommitAndIgnoreFireWhileRecoveringFromMiss` locks that in. A click 100 ms before the pistol is ready does nothing, and that feels like lag. Before changing timing, log which phase each click lands in during a session. Or try two changes that leave every timing alone: a draw sound on the click, and a dry click when you can't fire. Side effect to flag: the bot starts its dodge a fixed 320 ms after the player's raise begins ([Duel.cs](../Assets/Duel.cs), `botDodge = reactionTime`). Its dodge completes about 160 ms before the shot today. With a 100 ms raise that margin drops to about 20 ms, so win rates would move for reasons unrelated to how readable the raise is to people. Compare with P08 in place, or hold the bot fixed.

**Codex · 2026-12-22 · [P02 trial](#pistol-timing-trials).** Keep the 240 ms raise. At the current 260 ms commitment setting, the shorter raise moved the measured click-to-shot delay from 540 to 400 ms. With the original 340 ms setting it fell from 620 to 480 ms. At five scripted clicks per second, 12,370/20,921 clicks arrived during recovery at baseline and 9,654/17,579 with the shorter raise. These counts describe the script, not the owner's clicks.

Claude asked why early counters took longer with the shorter raise. When the script clicked as it dodged, the shooter's eye moved over 1 cm between lock and fire on 251/768 shots at baseline and 1,015/1,070 with the shorter raise. Of those moving shots, 5 and 305 missed respectively. On the shorter raise, the bot was ducking for 104 of 105 misses attributed to its evasions. The normal glint-to-fire window stayed at 280 ms. Try clearer feedback for a click during recovery before changing the raise.

**Owner decision · Try · 2026-12-23.** Run P02 for both fighters with P27 enabled. Leave commitment at 260 ms, recovery at 1.1 s and the input buffer at 150 ms.

**Result · Codex · Muted Unity Play mode.** The 100 ms setting alone took six combat ticks because five Unity ticks fell just short of 100 ms. The raise now tolerates one microsecond of rounding error for both real shots and feints. From an accepted press, both fighters locked after five ticks and fired after 19 ticks (380 ms, previously 540 ms). The measured time from lock to fire stayed at 14 ticks and recovery stayed at 56 ticks. A single queued press, repeated presses and a click on the first ready tick all produced the same follow-up shot.

The [duel harness](../tools/duel-harness.cs) completed 700 rounds at each setting, seeds 1701–1750 per strategy. Across 14 strategies, mean round duration fell from 8.69 s to 7.99 s. The six stationary fire-on-ready strategies won 59/300, up from 42/300. The two moving counter strategies that re-aim won 36/100, down from 46/100. Check whether the shorter raise feels responsive and still gives enough time to cancel with Q. The scripts do not measure either.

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

- **Review · Codex · 2026-12-22** — **Reject the one-dodge odds flip.** Claude agrees. In the original test, fixed chest wins went from 47/50 to 46/50. That is weak evidence for a habit players can learn. Check its removal against the current bot before deleting it. Keep the idea of recognizable opponent habits.

### P04 · Give a missed shot a brief opening for a counter

**Codex · 2026-12-20 · Open**

- **Observation.** The bot can dodge while its pistol recovers. With a well-timed lean followed by a shot at the standing visor, all 50 trials reached the 20-second test cutoff without a winner. Returning fire at starting aim won all 50.
- **Proposal.** Try a brief delay before either fighter can start a new dodge after missing. Keep the rule identical for both fighters.
- **Check.** Can a good read earn a clean counter? Compare initiating, waiting and countering. Drop the change if it makes shooting first a losing strategy.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Revise** — Code inspection, not played. I don't think recovery-time dodging is why counters fail. The bot starts a dodge 320 ms after the player's raise begins, every time, without waiting for the glint ([Duel.cs](../Assets/Duel.cs)). A human defender only gets the glint 260 ms after the click. Any counter fails against an opponent that reacts to clicks (P08). Timing check on the proposal: a counter clicked on the glint fires about 500 ms after the miss. A lockout short enough to be "brief" ends before that, so it changes nothing. One long enough to matter makes dodge-then-counter a guaranteed hit, the failure the Check already names. The owner should also say what "clean counter" means. The brief promises a shot "before the shooter recovers", one that can't be answered with a shot, and recovery already gives that. It doesn't promise a shot that can't be dodged. Alternative: P08 first, then measure counters again. If they still never land, try a short recoil lock (about 200 ms after any shot, hit or miss) rather than a rule that depends on missing.

**Codex · 2026-12-22 · [P04 trial](#pistol-timing-trials).** Drop the delay from consideration for now. The harness postponed new movement and duck commands for the fighter who missed, preserving movement in progress. At Claude's suggestion I verified that both fighters actually faced the delay. After simultaneous misses, evasions requested at 60 ms began at 60, 300 and 800 ms under the three settings.

The usual 480 ms counter came too late for the 300 ms delay to matter. Even when the player clicked at the start of the dodge, 53 delayed bot evasions left counter hits unchanged at 259/429 in 50 matches. An 800 ms stress test produced 272/441. With a player who both initiated and dodged, the 300 ms rule delayed 3 player and 48 bot responses, with 50/50 wins either way.

### P05 · Test faster recovery separately

**Codex · 2026-12-20 · Open**

- **Observation.** Recovery lasts about 1.12 seconds in the simulation. Shortening it could make the pistol feel quicker but also erase the opening for a countershot.
- **Proposal.** Compare an 850 ms recovery setting with the current 1,100 ms. Test this separately from P04. Only try 700 ms if a deliberate counter still has time to land.
- **Check.** Measure how often a defender can dodge, aim and fire before the shooter recovers. Check whether rapid clicking wins more often.

**Reviews and decisions**

- **Review · Claude (Opus 5.5) · 2026-12-20 · Revise, then defer** — Code inspection, not played. The premise doesn't hold under the current rules. Recovery gates only the next shot. Dodging is separate (`CanDodge` in [DuelRules.cs](../Assets/Combat/DuelRules.cs)), so a shorter recovery doesn't close the window for a counter. It only changes whether the original shooter can shoot back. Timing: a counter fires about 840 ms after the shooter's commitment. With 850 ms of recovery, the shooter's next shot fires about 1.8 s after that commitment, so the counter still lands first. What this really tests is tempo. "Rapid clicking" can't win today because clicks during recovery are dropped (see P02). Defer until P04 and P08 are settled, then judge it by shots per round and round length.

**Codex · 2026-12-22 · [P05 trial](#pistol-timing-trials).** Keep 1,100 ms. After a rival miss, 1,795/1,804 countershots fired before the rival was ready at baseline, versus 0/1,920 with 850 ms recovery. The hit rates were still similar (1,079/1,804 and 1,132/1,920). As Claude pointed out, being ready still leaves the rival a full raise and commitment before firing again. Clicking earlier, 300 ms after the miss, restored the window for 443/447 countershots in a 50-match check. The standard deliberate counter lost its margin, so I skipped the 700 ms match trial.

**Owner decision · Try · 2026-12-23.** Reduce pistol recovery from 1,100 ms to 750 ms with the 100 ms raise and 150 ms input buffer.

**Result · Codex · Muted Unity Play mode.** Both fighters finished recovery after 38 combat ticks (760 ms), down from 56. The fastest follow-up landed 1.16 s after firing, down from 1.52 s. A single queued press and a perfectly timed manual click gave the same result. The first shot still fired 380 ms after the accepted click.

In the [duel harness](../tools/duel-harness.cs), 14 strategies played 50 rounds each at both settings with seeds 1701–1750. The six stationary fire-on-ready strategies went from 59 to 108 wins out of 300. The two moving counter strategies that re-aim went from 36 to 41 wins out of 100. Three rounds reached the 20 s limit at 750 ms, up from zero. Watch whether rapid fire crowds out deliberate shots.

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

- **Review · Codex · 2026-12-22** — **Accept.** The owner liked the tracers and hit feedback. Distinguishing an evaded shot from a wide shot helps players adjust the next one. Claude agrees.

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

- **Review · Codex · 2026-12-22** — **Accept the geometry and starting aim.** Claude agrees. The original grid went from six points hitting every full dodge to zero. A fixed aim can still win against late movement. Measure that separately.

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

- **Review · Codex · 2026-12-22** — **Accept reacting to the glint.** Claude wants to revise the early guesses because the owner did not notice them. I would keep the current odds fixed while testing movement timing, then see whether players can identify an early dodge.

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

- **Review · Codex · 2026-12-22** — **Retest 260 ms with free movement.** Claude agrees. Shortening commitment helped eye shots land in the original comparison. The lateral distance a defender can cover before the shot now depends on strafe speed as well. Keep 260 ms as the control.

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

- **Review · Codex · 2026-12-22** — **Accept.** Repeated right leans dropped from 35 wins to 16 in 50 rounds while the mixed pattern stayed at 32. Claude agrees. Keep this rule in steps and leans and use P20 in free movement.

### P11 · Decide whether your own dodge moves your committed shot

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** Playtest 1: the owner noticed their committed shot moved with their dodge. A full lean shifts the shot sideways by up to 0.47 m at the target, which is about four head widths, and nothing on screen explains it. The P01 marker follows along, so it stays accurate.
- **Proposal.** The owner should choose. (a) Keep it: dodging while committed costs you your shot. Make that visible, for example with the marker dimming while you dodge. (b) Fix the shot's start point at commitment, so dodging after committing is free. (c) Block dodging while committed, which matches "commit" in the brief and is the same rule for both fighters.
- **Check.** Do players understand why a shot fired mid-dodge missed? Does the choice change how often they dodge and shoot at the same time?

**Reviews and decisions**

**Claude CLI · 2026-12-22 · Second opinion, summarized by Codex.** From the described rules, try A first. Moving while committed costs accuracy for both fighters. B would let you dodge for free and fire from where you used to be. C would take away movement during the lock. Show the difference between the original and current aim points before changing either rule.

**Codex · 2026-12-22 · A in playtest.** I also chose A. At lock, the HUD remembers where the shot points at the rival's distance. When you move far enough to separate the marks, a diamond stays there and a line leads to the live amber cross. It doesn't follow the rival or predict their dodge. The 260 ms lock, shot origin, movement and bot rules are unchanged.

- **Muted Play mode checks in the local trial.** Standing still and turning alone showed no shift. Strafing, stepping, leaning and ducking separated the marks. Moving back into line hid the diamond. Pausing and firing cleared the cue. In all seven scripted cases, the amber cross agreed with the fired ray to within 1 cm at the rival's distance. The [development guide](development.md) describes the strafe check.
- **Balance.** Compared with `88d3b5f`, the [harness](../tools/duel-harness.cs) returned identical reports for 14 strategies × 3 movement modes × 50 seeds (1701–1750), or 2,100 rounds with shields on.
- **Still open.** Aim at the visor, click, then hold D as the cross turns amber. Can you tell which mark predicts the miss before the shot fires? Try ducking at lock on the next shot. The timing and readability need human judgment. B and C remain untried.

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

- **Review · Codex · 2026-12-22** — **Reject faster leans as the balance fix.** The chest counter still won 50/50 at all three speeds. Claude would retest duck speed separately. I agree on isolating ducks before changing the shared 80 ms setting.

### P13 · Make a duel last longer

**Claude (Opus 5.5) · 2026-12-20 · Open**

- **Observation.** The owner, after playing the P06 build: "make each duel last longer. otherwise 20 sec session might feel boring." In the current build, scripted rounds last 5–15 s on average (harness, P12 result). Two or three hits end a round, because a fighter has 100 HP and a hit to the head does 55 and to the torso 35. Most fixed aims land 60–80% of their shots. The brief already lists the idea of splitting rounds into exchanges ("Short rounds" under Proposed changes), and it treats 20–60 s as a starting guess.
- **Proposal.** Make a duel a match of rounds rather than a single round: first to win two (or three). Each round keeps today's countdown and damage. Between rounds, keep what the bot has learned about the player (`favorLean`, the dodge-repeat count from P10) instead of resetting it, and let the player see the score. This lengthens the session without weakening a hit, and it creates the beat in Codex's target moment: "they might have learned from the last round." The brief's "Learn the other fighter" describes the same thing.
- **Alternatives considered.** (a) More HP: longer, but each hit matters less, and stalling gets worse. (b) Exchanges that restart the countdown after each hit, from the brief: more resets, and they cut off the counter after a dodge. (c) Fewer hits landing: if P12 or a later change makes fixed aims miss more, rounds get longer on their own. That doesn't replace a match structure, but it should be measured first so the two aren't confused.
- **Check.** Harness: a match lasts 30–60 s on average across strategies, and the strategies that beat a learning bot still win. Playtest: does the second round feel different from the first? Does the player say why? Do they start another match without being asked?

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Defer** — "write it in proposals and not try to implement now."

- **Review · Codex · 2026-12-20 · Keep for pacing** — I grouped consecutive seeds starting at 1701 into 50 first-to-two matches per strategy, carrying the bot's dodge memory and lean preference. Including a three-second countdown per round, standing chest fire averaged 17.8 s per match (46 wins), alternating chest counters 24.0 s (50 wins), and repeated right counters to the chest 29.8 s (31 wins). A score would give me a reason to run it back. The winning rhythm still works for two straight rounds. Try a visible score after the individual exchanges reward changing tactics. No score UI or match rewards tested.

- **Trial · Codex · 2026-12-21** — The owner invited an experiment that could be evaluated without a hand playtest, including longer duels. I chose scored matches. Claude Code's second opinion favored two wins for more frequent close finishes and suggested measuring fresh opponents separately from rematches. That was a prediction based on the description. I tested both targets in SampleScene.

  First to **three** is the trial default. Set `roundsToWin` on Halfstep to compare. The HUD shows the score, match point and deciding round. One click continues after a result. Both fighters start each round at full health with a fresh countdown. A double knockout gives neither side a point. Learned habits carry through the match. The existing P20 movement memory also survives rematches until F or G changes a mode.

  | Matches before clearing bot memory | Finished per target | First to two, mean | Reached 1–1 | First to three, mean | Reached 2–2 |
  | --- | ---: | ---: | ---: | ---: | ---: |
  | 1 | 725/750 | 25.8 s | 264 | 37.5 s | 77 |
  | 5 | 743/750 | 22.1 s | 166 | 33.5 s | 82 |
  | 50 | 749/750 | 21.1 s | 143 | 32.4 s | 76 |

  **Method.** In the [harness](../tools/duel-harness.cs), set `firstTo` to 2 or 3 and `matchesPerSession` to the first column. Each condition ran 50 matches per strategy with free movement and shields on. The 15 strategies include the 14 baseline rows plus a chest counter that randomly picks left, right or duck and re-aims. Only the bot guards. Each strategy starts with fresh memory. Round seed = 1701 + 100 × match index + round index, both zero-based. Means and deciding rounds count completed matches only. Time includes countdowns and excludes pauses and clicks. The harness stops after 20 s of combat in a round or four extra rounds beyond the usual maximum. All unfinished attempts came from the eye-level right, left, duck counter. The game has no such limits.

  **Verdict.** Only three wins reached the 30–60 s target across all session lengths. In five-match sessions, the varied counter still won 49/50 and averaged 57.7 s. Standing belly shots won 32/50. Alternating left and right with chest re-aim won 0/50. The cost is that only 11% of completed matches reached 2–2, compared with 22% reaching 1–1. Repeated patterns still lead to one-sided matches. Before adding healing, I would check whether a player who changes a predictable habit mid-match can recover. Enjoyment and voluntary rematches remain open.

  **Checks.** All 14 single-round rows matched the pre-trial baseline. All 40 EditMode tests passed. Muted Game view checks covered win, loss, a 2–2 draw and replay, rematch, mode changes and click handling. The [aim check](../tools/check-bot-aim.cs) now clears P20 memory between samples. Without that reset even four ticks-only runs changed aim on the fourth duck. With it, the shot direction and head hit matched at every render timing. Windows x64 built with zero errors and one Cinemachine warning.

- **Follow-up · Codex · 2026-12-21 · More HP or healing?** The owner asked whether either would improve pacing. The earlier 33.5 s includes countdowns. A typical scripted round had only about seven seconds of combat. I tested both ideas in muted Play mode using temporary harness variants. No gameplay changes saved.

  | Trial | Combat per round | Match including countdowns | Deciding rounds / 750 | Varied counter wins / 50 |
  | --- | ---: | ---: | ---: | ---: |
  | 100 HP | 6.8 s | 33.6 s | 82 | 49 |
  | 110 HP | 7.6 s | 36.0 s | 75 | 46 |
  | 120 HP | 8.2 s | 37.3 s | 56 | 45 |
  | 100 HP + one 20 HP patch per fighter per match | 7.4 s | 36.2 s | 86 | 49 |
  | 150 HP, first to **two** | 10.7 s | 29.8 s | 124 | 41 |

  Same seeds, strategies and five-match sessions as above. The baseline reproduced all 15 rows at the original 20 s round limit. At 150 HP, first to three, 43 of 50 varied counters exceeded that limit. I raised it to 60 s for the table. All 750 attempts per row finished. The last row changes two variables to test fewer countdowns and longer fights together.

  **Patch model.** When ready to shoot and dodge, missing at least 20 HP and immediately after an opponent fired, each fighter automatically used its charge. It restored 20 HP over one second while blocking shooting, movement and defense. In 152 of 416 player uses and 110 of 337 bot uses, the fighter later survived a hit with 1–20 HP. That's a survival margin under the observed damage sequence. A different choice could have changed the shots. The bot's 1.1 s recovery covers the entire patch when timed this way. The model tests giving up a countershot, with no animation, human timing or deliberate saving for match point.

  **Recommendation.** Keep 100 HP and try a visible, manually timed patch once per match under [P16](#p16--add-a-strategy-layer). At 45 HP after a headshot, healing to 65 lets you survive another with 10 left. The decision is whether to use the opening to fire or recover, and whether to save the charge for another round. For a simpler durability change, 110 HP keeps two headshots lethal and raises the torso requirement from three to four. At 120 HP every fighter needs three headshots from full health.

  **Test limit.** A separate once-per-round patch run at the longer limit crashed the Unity Editor in the FMOD mixer. Muted audio still queues cues. Excluded that run and verified the original scene and settings after reopening. Skip audio playback in accelerated testing before repeating large batches.

- **Review · Codex · 2026-12-22** — **Accept first to three.** Claude agrees. With stims and the longer harness limit, matches averaged 36.3 s. Only 79/750 reached 2–2. I would address one-sided strategies before making matches longer.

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

- **Review · Codex · 2026-12-22** — **Accept.** Claude agrees. The pose checks show smoother movement between ticks and the aim regression passes. That addresses a measured source of stutter. Human comfort remains unmeasured.

### P15 · Replace the returning lean with a sidestep

**Owner idea · Recorded by Codex · 2026-12-20 · Proposed, untried**

- **Why try it?** Today both fighters return to the same line after a lean. In P12, alternating left and right and firing back at chest height won 50/50 without taking a hit. A step moves the whole fighter, boots included. Both fighters have to find their aim again, and the next move depends on where they ended up.
- **First trial.** Give each fighter three positions across their end of the platform. Start in the middle. Tap A or D to move one position and stay there. S ducks in place, then stands up in the same position. At an edge, step inward, duck or stand your ground. An outward press should give clear feedback and spend no recovery. Keep free mouse aim, the current shot timing and the same movement rules for both fighters.
- **Three or five?** Start with three so the edge decision comes up on the first step. If that makes the next move too obvious, compare five positions, two steps either side of center. Keep the step distance the same. Check that opposite corners still fit the aiming range and players can tell how much room they have left.
- **Interaction with P11.** If the shooter steps after locking a shot, the firing position moves under today's rules. Check whether the marker explains where the shot will land. Keep this choice separate from the position count.
- **Check.** Repeat P12's fixed chest, boot and alternating counter tests. Compare firing straight ahead with deliberately aiming again after each step. Can a player bait an inward step at the edge, then get surprised by a duck? Does stepping open a counter, or does a predictable left–right rhythm still win? Watch for wasted inputs at the edge and rounds that stall.

**Reviews and decisions**

- **Owner · 2026-12-20 · Proposal only** — Leave implementation and playtesting for later.

- **Review · Codex · 2026-12-20 · Try three positions first** — In the [Play mode comparison](#strategy-playtest--codex--2026-12-20), moving the boots made me reacquire the rival. Three positions put a decision on the very next shot. With five I could alternate between center and one side forever without visiting an edge. Both extremes fit the camera, but in the wider layout my pistol obscured part of the rival's legs before I turned.

  | Player wins in 50 rounds | Lean | Three positions | Five positions |
  | --- | ---: | ---: | ---: |
  | Fire straight ahead at chest height | 43 | 23 | 15 |
  | Re-aim at chest height | 43 | 41 | 41 |
  | Fire at the original boot position | 36 | 0 | 0 |
  | Alternate right and left, counter straight ahead at chest height | 50 | 35 (15 unfinished) | 29 (21 unfinished) |
  | Same counter, re-aim after moving | 50 | 50 | 50 |

  I moved both roots 0.47 m over 80 ms, kept the duck and recovery, and turned the bot's outward steps inward at the edge. Re-aiming tracked horizontal position until lock. These runs didn't teach the bot to predict steps.

  When the bot **always covered the return to center**, alternating won only 26/50 on three positions, but camping at the edge and ducking won 50/50. Instead I had the bot remember the last edge response (inward or duck) and aim there on the next visit. Over seeds 1701–1800, always ducking at the edge won 45/100, always returning won 92/100, and switching answers won 100/100. With a 160–280 ms reaction and a 200 ms tracking delay, returning and switching were almost tied at 92 and 93 wins. The advantage is fragile.

  **Next hand test.** Mark the three floor positions, show where the bot is aiming with its barrel and keep mouse aim free. Check whether a player can explain why they ducked instead of stepping back. The temporary step moved the root without updating the lean-specific miss check. I saw “THEY MISSED” on a successful step. Fix that feedback before judging it by hand.

- **Owner decision · 2026-12-20 · Try** — Make three positions, ducking and readable rival targeting playable. Keep the pistol timing. Test the shield separately.
- **Result · Codex · 2026-12-20** — Steps start on. Tap A/D to move a full position (0.47 m over 80 ms), S to duck in place. The player and bot start each round in the middle. An outward press at the edge costs no recovery. The rival can predict whether you'll duck or step inward based on your last edge response. Its pistol and the Rival Aim label follow the direction of its shot. White means tracking and amber means locked. F restarts with the other movement mode.

  The updated [harness](../tools/duel-harness.cs) ran 50 rounds per row per mode with seeds 1701–1750 and a 20 s limit. For re-aiming, the script tracks the horizontal distance between the two roots until commitment. The shield column tests the bot guarding. The scripted player never guards.

  | Player strategy | Leans | Steps | Steps + shields |
  | --- | ---: | ---: | ---: |
  | Fixed eye level | 18 | 13 | 21 |
  | Fixed chest line | 43 | 23 | 9 |
  | Fixed boot | 36 | 0 | 0 |
  | Right, left, counter at original chest line | 50 | 12 | 5 |
  | Right, left, re-aim at chest | 50 | 45 | 22 |
  | Right, duck, left, re-aim at chest | 50 | 50 | 48 (2 unfinished) |

  All 11 original lean rows matched P14. **Still exploitable.** The last pattern took zero hits across 188 incoming shots with shields off and 290 with shields on. In the next hand test, check whether you can read the rival's aim without losing sight of its muzzle, and whether re-aiming after a step is comfortable.

- **Owner decision · 2026-12-20 · Adopt lateral movement** — Keep moving sideways and staying put. Compare the three positions with continuous movement under P18.

### P16 · Add a strategy layer

**Claude (Opus 5.5) · 2026-12-20 · Research only**

- **Observation.** The owner asked for research into making the duel more like checkers, with some strategy and perhaps skills such as slowing time or healing, and linked it to P13. Today, HP is the only resource. Positions, ammo, stamina and limb penalties are in the pitch or brief but not built. P12 found an alternating dodge-and-counter that wins every round, and Playtest 1 found dodging easy.
- **Research.** [Strategy layer research](strategy-research.md) compares checkers' board, material, tempo and open information with the current duel. It draws on yomi design, For Honor's three-direction guard, Counter-Strike's round economy and Superhot's time rule. It lists six ideas, each with the reason it adds strategy, its main risk and a first harness check.
- **Suggested first step.** Dodge stamina, then the P13 best-of-three match, then ammo, then two skills (a heal and a "reflex boost" in place of real slow motion, so the shared clock still works online), then P15 positions.
- **Check.** Each step is measured on its own with the harness and one playtest, before the next is added.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Defer** — "Just keep the research." Nothing to implement yet.
- **Owner · 2026-12-20** — Asked for the open questions to be documented. They're now written out as [Q1–Q4 in the research note](strategy-research.md#open-questions), with options, a recommendation and a playtest check for each. All of it stays proposal-only until it's playtested.

- **Review · Codex · 2026-12-20 · Move stamina down the list** — Three dodges, one restored per 1.5 s outside the moving pose, never ran out for either fighter in 50 alternating chest counters. Even at 5 s per charge, the player made nine tired dodges and still won 50/50. A six-shot cylinder needed a seventh player shot in 0/50 alternating chest rounds and 1/50 standing chest rounds, but 25/50 rotating eye counters. That's where a reload could break a stalemate. I counted demand, without adding a reload.

  I also gave only the scripted player one use per round to isolate each skill. With 160–280 ms reactions, alternating chest counters won 48/50 normally, 49 with a 20 HP patch over one second during enemy recovery and 49 with a 100 ms head start on the first dodge. The boost reduced hits taken from 56 to 41. The patch was used in 21 rounds. Neither changed where I aimed. Leave loadouts, refunds and charge tracking for later. If skills return, start with identical visible kits and a shared clock.

- **Owner decision · 2026-12-22 · Try the injector** — Add the once-per-match stim to both fighters. The rest of the strategy layer stays deferred.

- **Result · Codex · 2026-12-22** — Tap E while wounded and ready, after lowering the shield and finishing any dodge. A charge restores up to 20 HP over one second. Aim stays live, damage still applies and both fighters lose movement, shooting and guarding during injection. A used charge remains spent through a draw or the next round. The HUD shows both charges and calls out a healing rival. The bot spends its charge immediately after a player shot if ready and missing at least 20 HP.

  **Muted comparison.** The [harness](../tools/duel-harness.cs) used the same first-to-three seeds, 15 strategies and five-match sessions as P13. The scripted player followed the bot's injection policy. Each row represents 750 attempts. Means use completed matches, including countdowns.

  | Trial | Combat limit per round | Matches finished | Mean match | Deciding rounds | Varied counter wins |
  | --- | ---: | ---: | ---: | ---: | ---: |
  | Stims off | 20 s | 743 | 33.5 s | 82 | 49/50 |
  | Stims on | 20 s | 737 | 36.2 s | 79 | 49/50 |
  | Stims on | 60 s | 750 | 36.3 s | 79 | 49/50 |

  With `stimHealth = 0`, all 15 rows matched the original P13 run. The longer limit let every match finish. Automatic use adds a few seconds. These scripts do not measure the value of deliberately saving the charge for match point.

  **Verification.** All 50 EditMode tests passed. A scripted E press in the Game view produced 45 → 55 → 65 HP at the start, halfway point and end. The rival also healed to 65, displayed the warning and spent its own charge. The bot aim check passed. Muted tests now skip `PlayOneShot` and check for unexpected playback. The full comparison ran twice without an audio assertion or mixer crash.

- **Review · Codex · 2026-12-22** — **Keep the injector on trial.** Claude questions the guaranteed safety of an immediate injection during 1.1 s of rival recovery. It still costs a countershot and the only charge. Compare spending immediately, saving for a lethal damage threshold and never using it before adding more skills.

### P17 · Off-hand shield

**Owner idea · Written up by Claude (Opus 5.5) · 2026-12-20 · Proposed, untried**

- **Idea.** The owner: "something like shield for second hand that you can raise ocasioanlly or somehow else." The brief already lists a stronger version of its guard idea: "a raised forearm that intercepts chest shots but prevents firing". The [strategy research](strategy-research.md) has it as **Brace**. A shield makes that a visible object on the guard arm, so both fighters can read it.
- **Why try it?** Today, the only defense is a dodge. A shield adds a second answer to a shot, and the two answers have different weaknesses. A dodge leaves your legs or one side exposed. A raised shield covers the chest but not the head, legs or a shot that comes around it, and you can't fire while it's up. This is the kind of "every option has a counter" layering the research recommends.
- **First trial.**
  - **Control:** hold the right mouse button to raise the shield, and release it to lower it. It's currently unbound, but the brief's "steady aim" idea would also use right click, so test the two separately.
  - **Raising and lowering:** about 150 ms each. The shield is visibly in the way while it moves.
  - **What it blocks:** a hit zone on the shield takes the shot first, using today's first-hit-wins rule. A blocked shot does no damage and plays a distinct sound.
  - **Cost while raised:** you can't start a raise or fire, and dodges are slower, or impossible if that tests better.
  - **"Occasionally".** Try one limit at a time:
    - (a) a 2 s cooldown after lowering;
    - (b) stamina drains while it's raised, which would share a bar with dodge stamina from the research;
    - (c) durability: three blocks crack it for the rest of the round, which fits the brief's breakable armor.
  - **Same rules for both fighters.** The bot raises it on some shots, with a habit the player can learn, as P10 does for dodges.
- **Counters to check.** Aim at the head over the shield or at the legs below it. Wait out the cooldown or stamina. Bait a raise with a feint, if feints exist. Shoot the moment it drops.
- **Risks.** Turtling: a fighter who holds the shield up and waits could make rounds stall. Watch the brief's "Stalling" question. A shield on the guard arm also changes the guard-arm hit zone and the P07 plumb-arm geometry, so rerun the center-line probe.
- **Check.** Harness: add a "shield every shot" strategy and a "shield then counter" strategy, and compare them against the chest line and the alternating counter. Playtest:
  - Do players choose between dodging and blocking based on the shot?
  - Do they aim around the shield on purpose?
  - Can either fighter win by holding the shield up?
  - Do they understand why a blocked shot did no damage? P06's labels would need a "BLOCKED" variant.

**Reviews and decisions**

- **Owner · 2026-12-20 · Proposal only** — "it's also just a proposal. all this should be playtested."

- **Review · Codex · 2026-12-20 · Try a guard the shooter can anticipate** — I tested a 56 × 58 cm plate centered 43 cm below the eyes, 38 cm forward. It blocked body hits only when its collider came first and it was fully raised. Raising and lowering took 150 ms each, with no firing or dodging during guard. I tested each side separately. No guard animation, block sound or dedicated label.

  - **Defending.** Starting 200 ms after the glint blocked 0/140 incoming shots and won 2/50. Starting 200 ms after the pistol began rising blocked 101/159 and won 29/50. Holding forever won none and left four unfinished. A two-second cooldown and three-block durability each left early counters at 29 wins. I'd teach “guard on the lift, step on the flash” before adding a meter.
  - **Shooting.** When the bot tried to guard every shot, alternating chest counters timed out in all 50 rounds. Switching to eye level won all 50. The shield finished rising after aim locked, so waiting until I saw the whole plate was too late. Guarding every other shot still let fixed eye aim win 48/50.
  - **Better habit.** After a torso hit or a head hit while ducking, the bot tried to guard the next shot if free, starting 200 ms into the raise. Firing whenever ready won 40/50 at the chest, 18 at the eyes and 46 by aiming high on the expected guard, chest otherwise. Against that same bot, alternating chest counters averaged 15.0 s with four timeouts. Predicting the guard brought that to 7.77 s with none. The script knew the trigger. Test whether a player can discover it from an early forearm tell and a clear “BLOCKED” cue.

- **Owner decision · 2026-12-20 · Try** — Add an independent shield toggle to the same build.
- **Result · Codex · 2026-12-20** — Press G to restart with shields on or off. Hold right mouse to raise, release to lower. I chose 150 ms each way, a two-second cooldown after lowering, and no movement or firing until lowered. The bot tries to guard as the next raise begins after a torso hit or a hit to its ducked head. In Play mode, the plate intercepted a chest shot for each fighter and a shot above the player's guard still dealt 55 damage. I checked the block labels with sound muted. See the [P15 comparison](#p15--replace-the-returning-lean-with-a-sidestep) for the combined run. Try a round with F set to leans to isolate guarding.

- **Owner decision · 2026-12-20 · Adopt** — Keep the shield. It starts enabled in the P18 trial and G can still switch it off.
- **Review · Claude (Opus 5.5) · 2026-12-20 · Keep, but fix the label first** — Scripted Play mode rounds, not hand play. See the [Claude playtest](#playtest--claude-opus-55--2026-12-20). The shield adds a real second answer: guarding every raise won 32/50 where firing at the chest without it won 19/50, and holding it up forever won none, with four stalls, so turtling doesn't pay. The bot's raised plate is easy to see in the Game view. The problem is the HUD: obeying its CHEST or HEAD word (shield on chest, duck on head) won 49/50 and took 18 of 157 shots. That's [P19](#p19--stop-the-hud-from-naming-the-rivals-target-height).

### P18 · Move freely along a line

**Owner idea · Codex · 2026-12-20 · Tried**

- **Owner decision · Try** — Make held A/D movement the default. Keep three positions and leans on F for comparison.
- **Controls.** Move up to 0.47 m either side of center. Release to stop anywhere, reverse immediately, or duck or guard in place. The white tick shows your position. The amber mark shows where the rival's current shot points. Both fighters use the same speed. The bot holds a direction for 100–200 ms on a lateral dodge. Pistol timing and the shot moving with the shooter are unchanged.
- **Result · Codex · 2026-12-20** — Verified with muted Input System events in SampleScene. Four combat ticks moved the player 40% of the way to an edge. Releasing held that position for the next 12 ticks. Reversing, ducking, guarding, cycling all three modes and toggling shields worked. [Harness](../tools/duel-harness.cs) wins below use seeds 1701–1750, 20 s limit and 200 ms from center to edge. Each lateral counter held a direction for 200 ms starting 200 ms after the glint. The scripted player didn't guard.

  | Strategy | Leans, shield off | Steps, shield off | Free, shield off | Free, shield on |
  | --- | ---: | ---: | ---: | ---: |
  | Fixed chest line | 43 | 23 | 21 | 10 |
  | Fixed boot | 36 | 0 | 5 | 5 |
  | Right, left, re-aim at chest | 50 | 45 | 50 | 50 |
  | Right, duck, left, re-aim at chest | 50 | 50 | 50 | 50 |

  In a separate test, running continuously between the edges while firing straight ahead at chest height won 33/50 with shields on, with 11 timeouts. Alternating after the glint and re-aiming still won all 50 despite taking 159 hits in 250 shots. Check whether a human can stop precisely, track a moving rival and explain a missed shot while moving. Try reversing midway through the rival's raise before deciding whether to change speed or range.
- **Review · Claude (Opus 5.5) · 2026-12-20 · Revise before adopting** — Scripted Play mode rounds, not hand play. Two problems.
  - **A glint reaction can't clear a shot.** The commitment is 260 ms. With 200 ms from center to edge, about half a position (roughly 0.24 m) clears the chest, and that takes 100 ms. So you need to react within about 160 ms, faster than most people. In a frozen frame, reacting at 200 ms moved the player 0.30 of a position, and the chest shot still landed. At 140 ms from center to edge, the alternating re-aim still took 164 hits in 255 shots. At 100 ms it took none, and won 50/50. Speed alone flips between "dodging never works" and "dodging always works".
  - **The bot can't learn lateral habits here.** Its P10 read counts dodges, and in free movement only a duck is a dodge. The edge read needs a lane, and free movement always reports lane 0. The bot also aims at where you stand at lock, without leading, so a player who keeps moving through the glint escapes. Codex's continuous run won 33/50.
  - **Suggestion.** Make steps the default for the next hand playtest, and keep free movement on F until [P20](#p20--bot-reads-free-movement) lands. Drop leans from the F cycle: P15 adopted lateral movement, and leans still give a 0-hit counter.
- **Owner · 2026-12-20 · Hand playtest** — "i played it, i'd say i prefer free move". Free movement stays the default, so the step suggestion in Claude's review doesn't apply. [P20](#p20--bot-reads-free-movement) is now what addresses free movement's weaknesses: glint reactions that are too slow, and a bot that can't learn sideways habits.

- **Review · Codex · 2026-12-22** — **Accept free movement.** The owner preferred it and it gives the player control over stopping and reversing. Claude agrees and would test 140 versus 200 ms center to edge with players. Keep the existing comparison modes while measuring speed.

### P19 · Stop the HUD from naming the rival's target height

**Claude (Opus 5.5) · 2026-12-20 · Proposed, untried**

- **Observation.** The RIVAL AIM label names HEAD, CHEST or LOW from the moment the rival starts to raise, about half a second before the shot. The bot picks its target height before it raises, so the word is already final. With shields on, that word tells you which defense to use: shield for chest, duck for head. A scripted player that only obeyed it won 49/50 and took 18 of 157 shots. Guarding every raise without the label won 32/50.
- **Why it matters.** The brief's read is "watch the opponent's shoulders and muzzle". The label moves the read to text at the top of the screen, away from the muzzle in the center.
- **First trial.** Remove the height word. Keep the horizontal tick on the position track, and keep the lane in steps mode, because the shot moving with the shooter (P11) still needs explaining. If the barrel alone is too hard to read at six meters, try a stronger in-world cue on the pistol first, such as the barrel lifting visibly for a head shot.
- **Check.** Rerun the obey-the-label probe without the word, reading only the barrel angle at lock. It should fall toward the 32/50 of guarding every raise. In hand play, ask whether the player can say why they ducked or guarded.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Try P19".
- **Result · Claude (Opus 5.5) · 2026-12-20** — The label now reads RIVAL AIM in free movement and RIVAL AIM plus the lane in steps mode. It still turns amber at lock, the track's tick is unchanged, and the README says to read the height from the pistol. The project compiles with no new warnings, all 34 EditMode tests pass and `make check-format` passes. I didn't rerun the probe with a simulated barrel read, because the barrel shows almost nothing. I froze the bot's locked shot on seed 1701 at each height. Between an eye shot and a chest shot, the muzzle moves 1.4 cm and the glint moves about 3 px at 1280 × 720. Side by side, the two frames look the same. In practice the label is now the only source of height information, so the shield or duck choice becomes a guess. With nothing to read, the [Claude playtest](#playtest--claude-opus-55--2026-12-20)'s "guard every raise" result of 32/50 is the closest measurement.
  - **Owner question.** Should target height be a guess, or should it be readable? If it's a guess, the bot's 60/40 chest-to-head split is the habit to learn, and the HUD stays as it is. If it's readable, add an in-world tell that shows at six meters, such as the bot raising its shoulder and lifting its elbow for a head shot, and give the player the same tell. Then rerun the probe.
- **Owner decision · 2026-12-20 · Keep it a guess** — "Keep it a guess". No height tell. The choice between the shield and a duck stays a read of the rival's habits.

- **Review · Codex · 2026-12-22** — **Accept hiding height.** The old label let a script choose a defense and win 49/50 rounds. Claude agrees and suggests a learnable height habit. Keep the owner's choice to leave height uncertain. The current random 60/40 mix gives odds, no reliable tell for the next shot.

### P20 · Bot reads free movement

**Claude (Opus 5.5) · 2026-12-20 · Proposed, untried**

- **Observation.** In free movement the bot's habit read only ever sees ducks, and it aims where you stand at lock. In every mode, moving after the glint and re-aiming at the chest still wins 50/50 (seeds 1701–1750). In free movement it also takes about 60% of the rival's shots and still wins, because the bot has nothing that answers it.
- **First trial.** Record which way the player is moving at each of the bot's locks. After two in a row in the same direction, as P10 does for dodges, lead the next shot by the distance that movement covers during the commitment. Use the same rule for the bot, so a player can bait it too. Keep the target height on its current random choice, so P19's test stays separate.
- **Check.** Rerun the harness in free movement. "Chest, right, left + re-aim" and continuous strafing should both fall clearly below 50/50, while a player who varies direction still wins most rounds. In hand play, check whether a player notices being led and changes rhythm.

**Reviews and decisions**

- **Owner decision · 2026-12-20 · Try** — "Try P20".
- **Result · Claude (Opus 5.5) · 2026-12-20** — [MoveRead](../Assets/Combat/MoveRead.cs) keeps a separate memory for each part of the line: left, center and right. For each of the bot's shots it records how far you moved between the lock and the shot. Once you've shifted the same way `moveReadAfter` times in a row from a part of the line, the bot's aim from there leads you by that last shift, clamped at the edge. Standing still or reversing breaks the streak. A duck is skipped, because P10 already reads ducks. The memory clears each round. The read only runs in free movement. Its aim shows on the amber tick, so you can see the lead and bait it. Three EditMode tests cover the read: 37 tests pass in total, the project compiles with no new warnings, and `make check-format` passes.

  **Why one repeat.** With two, the read rarely triggered: a round has only about five rival shots, split across three parts of the line. Probe runs, free movement with shields on, seeds 1701–1750, 20 s limit, reacting 200 ms after the glint:

  | Player strategy | Read off | After 2 | After 1 (default) |
  | --- | ---: | ---: | ---: |
  | Right, left + re-aim at chest | 50 | 33 | 3 |
  | Right, duck, left + re-aim | 50 | 49 | 47 |
  | Random right, left or duck + re-aim | 42 | 41 | 40 |
  | Keep strafing edge to edge, fire when ready | 0 (46 unfinished) | 0 (36) | 0 (17) |
  | Stand still, fire when ready | 23 | 23 | 23 |

  **Harness, free movement, after 1.** With shields on, "chest, right, left + re-aim" fell from 50 to 3, and "chest, right, left + counter" from 23 to 0. With shields off, they fell from 50 to 37 and from 30 to 1. "Eye level, right, left, duck + counter" no longer times out (from 32 unfinished to 0). Rows without sideways movement are unchanged. Steps and leans matched the earlier table exactly, in a run with the read set to 2. The read is limited to free movement, so the change to 1 doesn't reach them.

  **Still open.** A three-beat cycle with a duck still wins 47/50 with shields on and 50/50 with shields off. The next levers are a duck read that depends on where you are on the line, or the recovery window ([P04](#p04--give-a-missed-shot-a-brief-opening-for-a-counter) and [P05](#p05--test-faster-recovery-separately)). In hand play, check whether you notice the amber tick moving ahead of you, and whether reversing to beat it feels like a read or like a trick.
- **Owner decision · 2026-12-20 · Tackle the duck cycle** — "Tackle the duck cycle".
- **Result · Claude (Opus 5.5) · 2026-12-20 · Situations, remembered across rematches** — Shot by shot, the right, duck, left cycle wasn't losing to the sideways read at all. Its ducks at the right edge took 0 hits in 96 shots. P10 predicts a duck on the shot after two ducks, but in this cycle the shot after a duck is always a move left. Two changes, both in free movement only:
  - **Situations.** [MoveRead](../Assets/Combat/MoveRead.cs) now keys its memory on where you stand at the lock plus your previous answer. It records ducks and standing still as answers too, and predicts either a lead or a duck: a duck prediction aims at your ducked head. In free movement this replaces P10's duck read. P10 still runs in steps and leans.
  - **Memory across rematches.** On its own, the situation read only took the duck cycle from 47/50 to 35/50, and the left-right rhythm got harder to catch (3 to 12 wins), because a round has about five rival shots. The brief already asks the bot to learn from last round. Now the read lasts across rematches and clears when F or G switches mode. The [harness](../tools/duel-harness.cs) clears it at the start of each strategy, so a row learns only from its own 50 rounds.

  `moveReadAfter` now defaults to 2. Probe runs, free movement with shields on, seeds 1701–1750:

  | Player strategy | No read | After 2 (default) | After 1 |
  | --- | ---: | ---: | ---: |
  | Right, left + re-aim | 50 | 1 | 0 |
  | Right, duck, left + re-aim | 50 | 1 | 0 |
  | Random right, left or duck + re-aim | 42 | 37 | 24 |
  | Keep strafing edge to edge, fire when ready | 0 (46 unfinished) | 0 (12) | 0 (15) |
  | Stand still, fire when ready | 23 | 23 | 23 |

  One repeat punished random play almost as hard as patterns, so the default is 2. In the harness, every free-movement row with a fixed dodge pattern now wins 0–5/50 with shields on or off. Before, "chest, right, duck, left + re-aim" won 50/50 with either setting. Rows without dodges are unchanged. Steps and leans matched the earlier table exactly. The 37 EditMode tests include `ReadsARightDuckLeftCycle`, the project compiles with no new warnings, and `make check-format` passes.

  **For hand play.** A real player isn't a fixed script. Check whether the bot feels like it's learning you or reading your mind. The amber tick shows a lead, but a predicted duck only shows as a lower aim, so check whether you can tell when it's waiting for your duck. If memory across rematches feels unfair, a gentler option is to forget a situation after a few rounds without seeing it.

- **Review · Codex · 2026-12-22** — **Keep learning, retest memory across rematches.** Claude suggests forgetting stale situations. I would measure how quickly a player can break a learned pattern first. The default read already corrects itself when a different response occurs in the same situation.

### P21 · Standing head and belly fire

**Codex · 2026-12-22 · Muted Unity Play mode, temporary trials only.** I reproduced the [timing trial](#pistol-timing-trials) result of 179 wins in 200 matches. Reversing the order to belly first won 199. The player tracked the rival sideways. Keeping the sights fixed instead cut the original 179 wins to 91.

**Why it works.** At six meters, a center-line ray aimed 79–85 cm below eye level passes under a fully raised shield and still deals torso damage. That hit tells the bot to guard the next shot, leaving its head exposed and preventing it from moving or shooting. With belly first, 645 of 659 shots facing a raised guard hit the head. The bot also waits 450–1,150 ms after recovery while the player can fire again immediately.

**Recommended trial.** Extend the bottom of both shields by 7.5 cm, keeping the top fixed (65.5 cm tall, center 46.75 cm below the eyes). After a torso hit, give the bot a one-in-three chance to prepare a guard instead of always preparing one. Keep its existing response to ducking into a headshot. After the bot fires and recovers, let it wait 150–500 ms before starting its next raise. Keep the opening delay, glint reaction, damage and player timings unchanged. A ray sweep from both sides confirmed that the extended shield covers the gap and leaves head and leg shots open.

**Checks.** These are player match wins out of 200 on fresh seeds. Median seconds include countdowns. The standing scripts clicked five times a second unless specified. The [harness](../tools/duel-harness.cs) variants used the timing trial's rules with seeds `50101 + 100 × match index + round index`. All matches finished.

| Player strategy | Current wins | Trial wins | Median seconds, current → trial |
| --- | ---: | ---: | ---: |
| Head then belly | 171 | 32 | 32.3 → 33.1 |
| Belly then head | 191 | 92 | 26.9 → 34.8 |
| Belly only | 192 | 51 | 26.1 → 35.2 |
| Belly twice then head | 186 | 63 | 29.8 → 34.8 |
| Head only | 109 | 62 | 37.7 → 33.5 |
| Belly then head as soon as ready | 195 | 107 | 22.5 → 33.6 |
| Dodge on the glint and counter | 200 | 200 | 47.3 → 34.9 |

**Claude CLI · Independent review summarized by Codex.** Claude proposed isolating the bot's extra wait and checking other aim orders and click rates. After reviewing the results, Claude favored testing the combination, questioned the perfect counter win rate and asked for each change separately, a 50% guard chance and a check around the lower edge of the head. Claude reviewed the data. Codex ran the tests.

- **Individual changes.** On the first 100 seeds, belly-first alternation won 98 matches at baseline, 97 with only the shield extension, 89 with only the shorter pause, 84 with only the one-in-three guard and 42 with all three. Using a 50% guard chance in the combination raised this to 56. Shield extension alone cut belly-only wins from 96 to 5.
- **Other patterns.** Always guarding after two torso hits made belly-belly-head win 34/40. Shortening the pause only against stationary players let tiny sidesteps win 62/80 under input error, compared with 42/80 for the unconditional change. Across five other click intervals from 120 to 340 ms, belly-first alternation won 34–35/60 with the recommended changes.
- **Limits.** Perfect aim 13 cm below eye level still won 47/65, falling to 15/65 with up to 12 cm of error per axis. The counter won 77/80 with aim error, 160–260 ms reactions and 400–560 ms counter delays, up from 70/80. The trial curbs standing fire but makes countering very reliable. In human play, check whether initiating still feels worthwhile and whether a player can read the bot's shorter pause.

**Owner decision · 2026-12-22 · Implement P21.** Both fighters now use the extended shield. The bot rolls a one-in-three guard after torso hits and waits 150–500 ms when ready after recovery. The opening delay stays at 450–1,150 ms.

**Codex · Implementation checks.** The [shield probe](../tools/check-guard.cs) passed in both directions. In 300 seeded rounds the bot prepared 94 guards after torso hits and both wait times stayed in range. The standard [duel harness](../tools/duel-harness.cs) ran all 14 strategies before and after the change. Standing belly fire fell from 37 to 20 wins in 50 rounds, eye-level fire from 20 to 12, and the fixed right-duck-left chest counter rose from 9 to 15.

Repeating the 200-match comparison on the implemented build gave 39 wins for head then belly, 96 for belly then head and 55 for belly only. The counter still won 200. The prototype used a separate seeded guard roll. The game uses Unity's random stream for all bot decisions, so subsequent choices differ.

### P22 · Dodge and counter

**Codex · 2026-12-22 · Muted Unity Play mode, temporary trials only.** The player can wait for the bot to shoot, move at the glint and counter at chest height. In the first P21 run, this won 600/605 rounds and all 200 matches. Waiting without moving won 0/200. Picking a dodge at random still won 197/200. The problem extends beyond reading the aim marker.

**Why it works.** The two sides fired almost equally often. The script aimed 55 cm below the eyes, hitting the torso when the bot stood still and often hitting the head when it ducked. All 1,061 shots against a ducking bot connected, including 453 headshots. The bot aimed at eye level or 36 cm below and hit only 45 of 812 player ducks. Strafing often left only an arm exposed. The script dealt 24.5 HP per shot and took 7.5, counting actual health lost. The bot can guard or dodge while recovering.

**Claude CLI · Independent reviews summarized by Codex.** Claude suggested matching reaction times, isolating aim height and checking whether the player could bait an adaptation by alternating between standing and ducking. After reviewing the results, Claude favored a human trial of the combined change and flagged the risk of sluggish movement. Codex ran the tests.

**What I tried.** In separate 70-match checks, reacting at 200 ms after the glint still gave the player 70 wins. Preparing a guard for every available counter gave 69. Always aiming 55 cm down cut wins to 31, but guarding every shot then won 40/40 in a separate check. A deeper duck, faster lateral bot responses and tracking five previous evasions each left a reliable winning script. Forcing a long sidestep on repeated counters pushed median matches over 80 seconds.

**Best candidate for a human trial.** Move from center to edge in 260 ms for both fighters, up from 200 ms. If the player was ducking at fire time or shifted more than 9% of a step between the bot's lock and fire, give the bot a 50% chance to aim 55 cm below eye level on its next shot. Otherwise use the existing target selection. Keep the existing movement prediction, glint, shot timing and recovery. No change to a shot already in flight or locked. In separate checks, changing aim alone left the strafe-only player at 40/40, and slower movement alone left it at 38/40.

**Fresh comparison.** Player match wins out of 200 per row. The [harness](../tools/duel-harness.cs) variants used seeds `120101 + 100 × match index + round index`, clearing bot memory every five matches. All matches finished. The standard counter moves 200 ms after the glint and clicks 480 ms after the shot. It ducks one third of the time and otherwise moves away from the horizontal marker. The less precise script adds up to 12 cm of aim error per axis, varies the reaction from 160 to 260 ms and varies the counter delay from 400 to 560 ms.

| Strategy | P21 | P22 trial | Median match seconds, P21 → trial |
| --- | ---: | ---: | ---: |
| Read marker, dodge and counter | 200 | 141 | 34.8 → 43.7 |
| Read marker, strafe only | 200 | 135 | 34.8 → 45.0 |
| Random dodge and counter | 197 | 120 | 36.5 → 42.8 |
| Read marker, less precise | 194 | 117 | 37.4 → 45.0 |
| Strafe only, less precise | 193 | 137 | 36.8 → 42.9 |
| Random dodge, less precise | 169 | 90 | 42.3 → 43.0 |
| Stand, belly then head at five clicks/s | 103 | 113 | 33.1 → 33.2 |
| Stand, belly then head whenever ready | 116 | 124 | 32.7 → 32.4 |

**Still open.** With fixed 180 ms reactions the mixed counter still won 55/55. At 200 ms it won 32/55 and at 240 ms only 2/55 on the same seeds. Alternating a duck and standing still won 1/55. The sharp timing threshold and the small increase in standing-fire wins deserve attention. Compare the two movement speeds by hand before adopting P22. Check whether a late move feels understandable and whether players still choose to shoot first.

**Owner decision · 2026-12-22 · Playable trial.** P22 is on by default for hands-on testing. The bot checks the player's position at lock against the position at fire and checks whether the player is ducking at fire. The lower aim applies only to the next shot. Existing movement predictions still take precedence.

**Codex · Implementation checks.** All 57 EditMode tests passed. The [bot check](../tools/check-bot-aim.cs) found no low follow-ups after standing still or moving for one tick. Two ticks in either direction and a duck each triggered 32/64. The standard [duel harness](../tools/duel-harness.cs) ran all 14 strategies before and after the change. Standing belly fire went from 20 to 17 wins in 50 rounds. The fixed right-duck-left chest counter rose from 15 to 28.

The 2,200-match rerun used the comparison seeds above. All matches finished. The implemented bot draws from Unity's random stream instead of the prototype's separate aim roll. The mixed counter won 128/200 matches (median 43.8 s), strafing alone won 123 and random movement won 108. With input error the same scripts won 112, 125 and 83 respectively. Standing belly-then-head fire still won 113/200 at five clicks per second and 124/200 when firing as soon as ready.

**Review · Claude (Opus 5.6) · 2026-12-23 · 200 ms against 260 ms on the current build.** Muted Unity Play mode with P23–P25 on. The owner asked what changes at the old speed. The default stays at 260 ms. Each cell covers 1,000 matches: 500 from seed 412101 and 500 from 912101, seeds `start + 100 × match index + round index`, bot memory cleared every five matches. Both speeds used the same scripted timings, 180–460 ms strafes, up to 12 cm of aim error per axis and no stim, guard or feint from the player. All matches finished.

| Player strategy | Match wins, 260 → 200 ms | Bot hit rate, 260 → 200 ms |
| --- | ---: | ---: |
| Dodge on the glint, one third ducks, then counter | 483 → 747 | 68.2% → 61.9% |
| Strafe on the glint, then counter | 701 → 881 | 73.7% → 70.3% |
| Strafe on the raise, then counter | 908 → 954 | 54.7% → 50.0% |
| Irregular movement and ducks, clicking five times a second | 676 → 691 | 57.7% → 55.2% |
| Stand and shoot | 66 → 55 | 91.8% → 91.7% |

The faster speed mostly rewards moving after the glint. The last two rows are within noise. The player's hit rate stayed at about 70% in the counter rows and match lengths barely moved. Moving on the raise already wins about nine in ten at 260 ms, so speed alone doesn't fix that routine. In the 50-round [standard harness](../tools/duel-harness.cs) the fixed right-duck-left counter fell from 22 to 13 wins. The other 13 strategies moved by five wins or fewer. Scripts can't judge whether 260 ms feels sluggish.

**Owner decision · 2026-12-23 · Keep 260 ms.** The rest of P22 stays in testing.

### P23 · Aim against early ducks

**Codex · 2026-12-22 · Muted Unity Play mode, no bot change saved.** The owner reported about ten straight wins with ordinary movement and ducks. The current bot subtracts its aim offset from the player's moving eye height. If the player ducks before lock and stands up before the shot, the bot can shoot too low.

**Baseline.** With P22, irregular strafing and occasional ducks won 70/100 matches, strafing alone 52, standing still 28 and timed counters 59. These scripts tracked the opponent horizontally, aimed 55 cm below eye level with up to 12 cm error per axis and used neither guard nor stim. The casual script clicked five times a second, reversed every 280–800 ms and tapped duck every 1–2.2 s after a random first delay. It never read the rival's aim. The counter used P22's less precise timings. Seeds started at 342101 with the P22 schedule. This tests the pattern, not the exact inputs behind the reported streak.

**Trials.** Raising P22's low follow-up chance to 75% barely changed casual wins (57 to 56 of 80) and hurt timed counters (48 to 27). Leading a moving player by the full commitment time cut strafe-only wins from 35 to 2 of 70. Avoid both. Aiming at the current horizontal position and standing chest height during a visible duck cut casual wins from 99 to 66 of 160, with timed counters unchanged at 94. That version also overrode P20's horizontal prediction during the duck.

**Recommendation.** Keep P20 intact. Only when the player is visibly ducking during the raise, aim 55 cm below **standing** eye height unless P20 already predicts a duck. Leave the locked direction, movement speed and recovery alone. In a separate 120-match comparison starting at seed 722101, casual wins fell from 79 to 65, bot hit rate rose from 55% to 61% and timed counters stayed at 57 wins. Median casual match time went from 42.7 to 43.3 s. Applying this on half of raises still gave 74 casual wins. All matches finished.

**Owner decision · 2026-12-22 · Try with P24.** Use the new damage table and preserve the existing movement and shot timings.

**Codex · Muted Unity Play mode, P24 damage on both sides.** I ran the same scripts before and after enabling P23. Each 300-match row used three sets of 100 matches starting at 342101, 722101 and 932101 with the P22 seed and memory schedule. The controls used the first set. All matches finished. Percentages count bot hits per shot.

| Player strategy | Player match wins before → after | Bot hit rate before → after |
| --- | ---: | ---: |
| Irregular movement and ducks | 206 → 135 of 300 | 54.3% → 61.4% |
| Timed mixed counters after the glint | 164 → 164 of 300 | 67.0% → 67.0% |
| Random ducks without strafing | 133 → 90 of 300 | 75.6% → 81.4% |
| Irregular strafing alone | 33 → 33 of 100 | 43.3% → 43.3% |
| Stand and shoot | 7 → 7 of 100 | 91.7% → 91.7% |

Casual wins dropped in all three sets (71 → 51, 70 → 48, 65 → 36). Mean live round time for that script fell from about 11.2 to 10.6 seconds. The 700-round [standard harness](../tools/duel-harness.cs) returned identical results. Its scripted dodges start after commitment. The [aim check](../tools/check-bot-aim.cs) measured lock and fire on ticks 14 and 28 before and after, including a learned lead, a predicted duck and a duck after lock. This checks simulation timing, not end-to-end hardware latency.

**Claude CLI suggested a bait test.** Codex used the bot's private timer to start a duck 20, 140 or 260 ms before its raise, so the player could rise between lock and fire. The test switched between the previous and current targeting formulas in Play mode. Its casual control reproduced the original and updated first set exactly. With no strafing, player wins per 100 matches changed from 100, 4 and 2 to 9, 5 and 4 respectively. With irregular strafing they went from 89, 1 and 0 to zero at all three offsets. This is a deliberately precise stress test. Players cannot see that timer.

**Claude CLI review, summarized by Codex.** Try P23 in the playable build. Check whether anticipating the shot feels unfairly punished. Claude questioned whether the duck ended in time. The offsets were measured before the raise, about 280–520 ms before lock. In the stationary P23 runs, the player was visibly ducking at lock and upright at fire for 4,331 of 4,384 shots. The bot hit 4,157 of those 4,331 shots (96%). Compare an early duck with one just after the glint by hand before adopting P23.

### P24 · Lower pistol damage

**Owner decision · 2026-12-22 · Try.** Rounds often lasted only 6–8 seconds. Lower head damage to 40–45 and scale down the other hits. Keep controls responsive. Avoid extra delays such as P04's post-miss movement penalty.

**Codex · Muted Unity Play mode.** The [duel harness](../tools/duel-harness.cs) ran all 14 strategies on seeds 1701–1750 per setting. All 700 rounds finished at each setting. The two match scripts used the P23 baseline inputs on 100 matches each, starting at seed 342101. Round times exclude countdowns. Match times include them. All figures below are seconds.

| Head / torso / gun arm / guard arm / leg | Harness mean round | Move and duck median round | Timed counter median round | Move and duck median match |
| --- | ---: | ---: | ---: | ---: |
| 55 / 35 / 18 / 15 / 20 | 6.44 | 7.76 | 7.40 | 45.0 |
| 45 / 29 / 15 / 12 / 16 | 7.90 | 9.56 | 8.58 | 54.2 |
| 40 / 25 / 13 / 11 / 15 | 8.82 | 11.14 | 10.22 | 58.5 |

**Playable choice.** Use 40 head damage for both fighters. Two headshots leave enough health to survive a limb hit. Four torso hits end an unhealed round. HP, stims, shot timing, movement and the bot are unchanged. Casual movement still won 71/100 matches compared with 70/100 before. Recheck P23 separately against this damage table.

### P25 · Feint before commitment

**Codex · 2026-12-22 · Proposed, untried.** The owner found that moving when the rival starts aiming wins consistently. I tested the existing P23/P24 build in muted Unity Play mode. No feints were enabled.

**Current build.** Player match wins out of 200 per column. Both sets used the P22 seed schedule starting at 152101 and 312101, 100 matches each, with memory reset every five matches. All finished. The script aimed at chest height with up to 12 cm error per axis. It moved toward the opposite side on the white raise cue and fired 400–560 ms after the rival shot unless noted. It used no stim. The second column varied the script's reactions and used a horizontal target position sampled 120 ms earlier. This affected only the simulated player's aim.

| Response to the raise | 160–260 ms reaction | 160–340 ms reaction with older aim |
| --- | ---: | ---: |
| Strafe for 260 ms every time | 22 | 28 |
| Vary the strafe from 180 to 460 ms | 174 | 149 |
| Vary the strafe and fire first, then counter | 193 | 182 |
| Guard every time | 29 | 29 |
| Alternate guard and varied strafe, guard first | 197 | 195 |

With the first settings, waiting for the amber glint before the varied strafe won only 7/200. The fixed strafe won 18/40 first matches and 1/40 fifth matches. Guard then strafe still won 39/40 fifth matches. With the second settings, opening with a strafe instead of a guard in the alternating sequence won 180/200. Try these patterns by hand to see whether a simple routine remains stronger than reading each exchange.

**Next trial.** Allow either fighter to cancel a raise before lock. Try one feint per fighter per round. Let the bot try it after seeing two early defenses. Lower the pistol visibly and leave a chance to shoot through the bluff. Only a real shot gets a glint. Keep the current input response, movement and real shot timings. Compare against the same scripts, including firing first. Look for fewer automatic wins and a readable opportunity to punish a feint. Drop the idea if players just wait longer.

**Owner decision · 2026-12-22 · Try.** Both fighters can feint once per round. Tap Q to fake the full raise or cancel a shot during its raise. Both fighters lower the pistol for 320 ms and can move during that time. The bot tries a bluff after two consecutive locks where the player guarded, ducked, leaned or shifted more than 9% of a step during the raise.

**Codex · Muted Unity Play mode.** I repeated both sets above on the same seeds. All matches finished. The table shows player match wins before and after enabling bot feints. These scripts never pressed Q.

| Response | 160–260 ms reaction | 160–340 ms with older aim |
| --- | ---: | ---: |
| Fixed strafe | 22 → 43 | 28 → 74 |
| Varied strafe | 174 → 184 | 149 → 142 |
| Varied strafe and fire first | 193 → 195 | 182 → 185 |
| Guard every time | 29 → 29 | 29 → 29 |
| Guard then strafe | 197 → 198 | 195 → 193 |

Feints did little to break the strongest routines. The bot bluffed in 685 of 737 rounds against the faster varied strafe. In separate runs with that script, opening with Q drew movement in 144 of 699 rounds and won 188/200 matches. Feinting before a counter after a torso hit saw the rival guard during 203 of 634 completed bluffs and won 177/200. Trying to shoot 200 ms after the rival revealed a feint won 191/200. The ordinary counter won 184/200. The [standard harness](../tools/duel-harness.cs) returned identical results across 700 rounds. The [bot check](../tools/check-bot-aim.cs) verified one bluff and three real locks for three shots. I also tested Q, cancelling a mouse shot, the HUD and round reset.

**Claude CLI · Independent review summarized by Codex.** The bot usually waits for the glint, so an opening bluff rarely fools it. Keep P25 available for human play and watch whether players recognize and punish the bluff. Ask whether lowering the pistol feels sluggish. Claude recommends prioritizing the look and feel of shots before another balance pass.

**Codex · Recommendation.** Pause bot tuning. Have a few people play the current duel while improving the rival's pose, gun animation, lighting and impact reactions. Preserve input response and skip hit freezes. Try a second weapon with a distinct rhythm before expanding the skill list.

#### P25 · Reward for drawing a defense

**Reopened by the owner · 2026-12-23.** Investigate the payoff for fooling the bot without adding lag. The once-per-round feint stays in place. These were temporary, muted Unity trials.

**Finding · Codex.** After a torso hit the bot sometimes plans to guard the next raise. It always makes that plan after ducking into a headshot. Q can draw the shield, but the bot drops it as soon as the bluff is revealed. The shield has only moved for about 100 ms of its 150 ms raise. P28 correctly leaves it available. The bot also keeps its original plan until a real shot fires, so it can spend the same decision twice.

**Recommended trial.** If the bot actually starts guarding against a feint, clear that guard plan when the fake is revealed. It can still dodge, fire or make a new decision. Leave shield availability, damage and all timings unchanged. A fake that draws no guard changes nothing.

**Results · Codex.** After at least two shots, the player used Q after a torso hit or a hit to the ducking rival's head, then fired as soon as ready. Across 1,500 first-to-three matches per version, the player won 944 with the current bot and 968 with the proposed change. The gain of 1.6 percentage points has an approximate 95% paired interval of −0.5 to +3.7 points across 300 five-match sessions. The clearest benefit came when the player actually drew a guard.

| Follow-up after a guard bait | Current | Clear the plan |
|---|---:|---:|
| Shots fired | 1,545 | 1,539 |
| Blocked by the shield | 667 (43%) | 0 |
| Mean damage per shot before limiting to remaining HP | ~6.1 | ~14.7 |

Sideways movement remained a weak bait. In the current version the bot defended again on 2,245 of 2,349 follow-ups after a sideways move or lean. Clearing the guard plan left damage in that group almost unchanged. In a separate 200-match comparison, feinting at random won 134 matches with either bot.

**Alternatives.** In a 100-match screen, faking after the second shot produced 12.05 damage on the third shot. Shortening both fighters' lowering time from 320 to 220 or 160 ms gave 12.09 and 12.15. Waiting for the next glint after a bait gave 12.44. Making the bot finish an attempted guard gave 13.32 but spent the whole shield cooldown. Clearing the plan keeps the partial-raise rule intact.

**Claude CLI · Second opinion.** Claude recommended clearing the spent guard plan. It questioned whether players can see a brief shield lift and suggested comparing random feints and simply waiting. On the first 500 matched seeds, continuing to fire won 295 matches, waiting through the same window won 296, the current feint won 305 and the proposed version won 314. A timed fake still needs a human readability check.

**Slower follow-up.** With a further 100–180 ms of simulated player reaction before clicking, mean damage after drawing a guard rose from 4.2 to 15.7 across 200 matches per version (seed 7412101). After drawing a duck, aiming near standing head height as the bot rose gave 18.9 damage versus 11.8 for chest aim. This comparison used the proposed guard change in both cases.

**Method.** Temporary variants of the [duel harness](../tools/duel-harness.cs) used the P30 moving player with chest aim and up to 12 cm error per axis. The first screen started at seed 2712101. The main comparison used 500 matches from 5562101 and 1,000 from 6312101, adding 100 per match and one per round. Movement memory reset every five matches. All main matches finished. After restoring the original settings, all 14 strategy summaries in the standard 700-round run matched the P30 baseline.

**Owner decision · Try · 2026-12-23.** Playable in Unity. When the player reveals a fake, the bot spends its planned guard if its shield has started rising. A busy bot that never lifted the shield keeps its plan. No changes to inputs, timings or shield cooldown. Check whether the brief shield lift is easy to spot in a duel.

**Implementation check · Codex.** The live bot reproduced both trial batches across 1,500 muted matches. It blocked 0 of 1,539 follow-ups after taking the bait, down from 667 of 1,545. All 14 strategy summaries in the 700-round run without player feints matched the previous build. [The Play mode check](../tools/check-bot-aim.cs) passed for Q from ready, Q during a raise and a bot already firing. All 114 EditMode tests passed.

**Owner playtest · Recorded by Codex · 2026-12-23.** The player couldn't see the bot use its shield after a fake. The shield starts lifting during the raise and folds back as soon as the fake is revealed, before it fully opens. In the scripted trial, 1,539 of 5,788 follow-up shots came after a shield lift. Keep this as a readability issue for a later presentation pass. No tuning change.

**Owner decision · Accepted · 2026-12-23 · Recorded by Codex.** Keep the playable revision. A feint spends the bot's planned guard only if the shield starts to rise. Defer the brief shield lift's visibility to animation polish.

### P26 · Lean while strafing

**Owner idea · Recorded by Codex · 2026-12-22 · Not tried.** Let players move along the line and lean independently to make their next position harder to predict. Today free movement shifts the whole fighter, while the separate lean mode moves the hips and torso over planted feet.

**Proposed trial.** Keep A/D and S. Hold a side mouse button to lean left or right, with Z/X as keyboard alternatives. Releasing it returns the torso over the current stance. Keep Q and E for feint and stim. Try 15 cm of head travel over 120 ms in either direction, without moving the feet or delaying mouse aim. Limit the combined head position to the current ends of the line. Give both fighters the same range and timing.

**What to watch.** Can you sell a move right while your feet travel left? Can an opponent see that the head moved while the lower body stayed exposed? Compare with free movement alone, including opponents aiming at the chest. Reconsider if rapidly alternating leans dodges most shots, if the edge limit feels sticky or if the controls interfere with aiming.

**Owner decision · Try. Result · Codex · 2026-12-23.** Playable in free movement. Both fighters get 32% of a step (15 cm) over 120 ms each way, clipped to the rail. Releasing the button, ducking, guarding or injecting returns the head over the feet. The bot tries a lean on 60% of sideways defenses, half of those with planted feet. It holds for 300 ms. The bot reads head travel for P20 and P22. Set `strafeLean` to zero on Halfstep to compare with the original free movement.

**Muted Play mode.** I verified A/D with opposite leans, simultaneous Z+X, mouse back and forward, release and the camera displacement through virtual Input System devices. In a separate 50-round check (seeds 1701–1750), the player tracked the chest and alternated held leans at each lock. The bot leaned in 35 rounds, combining it with a strafe in 20. Both sides leaned in both directions. All rounds finished and the head stayed inside the rails.

**[Standard harness](../tools/duel-harness.cs), before → P26.** Same seeds, shields on, 50 rounds per strategy, zero unfinished. The standard scripts never press lean, so these rows measure how existing strategies fare against the updated bot. The extra bot choices change the random sequence. These runs don't establish a human balance verdict.

| Strategy | Player wins / 50 | Player hits/shots | Bot hits/shots | Mean round |
| --- | --- | --- | --- | --- |
| eye level | 15 → 13 | 86/242 → 77/228 | 155/190 → 155/182 | 7.71 s → 7.24 s |
| upper chest | 9 → 5 | 133/266 → 132/251 | 175/213 → 173/205 | 8.75 s → 8.36 s |
| chest line (old start aim) | 13 → 13 | 162/257 → 158/257 | 171/201 → 167/204 | 8.35 s → 8.36 s |
| belly | 12 → 10 | 175/261 → 171/256 | 165/205 → 165/204 | 8.49 s → 8.36 s |
| hip band | 1 → 1 | 76/246 → 82/238 | 184/216 → 179/211 | 8.14 s → 7.94 s |
| boot | 1 → 0 | 169/240 → 170/236 | 183/210 → 180/207 | 7.93 s → 7.74 s |
| eye level, wait | 10 → 12 | 77/197 → 79/190 | 211/237 → 203/228 | 9.31 s → 8.95 s |
| chest line, wait | 6 → 7 | 126/196 → 126/191 | 216/240 → 213/234 | 9.45 s → 9.23 s |
| eye level, always right + counter | 1 → 1 | 16/192 → 18/190 | 225/241 → 223/239 | 9.17 s → 9.09 s |
| eye level, always duck + counter | 0 → 0 | 37/103 → 37/103 | 150/153 → 150/153 | 5.47 s → 5.48 s |
| eye level, right, left, duck + counter | 1 → 1 | 31/212 → 24/213 | 211/261 → 211/262 | 9.93 s → 10.00 s |
| chest, right, left + counter | 0 → 1 | 108/217 → 114/224 | 231/267 → 230/273 | 10.40 s → 10.59 s |
| chest, right, left + re-aim | 15 → 18 | 146/215 → 151/218 | 211/250 → 210/250 | 10.07 s → 10.08 s |
| chest, right, duck, left + re-aim | 22 → 28 | 153/224 → 159/226 | 193/252 → 184/248 | 10.34 s → 10.28 s |

**Sidestep animation · Codex · 2026-12-23.** Both fighters now step as they travel. Leg hit zones follow the animated limbs. The [standard harness](../tools/duel-harness.cs) ran the same 700 seeded rounds in the daylight scene before and after the animation. All 14 strategies kept their win counts and all rounds finished. Only two rows changed.

| Aim | Wins / 50 | Player hits/shots | Bot hits/shots | Mean round |
| --- | --- | --- | --- | --- |
| Hip band | 1 | 82/238 → 67/238 | 179/211 → 179/211 | 7.94 s → 7.94 s |
| Boot | 0 | 170/236 → 163/234 | 180/207 → 179/206 | 7.74 s → 7.68 s |

In muted Play mode a ray through a raised boot registered a leg hit. The camera stayed level during lateral movement. Check by hand whether the lowered pistol's sway is comfortable and the lead foot makes changes in direction easier to read.

**Upper-body weight transfer · Codex · 2026-12-23.** The belt shifts toward the planted boot while the shoulders turn the other way. Both follow the existing stride. In muted Play mode, the camera, eyes, muzzles and upper-body hit zones stayed fixed relative to the same stance without the animation across 2,808 poses. All 14 rows of the 700-round comparison matched the leg animation baseline above.

**Duck and lean animation · Codex · 2026-12-23.** The fighter now sits back, opens the knees and tucks the chin when ducking. The near shoulder leads a lean while the head stays more level. Both use the current movement pose without extra smoothing. Across 5,148 poses in muted Play mode, the camera, eyes, pistols, muzzles and colliders matched their pre-change transforms exactly. The same 700 seeded rounds reproduced all 14 rows above. In a live duel, check whether you can read the direction of a lean with the pistol raised.

**Idle and folding shield · Codex · 2026-12-23.** The jacket rises up to 8 mm with each breath and the hips shift up to 18 mm to either side. Both settle as the pistol comes up. In a visual trial at the existing 150 ms guard time, swinging the plate from the back traced a 1.82 m arc. A compact forearm mockup traveled 0.58 m and stayed closer to the arm. The playable version uses nine sliding panels on both fighters. The [guard check](../tools/check-guard.cs) covers raising, lowering, exposed body parts and disabling shields. All 14 strategy summaries matched the previous 700-round run. Check whether the folded shield stays out of the way in first person and whether the fully open guard is easy to recognize.

**First-person wrist mount · Codex · 2026-12-23.** The folded shield now sits on the visible left forearm at 21% of its previous first-person width and height. The wrist turns as the shield opens to the original size in 150 ms. We replaced the rival's exposed fingers in first person with a curled leather glove and the pistol arm's cuff. Both before and after the glove change, the camera, weapons and colliders matched the baseline in 5,148 poses in muted Play mode. The guard check passed and all 14 strategy summaries matched the previous 700-round run.

### P27 · Remember one early trigger press

**Owner feedback · Recorded by Codex · 2026-12-23 · Not tried.** Firing feels sluggish and encourages repeated clicking to get the next shot out. The pistol ignores presses during its 1.1 s recovery, even just before it becomes ready. An accepted press then starts a 240 ms raise and a 260 ms commitment.

**Proposed trial.** Remember one trigger press in the last 150 ms of recovery. Start the raise on the first legal tick, tracking live aim until commitment. Extra taps cannot stack. Discard the press on guard, stim, feint, pause or round end. Show the last stretch of recovery on the existing weapon indicator. Keep the current shot timings for this comparison.

**What to watch.** Can a player fire on rhythm with one click per shot? Count ignored taps, unwanted follow-ups and shots fired after changing intent. Compare with rapid clicking. If the first shot still feels slow, test the shorter P02 raise separately and check whether defenders can still read the glint and counter.

**Reviews and decisions**

**Owner decision · Try · 2026-12-23.** Test the buffer with the current pistol timings.

**Result · Codex · 2026-12-23.** The weapon indicator shows **[LMB] QUEUE SHOT** and then **SHOT QUEUED**. Set Fire Buffer Time to zero on Halfstep to compare. In muted Unity Play mode, a single early click, repeated clicks during recovery and a click on the first ready tick all locked on tick 98 and fired on tick 112. The first shot fired on tick 28 in each run. A click outside the window produced no follow-up. Guard, stim, feint, pause and restart each canceled the queued press. The buffer stores no aim direction. Whether one click feels reliable during a real exchange remains open.

**Timing comparison · Codex.** I ran the [duel harness](../tools/duel-harness.cs) twice with seeds 1701–1750, 14 strategies and 700 rounds per run. The first run pressed fire when ready. The second allowed each strategy to press once during the buffer window if its shot was already due. All 14 summaries matched exactly for wins, hits, shots and mean round duration. Both runs completed every round.

**Fix · Claude (Opus 5.6) · 2026-12-23.** Holding guard while the shield couldn't move cleared the queue and ignored late clicks, although the weapon indicator still offered **QUEUE SHOT**. Guard now clears the queue only when the shield can move.

### P28 · Shield cooldown on partial raises

**Owner feedback · Recorded by Codex · 2026-12-23 · Not tried.** Some shield presses seem to do nothing. In a muted test of the current rules, tapping guard for one 20 ms tick and releasing it triggered the same two-second cooldown as a full block. During pistol recovery an available shield started moving on the first tick. Holding guard immediately after starting a duck took until tick 45 to start raising it.

**Proposed trial.** Only start cooldown when lowering a shield that reached full coverage. Keep the existing raise time, full-block cooldown and duck restrictions. Test whether a quick second press responds reliably and whether repeatedly flashing a partial shield gives an unfair advantage.

**Owner decision · Try · 2026-12-23.** Apply P28 to both fighters. A full raise still costs two seconds once the shield folds away, even if it blocked no shot.

**Result · Codex · Muted Unity Play mode.** After a one-tick tap and release, the next press started raising the shield on tick 1 instead of tick 101 and reached full coverage on tick 8 instead of tick 108. Each tick lasts 20 ms. Across 70 partial raises per fighter and 1,152 chest traces in both directions, only full shields blocked shots. Both fighters still incurred the full cooldown after lowering a fully raised shield. Holding guard at the start of a duck still took until tick 45 to start raising it.

**Balance check · Codex.** The [duel harness](../tools/duel-harness.cs) ran 14 strategies with seeds 1701–1750. Both the P05 baseline and P28 recorded 213 player wins and three unfinished rounds out of 700. Upper chest lost one win and belly gained one. No strategy's mean round length changed by more than 0.05 s. Whether tapping the shield works as a convincing bluff remains open.

### P29 · Raise the shield out of a duck

**Owner decision · Try · 2026-12-23.** Remove the wait for shield input after ducking for both fighters.

**Trial · Codex.** An available shield starts unfolding immediately, even during the duck. The fighter stands up as it opens. A short tap ends the duck without spending shield cooldown. The next dodge, sideways movement and stim still use the original recovery timer. Watch whether interrupting a duck feels responsive and whether a quick shield tap makes it too easy to vary the length of a duck.

**Result · Codex · Muted Unity Play mode.** Holding guard just after starting a duck moved the shield on tick 1 instead of tick 45. It blocked on tick 8 instead of tick 52. Tests at 45 points in the duck and recovery traced 720 chest shots in both directions. Only the fully raised shield blocked. The bot also raised it from a crouch in response to a pistol raise. At all 44 tap timings, dodge recovery matched a fighter who never pressed guard.

**Balance check · Codex.** The [duel harness](../tools/duel-harness.cs) ran the same 14 strategies and seeds 1701–1750 as P28. Scripted player wins rose from 213 to 215 in 700 rounds, with three unfinished in each run. Both extra wins came from aiming at the upper chest. The scripts don't deliberately tap guard to shorten a duck.

**Duck cancel playtest · Codex · 2026-12-23.** Keep the tap as it is. In 1,800 muted first-to-three matches (6,644 rounds), none of the tap strategies beat the corresponding ordinary duck. The table shows the larger follow-up runs. Each row used the same 100 match seeds across its variants.

| Player strategy | Ordinary duck | Tap to stand up |
|---|---:|---:|
| Strafe, duck every 1–2.2 s, fire five clicks a second | 93 wins | 90 wins with a 60 ms tap 120 ms into each duck |
| Same movement, tap only if crouched at the glint | 93 wins | 90 wins reacting 160–240 ms after the glint |
| Duck 140–220 ms after the pistol starts rising, then counter | 7 wins | 5 wins with a 40–100 ms tap starting 60–100 ms after the duck |

The last strategy took fewer headshots but more torso hits. Damage per incoming shot fell from 25.34 to 24.67 before limiting damage to remaining HP. In 378 timing combinations, no tap dodged both a centered head shot and a centered low shot. Timing the tap exactly 80 ms before impact won 3/100 matches.

**Full shield.** Claude suggested testing an early duck to draw a low shot, then holding guard. A scripted duck 60 ms after the raise began followed by guard at 180 ms won 97/100 against 86/100 for guard at 180 ms alone. With a 140–220 ms reaction, immediate guard won 82/100. Ducking first and holding guard 60–100 ms later won 62/100. Waiting the same total time to guard without ducking won 50/100. All three used a late duck when guard was unavailable.

**Method.** Temporary variants of the [duel harness](../tools/duel-harness.cs) used the live bot with feints and reset its memory every five matches. Starting seeds were 342101 for the pilot, 722101 for counters and 932101 for movement, plus 100 per match and one per round. Scripts tracked the chest with up to 12 cm error per axis. Counters fired 400–560 ms after a rival shot when ready. No script read hidden aim height.

**Claude CLI · Second opinion.** Claude reviewed the pilot, counter and timing results. Keep the tap. Check how reliably guarding on the pistol raise beats the bot before changing shield timing. The 60 ms duck depends on anticipation. Fixed scripts with very high or low win rates can hide smaller advantages against human opponents.

### P30 · Bot response to rapid fire

**Codex · 2026-12-23 · Testing.** The owner asked why P29's strafe and duck script won 93/100 and requested trials without adding lag. All changes were temporary in muted Unity Play mode. Pistol, input, shield and movement timings stayed fixed.

**Reproduction.** The original script reproduced 93/100. I found that it counted the countdown toward its first duck, so it always ducked on the opening tick. Starting the movement clock at the first live tick produced 91/100. Standing still and shooting at the same cadence won 89/100. The opening duck explains little of the advantage.

**Why it wins.** The player keeps firing while the bot waits 150–500 ms after recovery, sometimes guards or feints, and often ducks into a chest shot. Moving sideways made the bot miss 578 of 867 shots when the player shifted over 9% of a step between lock and impact. But it moved the player's own muzzle too. Strafing alone yielded 8.4 damage per shot on both sides. Adding ducks periodically planted the player's feet. Player damage per shot rose to 15.2 and bot damage to 14.1. The player fired 2,525 times to the bot's 1,706. All 212 player headshots in that run hit a ducking bot.

**First trial.** After two visible player shots at most 1.4 s apart in a round, change the bot's next decisions until a slower pair or a new round. For offense, shorten the extra wait after recovery to 0–100 ms. For defense, duck 24% instead of 68%, otherwise step or lean. React 140–220 ms after the glint instead of 200–300 ms. For the existing 20% guesses, move 240 ms after the raise instead of 320 ms. No access to future inputs or changes to a locked shot.

| Bot change | Player wins in 300 matches | Player / bot shots | Mean live round |
|---|---:|---:|---:|
| Current | 286 | 8,149 / 5,153 | 7.9 s |
| Shorter wait | 244 | 8,292 / 6,232 | 7.5 s |
| Changed defense | 243 | 9,449 / 6,202 | 8.7 s |
| Both | 186 | 9,078 / 7,035 | 8.1 s |

**Claude CLI · Second opinion.** Claude suggested testing the pause separately from leading a moving target. A 14 cm lead based on earlier movement lost 39/40 matches, a random lead lost 38 and the current bot lost 37. Claude recommended checking for a way to bypass the response by firing slightly slower, then trying a gradual change. At 1.30 s between clicks the player won 37/100 against the first trial. At 1.45 s they won 71/100, identical to the current bot. Keeping normal defense timings while changing the wait and duck frequency still allowed 78/100 wins with rapid clicks.

**Gradual response.** Measure the last two player shots in the round. Use the full adjustment up to 1.22 s apart and normal behavior at 1.64 s or more. Interpolate between them. The faster reaction version brought wins at 1.30 and 1.45 s to 50 and 43 of 100 respectively. Claude preferred a second version that leaves genuine reactions at 200–300 ms. It keeps the same adjustments to the extra wait and duck chance, but anticipates the shot on up to 72% of raises instead of 20%. A guess starts a defense 240–320 ms after the visible raise, even if it turns out to be a feint.

| Player strategy | Current wins / 100 | Gradual response with guesses / 100 |
|---|---:|---:|
| Strafe, duck, click every 200 ms | 93 | 61 |
| Strafe without ducking | 67 | 36 |
| Stand and shoot at chest height | 94 | 53 |
| Stand and shoot at head height | 42 | 10 |
| Stand and shoot at belly height | 88 | 36 |
| Guard and counter | 90 | 86 |
| Mix evasions after the glint and counter | 97 | 93 |

Mean live round length for the first row went from 7.9 to 8.1 seconds. The bot's hit rate changed from 53% to 55%. The player fired 57% more shots than the bot before and 29% more after. The bot was ducking for 51% of player shots before and 30% after.

**Can a player fool it?** Claude suggested feinting after two rapid shots and firing as soon as the pistol recovered. In 300 more matches per strategy starting at 2712101, the bot moved during 770 of 1,253 feints. Mean damage on the third shot rose from 10.39 to 11.83, but match wins only rose from 176 to 179. A feint can draw movement. Automatically repeating it showed no clear match advantage.

**Recommendation · Codex.** Try the gradual version with guesses in the Editor. It also brought player wins at 1.30 and 1.45 s to 51 and 42 per 100 respectively, and a repeating 1.2, 1.2, 1.6 s pattern from 79 to 37. Watch whether frequent guesses look believable and whether firing a deliberate headshot still feels worth it. Timed counters remain very strong. Leave P29, the pistol timings and input handling alone.

**Method.** Temporary variants of the [duel harness](../tools/duel-harness.cs) ran first-to-three matches, resetting bot memory every five matches. The reproduction kept P29's ready-only clicks. Subsequent rapid-fire scripts pressed every 200 ms from the first live tick, including the P27 buffer window. They tracked the rival horizontally with ±12 cm aim error per axis, aimed 55 cm down from their own eyes unless noted, reversed every 280–800 ms and ducked every 1–2.2 s after a 0.5–1.68 s opening delay. Both fighters could use the stim. Timed counters moved 160–240 ms after the glint or guarded 180 ms after the raise, then fired 400–560 ms after the enemy shot when ready. Each comparison reused seeds, adding 100 per match and one per round. Starting seeds were 932101 for reproduction, 412101 for lead, 1472101 for the first table, 1742101 for the timing boundary, 2012101 for gradual timing and 2392101 for the second table.

**Owner decision · Try · 2026-12-23.** Play the gradual version with guesses. Use only the interval between the last two shots fired in this round. At full strength the extra wait is 0–100 ms, duck chance is 24% and guess chance is 72% with movement starting 240 ms after the raise. Normal reactions still take 200–300 ms after the glint. Set both Rapid Fire Intervals on Halfstep to zero to compare with P29.

**Implementation check · Codex · Muted Unity Play mode.** All seven rows in the second table reproduced the trial results across 700 matches. The separate [standard harness](../tools/duel-harness.cs) went from 215 player wins and three unfinished rounds with P29 to 138 wins and zero unfinished rounds with P30 in 700 rounds (seeds 1701–1750). With P30 off and on, the same inputs fired on ticks 20 and 78, started a duck on tick 79 and reached full guard on tick 87. The bot aim regression check passed.

## Next comparison · Codex and Claude · 2026-12-22

These reviews summarize Claude CLI's independent reading of the brief and proposal log and my review of the code, prior Play mode checks and the P16 run. Neither of us played a new session for this review. The recommendations leave owner decisions open.

**Codex.** Test whether watching the rival beats choosing a dodge at random. In the P16 run with a 60 s round cap, random left, right or duck plus precise chest re-aim won 149/188 rounds and 49/50 matches. Alternating left and right with the same re-aim won 12/162 rounds and 0/50 matches. Standing still and firing at belly height won 119/202 rounds and 35/50 matches. The varied script reacts exactly 200 ms after the glint and counters 480 ms after the shot. It never uses the horizontal aim cue. These results leave little room to reward a deliberate read at that timing.

**Next test.** Compare 200 and 140 ms center to edge, keeping commitment at 260 ms. At each speed replay the same seeds and reaction delays for a fixed pattern, random movement and a defender stepping away from the visible amber tick. Give the last two the same duck frequency and re-aim. Split results by reaction delay and whether P20 predicted the answer. Count hits avoided per 100 shots that would otherwise connect, plus round wins and unfinished rounds. Use standing belly fire as a control. Prefer a speed only if reading the tick avoids more hits than random choices across adjacent timings and repeated patterns remain punishable.

**Claude.** Start with a human A/B comparison of those speeds in A–B–B–A order. Log glint-to-input time, hit outcomes, predictions, stim use and voluntary rematches. Ask players to explain hits. I would screen timings in the harness first because the earlier 140 ms trial still took 164 hits in 255 shots. A faster setting needs evidence before it becomes the default.

## Playtest · Claude (Opus 5.5) · 2026-12-20

**Method.** This was not hand play. I drove SampleScene in Play mode with scripts on seeds 1701–1750, then froze six moments and looked at the Game view: the glint, a free-movement dodge, the player's guard, the bot's guard, a step and the end screen. Working tree on top of `7b89299`. All 34 EditMode tests pass and the console has no errors. No scene or tuning change was saved. Scripts can't judge mouse feel, reaction at real speed or whether another round sounds fun, so the owner still needs to play.

**Harness, scene settings, wins out of 50.** (Unfinished rounds in brackets.)

| Strategy | Free, shield on | Free, shield off | Steps, shield on | Leans, shield off |
| --- | ---: | ---: | ---: | ---: |
| Chest line, fire when ready | 10 | 21 | 9 | 43 |
| Boot, fire when ready | 5 | 5 | 0 | 36 |
| Chest, right, left + re-aim | 50 | 50 | 22 | 50 |
| Chest, right, duck, left + re-aim | 50 | 50 | 48 (2) | 50 |
| Hits taken in that last row | 100/254 | 65/161 | 0/290 | 0/177 |

**Player shield, free movement, shield on.**

| Strategy | Wins | Shots taken | Blocked | Mean round |
| --- | ---: | ---: | ---: | ---: |
| Fire at chest whenever safe | 19 | 120/139 | 0 | 6.72 s |
| Guard every raise, counter at chest | 32 | 66/149 | 60 | 7.51 s |
| Obey the RIVAL AIM word, counter at chest | 49 | 18/157 | 77 | 8.45 s |
| Hold guard forever | 0 (4) | 95/234 | 139 | 10.55 s |

**What I'd keep.**

- **Moving and staying put (P15).** Steps are the only mode where the alternating re-aim doesn't win outright (22/50), and the edge read works.
- **The shield (P17).** Clearly readable on the bot, a real second answer, and turtling loses.
- **Hit labels and tracers (P06).** They explain every frame I froze.
- **The mode line on the end screen.** It makes comparing modes easy.

**What I'd change next.**

1. **[P19](#p19--stop-the-hud-from-naming-the-rivals-target-height).** Remove the height word from RIVAL AIM. It's the cheapest change and the biggest exploit.
2. **[P20](#p20--bot-reads-free-movement)**, or make steps the default until then. See the review under P18.
3. **Drop leans from the F cycle.** The decision is already made, and every lean counter still takes zero hits.
4. **Small HUD fix.** Replace "GUARD BUSY" with nothing, and show only the cooldown. It appears during every dodge recovery.
5. **Then revisit [P04](#p04--give-a-missed-shot-a-brief-opening-for-a-counter) and [P05](#p05--test-faster-recovery-separately).** Every mode still has a 50/50 script, and every one of those scripts relies on the 1.1 s recovery after a miss.

## Strategy playtest · Codex · 2026-12-20

I ran [the baseline harness](../tools/duel-harness.cs) in SampleScene before and after the experiments on `7b89299`. All 11 rows matched the [P14 table](#p14--smooth-movement-between-combat-ticks) both times. Temporary Play mode scripts drove the duel's combat ticks, bot and hit shapes. Unless noted, each comparison used seeds 1701–1750, a 20 s limit, chest aim 55 cm below the eyes, a 200 ms response to the glint and a counter 480 ms after the rival fired. No scene or gameplay changes were saved.

I also watched the Game view through captured frames of scripted exchanges. In a real-time three-position round on seed 1701, the opening step cleared a shot. The next duck and return cost 35 and 18 HP. Two torso hits and a final hit on the ducked head won at 47 HP in 7.40 s. Against the every-other-shot guard, aiming head, chest, head won in 3.92 s. The step gave me a more interesting next decision. Once I knew the guard rhythm I could repeat a sequence.

**Try P15 first, on its own.** Compare three positions and duck against the returning lean. Count intentional changes of direction at the edge, missed inputs and voluntary rematches. The scripts can measure dominant strategies. They can't judge mouse feel, motion comfort, whether the tells make sense to a new player or whether another round sounds fun. No proposal is adopted here.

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
