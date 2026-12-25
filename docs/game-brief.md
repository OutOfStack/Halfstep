# Halfstep game brief

[Current prototype](../README.md) · [Playtest questions](#what-to-watch-for) · [Gameplay review log](proposals.md)

Three amber lights go out. Across the platform, a duelist in a battered leather jacket raises a mechanical arm. You slip left. Their shot chips your shoulder plate. You have time for one clean shot before they can fire again. Do you aim for the visor, the gun arm, or the knee they keep dodging on?

![Early concept art of a robot duelist facing the player's pistol on an industrial lift](halfstep-concept.png)

*Early concept art. Keep the readable silhouette and worn materials. Push the arena toward darker industrial spaces.*

## What we've decided

- **Combat.** Aim freely in first person. Both fighters use a 100 ms pistol raise, 260 ms commitment and 750 ms recovery. Each can feint once per round and queue one shot in the final 150 ms of recovery. Use the [pistol damage table](#first-playtest). Weapons have believable weight and recoil.
- **Matches.** First to three round wins. Show the score and replay draws at the same score. Each round starts with full health and one countdown. A well-timed dodge gives you a chance to shoot back before your opponent can fire again.
- **Loadout.** Before the countdown, [preview weapons and choose equipment](proposals.md#p35--shared-loadout-screen) for both fighters. Apply changes when starting a new match.
- **Weapons.** Choose the pistol, six-shot Longspur or double-barrel Rattler for the match, or rotate through them in that order. Keep the [Longspur's exposed cylinder and high hammer](art-and-assets.md#longspur-revolver) visible in first person so it stands apart from the pistol. Empty revolvers and shotguns reload automatically.
- **Skills.** Both fighters get one use per match of the selected skill. The default stim restores up to 20 HP over one second. Quick Hands speeds up one recovery or reload instead.
- **Movement.** Hold A or D to move freely along the line. Travel from center to edge takes 260 ms. Lean independently while standing or moving. Duck in place and keep enough recovery to punish a bad guess. Smooth movement between combat ticks while resolving hits at the exact combat pose.
- **Shield.** Raise the shield immediately out of a duck. A partial raise can be retried immediately. A fully raised shield blocks torso shots and costs two seconds of cooldown once lowered.
- **Aiming and feedback.** Start at eye level. Keep the crosshair centered and mark the committed shot separately. A full dodge should clear the center line above the hips. Show tracers, impacts and hit labels. Show the rival's horizontal aim and leave the height uncertain.
- **Bot.** React to the glint or anticipate the raise. Punish predictable dodges, aim lower against early ducks and adapt to rapid fire. Retain [learned movement patterns](proposals.md#p20--bot-reads-free-movement) across rematches. Start tracking the player's firing rhythm afresh each round.
- **Characters.** Pick a base fighter, then customize weapons, clothing, armor and mechanical parts. A different fighter should still be recognizable after changing gear.
- **World.** A gritty industrial tournament connects different realities. A tactical officer, a gunslinger and a humanoid mech can share the same arena. Scuffed metal, worn fabric, practical lighting and visible repairs tie them together. Aim for realistic 3D proportions and materials.
- **Multiplayer.** Play private one-on-one matches with shared equipment. Bounty upgrades stay in the campaign.

## High Noon

Choose **High Noon** on the loadout. Pick Rust Jack or Sable and enter a name. The other player sees your chosen fighter. On the same local network leave the address blank. For internet play enter the same [relay URL](../tools/HighNoonRelay/README.md) on both computers. The host clicks **Create Room** and shares the six-character code. The friend enters the code and clicks **Join**.

The host sets the shared weapon or rotation, skill and shield rule. Changing equipment clears the guest's ready check. Both players click **Ready Up** to start. Movement, aim, shields and feints use the usual controls. The number under the score shows the round-trip time in milliseconds.

The first player to win three rounds takes the match. Both click through each recap. After a match the room shows the series score and allows new gear for the rematch. **Esc** opens a leave prompt while play continues. Leaving or losing the connection ends the room. Make a new room to play again.

## Bounty Run

Select **Bounty Run** from the loadout. Start at Redrock Station against Rust Jack, descend to Nightfall Mine to face Sable, then challenge the Warden at the Foundry. His visor is exposed above his guard. He commits his shield early, so use **Q** to draw it out. Click to skip a lift ride or portrait. Each match keeps the normal countdown.

First to three rounds wins a match. First to two matches claims the contract. A draw replays the round. Losing two matches to the same rival ends the run.

| Contract | Standard | High stakes, win 2–0 | High stakes, win 2–1 |
| --- | ---: | ---: | ---: |
| Rust Jack | 100 | 200 | 50 |
| Sable | 150 | 300 | 75 |
| The Warden | 250 | 500 | 125 |

Change the shared weapon (**R**) or skill (**T**) on each board. Shields are always on for both fighters during a run. Equipment purchases affect only the player and last through the remaining contracts.

| Upgrade | Credits | Effect |
| --- | ---: | --- |
| Flash Coil | 100 | Halves the cooldown after a full shield raise. |
| Double Bluff | 100 | Grants a second feint each round. |
| Reserve Cell | 200 | Refreshes the stim or Quick Hands at the start of every round. |

Spend credits between stops or keep them. The unspent bank at the summit is your score. A new run starts empty. Only the best completed score persists locally. The report's time counts fighting and countdowns. **Esc** pauses a fight. **L** asks before abandoning the run. The standalone controls below apply outside Bounty Run.

## Controls and HUD

Both fighters share one loadout. The screen opens with pistols, stims and shields selected. Click the options or use **R**, **T** and **G** to preview changes. Rotation starts with pistols. **Start Duel** starts a fresh match. Wait for the three amber lights to go out.

Pick **Rust Jack** for an opponent who reads your habits and counters, or **Sable** for a quicker draw. In free movement Sable crosses the deck before her opening shot and moves again between shots. Her hat brim is cosmetic. Both opponents use the same body zones, weapon timings, equipment rules and damage. Changing rivals clears movement memory.

The chosen rival's portrait plays during the existing countdown. Left click to skip the portrait and return to first person. The lights still determine when you can fire. Later rounds and instant rematches go straight to first person. After the last hit, the winner salutes or lowers their weapon. Click through the animation at any time.

Press **L** to reopen the screen, including after a match. **Esc** or **Back to Match** discards your edits. Starting with the same loadout preserves the bot's movement memory. Changing equipment clears it. Outside the menu, **R**, **T**, **F** and **G** still switch immediately and reset the match and memory.

| Control | Action |
| --- | --- |
| Mouse | Aim |
| Left click | Raise the weapon and fire |
| L | Open the shared loadout or close it without changes |
| R | Cycle both fighters through pistol → Longspur revolver → Rattler shotgun → rotating weapons |
| T | Switch both fighters between the stim and Quick Hands |
| Q | Fake a raise, or cancel your current raise before the glint. Once per round. |
| A / D | Hold to move left or right. Release to stop. In step or lean mode, tap once per move. |
| Z / X or mouse back / forward | In free movement, hold to lean left / right while standing or moving. Release to straighten up. |
| S | Duck and stand up in the same position |
| F | Cycle through free movement → three positions → leans |
| G | Toggle shields |
| Hold right mouse | Raise the shield when enabled. Release to lower it. |
| E | Use your equipped skill once per match |
| Esc | Pause or resume |
| Left click while paused | Resume |
| A / D after a round | Page through a long round log |
| Left click after a round | Continue, replay a draw or start a rematch after the final score |

**Round log.** Read from top to bottom. Each shot shows who fired, what they hit and how much health the target lost. Blocks and misses deal zero damage. Feints appear when the weapon starts to lower. Green stim entries show health restored to the named fighter. A shot during a heal splits the gain into before and after. Times start when the countdown ends.

**[Feints](proposals.md#p25--feint-before-commitment).** Tap **Q** when ready to fake a shot, or press it during a real raise to back out. You can move while lowering the weapon. You can't fire or guard for those 320 ms. A glint always means a real shot. The rival tries a bluff after two consecutive early defenses. If you see **RIVAL FEINT**, you have an opening to fire.

If the rival starts lifting its shield against your fake, it spends its planned guard. It can still dodge or shoot back when you follow up. If the shield stays down, the rival keeps its plan.

**[Weapon raise](proposals.md#p02--shorten-the-pistol-raise).** Keep aiming during the 100 ms raise. When the cross turns amber, the shot direction locks. You can still look around.

**[Longspur revolver](proposals.md#p31--longspur-revolver).** The Longspur's hammer draws back during the raise. After the glint, its cylinder turns one chamber before the hammer drops. A feint releases the hammer without spending ammunition. Misses and blocked shots consume a round.

| Weapon | Glint to shot | Recovery | Head | Torso | Gun arm | Guard arm | Leg |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Pistol | 260 ms | 750 ms | 40 | 25 | 13 | 11 | 15 |
| Longspur | 350 ms | 900 ms | 48 | 34 | 17 | 15 | 20 |

**[Rattler shotgun](proposals.md#p32--rattler-shotgun).** The Rattler uses a 350 ms commitment and 900 ms ordinary recovery. The center pellet deals 10 damage. Six pellets in a fixed ring each deal 5. A full blast deals 40 regardless of body part. The shield stops only the pellets it catches. The round log shows the number of damaging pellets, first exposed location hit and total HP lost.

Against the Rattler, rivals choose a duck on at most 12% of dodges. They favor sidesteps and leans because ducking can put their torso directly in the path of a low blast. Rivals still wait 200–300 ms when reacting to the glint.

**Reloading.** Each round starts full. The Longspur swaps its cylinder after six shots (1.8 s). The Rattler breaks open after two blasts (2 s). The automatic reload replaces the last shot's recovery. Both hands are busy, so the shield and stim are unavailable until the weapon closes. You can still move, duck and lean. Watch the lower-right ammunition count and the **RIVAL RELOADING** cue. The pistol needs no reload.

**[Weapon rotation](proposals.md#p33--weapon-rotation).** Both fighters start with pistols. Each new round advances to revolvers, shotguns, then pistols again. A draw advances the weapons and leaves the score unchanged. Rematches keep the selected mode and return to the start of the rotation.

**[Quick Hands](proposals.md#p34--quick-hands).** Choose this instead of the stim. Press **E** during recovery or reload, before the shot queue opens. Your hands work at double speed for up to 600 ms, saving at most half the remaining time. You keep the normal raise and glint. Both fighters get one use per match.

**[Shot indicator](proposals.md#p11--decide-whether-your-own-dodge-moves-your-committed-shot).** Moving or ducking carries the muzzle with you. If the shot shifts, a diamond marks where you aimed at lock. A line connects it to the amber cross where the shot is headed.

**[Queuing a shot](proposals.md#p27--remember-one-early-trigger-press).** During the final 150 ms of recovery or reload, the weapon indicator shows **[LMB] QUEUE SHOT**. Click once to queue the next raise. **SHOT QUEUED** confirms the press. Keep aiming as usual. Extra clicks don't stack. Raising the shield, stim, feint, pause and the end of the round clear the queue. Holding guard while the shield recharges leaves it alone.

**Rival aim.** In free movement, the white tick on the bottom bar tracks your head. A short white line below it marks your feet while leaning. The amber mark above it shows where the rival is aiming along the line. The rival remembers how you answer from each spot, across rematches. Repeat the same move or duck there and it starts aiming for it. **Rival aim** appears as the rival raises the weapon and turns amber when the direction locks. Height stays uncertain. If the mark leads your movement, try reversing at the lock.

**[Leaning](proposals.md#p26--lean-while-strafing).** Both fighters can lean about 15 cm in 120 ms without moving their feet. Hold D and Z together to travel right while leaning left. Release Z to straighten up. Your head stays inside the ends of the line. Duck, guard or heal to return upright over your feet. Movement after the glint shifts the shot origin while the firing direction stays locked.

**Sidesteps.** Both fighters lead with the foot on the side they move toward. Leg hit zones follow the knees and boots. In free movement, releasing A/D stops travel immediately and the feet settle over 100 ms. The lowered weapon sways slightly with each step while the camera stays level.

**Shield.** Hold the right mouse button as the rival's weapon rises. The shield unfolds from the off-hand forearm in 150 ms. It only blocks shots when fully raised, covering the torso down to the belt and leaving the head and legs exposed. Lower it before firing or dodging.

**[Shield cooldown](proposals.md#p28--shield-cooldown-on-partial-raises).** Release early and you can raise the shield again immediately. Once either fighter raises it fully, the two-second cooldown starts when the shield folds away, even if it blocked no shot.

**[Guarding out of a duck](proposals.md#p29--raise-the-shield-out-of-a-duck).** Hold right mouse during a duck or its recovery to start raising an available shield immediately. Both fighters stand up as the shield opens. Even a tap ends the duck. You still have to wait the usual time before ducking again.

**Rival timing.** The rival waits 450–1,150 ms before starting the first raise of a round. After recovering from a shot it normally waits 150–500 ms while ready. A torso hit gives it a one-in-three chance to prepare a guard against your next shot. It also prepares a guard after ducking into a headshot.

**[Rapid fire](proposals.md#p30--bot-response-to-rapid-fire).** Fire twice in quick succession and the rival waits less between shots, dodges sideways more and guesses more often. It decides to guess as your pistol starts to rise but moves just after the glint, so a guess can look like a quick reaction. A feint can still draw one out. The response is strongest when your last two shots were at most 1.22 s apart. It fades as you space them out, returning to normal at 1.64 s or on a new round.

**[Dodge and counter](proposals.md#p22--dodge-and-counter).** In free movement, both fighters take 260 ms to travel from center to edge. If you duck at the instant the rival fires or move more than 9% of a step between the glint and the shot, the rival has a 50% chance to aim lower on the next shot. The current shot stays locked. Watch whether moving still feels responsive and whether you want to shoot first.

**[Early ducks](proposals.md#p23--aim-against-early-ducks).** In free movement, if you're already ducking as the rival locks, it aims at standing chest height. It can still lead you sideways or aim for a duck it has learned to expect. Duck after the glint and the rival can no longer adjust that shot.

**[Stim injector](proposals.md#p16--add-a-strategy-layer).** Each fighter has one charge per match. Tap **E** when wounded, with the pistol ready, shield down and dodge recovery finished. You regain up to 20 HP over one second. You can aim and take damage during that second, but you can't move, fire or guard. Watch the charges beside both health bars. A new round restores health. A new match also restores the charges.

## How a duel works

Both fighters face each other across the platform. Moving sideways changes where you stand until you move again. Duck to lower your head in place or raise the off-hand shield to cover your chest. You have to lower it before you can move or shoot. Watch the opponent's shoulders and muzzle. Move too early and they can follow you. Wait too long and the shot lands.

Every shot follows the same sequence for the player and the bot.

1. **Raise.** The weapon starts to rise as soon as you press fire. You can still track your opponent.
2. **[Commit](proposals.md#p09--shorten-the-commitment-to-260-ms).** The barrel settles and a distinct sound and muzzle glint tell your opponent it's time to dodge. The shot direction stays locked while you look around. The pistol is set to 260 ms and the revolver and shotgun to 350 ms. The shot fires on the first combat tick at or past that time.
3. **Fire.** Each bullet or pellet hits the first shield or body part in its path at that instant. A raised shield leaves the head and legs exposed.
4. **[Recover](proposals.md#p05--test-faster-recovery-separately).** Hit or miss, the pistol takes 750 ms and the revolver and shotgun take 900 ms. You can raise an available shield immediately during ordinary recovery. An empty weapon starts its two-handed reload instead. A miss adds no movement delay.

**Learn the other fighter.** Last round, the bot ducked twice as your pistol came up. This time you aim where its head will be if it ducks again.

## First playtest

Use one bare platform, two copies of the same simple humanoid fighter, one pistol type and an instant rematch. Try a six-meter gap, then adjust until the opponent's hands and feet are easy to read. Aim with the mouse, left click to fire, move with A/D, duck with S and hold right mouse to guard. Fixed steps and returning leans remain available for comparison.

Give the bot one recognizable dodge habit with occasional variation. Give each commitment, hit and miss a distinct sound and visible cue. Aim for feedback within 100 ms of each event and consistent frame timing.

Start each fighter at 100 HP. Test location-based damage alone, without armor or temporary penalties.

| Target | Damage |
| --- | ---: |
| Head | 40 |
| Torso | 25 |
| Gun arm | 13 |
| Guard arm | 11 |
| Leg | 15 |

Two headshots leave 20 HP. A third headshot or a torso hit finishes the round. A headshot and two torso hits leave 10 HP, so even an exposed limb is enough to finish. Keep aiming, movement and firing responsive as rounds get longer.

### What to watch for

Watch how players adapt as the bot learns their responses during a first-to-three match. Record round and match lengths and count unprompted rematches separately from clicks to continue a match.

After two headshots, a full stim takes you from 20 to 40 HP, enough to survive a torso hit. Watch when players give up a countershot to heal and when they save the charge for another round.

1. Can players explain which movement made a shot miss?
2. Can they deliberately bait a dodge and punish it, or dodge a shot and fire back in time?
3. Do they deliberately choose different targets as the opponent moves or loses health?
4. Can either fighter win consistently by waiting for the other to shoot first?
5. Do players recognize the bot's habit and change their aim in later rounds?
6. Do they start a rematch without being asked, even with no rewards?

If standing still and firing as fast as possible wins, or if nobody wants to shoot first, tune the firing cue, commitment time, dodge timing and recovery together before adding equipment.

### How to build the first duel

Run combat on a fixed tick in plain C#. Pass player and bot inputs into the same rules for shooting, dodging, damage, recovery and round outcomes. Keep animation, sound and camera movement separate. Store weapon timings, damage and distances in data so they can be tuned between rounds.

Start with hit shapes attached to the moving body parts, as in the [development guide](development.md). Check that what players see through the sights agrees with what they hit, especially halfway through a lean or duck.

## Proposed changes (ideas to playtest later)

See the [gameplay review log](proposals.md) for active proposals, second opinions, decisions and playtest results.

Try these individually once the first duel works. Each is an open question.

### Timing and tactics

- **Steady aim.** Try shortening the time from commitment to fire at the cost of a more obvious tell.
- **Weapon rhythm.** Compare a revolver with a long recovery and roughly 350 ms from commitment to fire against a semi-automatic pistol with roughly 150 ms. Try each in a mirror match. Can players learn when to react and when to predict?
- **Forward steps.** Let a successful dodge earn a step forward while the rival yields the same distance. Does pressure near the platform edge change anyone's decisions?
- **Stalling.** If waiting dominates, try a timer. The fighter with more HP wins when time runs out. Check whether the leader simply stops attacking. Test slow aim drift separately.
- **Short rounds.** If rounds end before players can learn a habit, try splitting them into exchanges. Restart the countdown after the first hit or once both fighters have fired. Compare counterattack opportunities and rematch rates with continuous rounds. Treat the pitch's 20–60 seconds as a starting guess.

### Damage and feedback

- **Limb hits.** Try one effect at a time. A gun-arm hit could lengthen the time between commitment and fire on the next shot. A guard-arm hit could slow the next guard recovery. Two leg hits could shorten the next dodge. Let each penalty expire after the affected action. Can the wounded fighter still come back?
- **Reading your own pose.** If players can't tell what they left exposed, try a small HUD silhouette showing pose and armor damage. Try a one- or two-second replay from the shooter's view after the round-ending hit.
- **Armor.** Start with one breakable chest plate. Try shader masks on the shared rig for chipped plates and cracked visors. Give each chip a distinct sound. Let visible damage persist after temporary penalties wear off.

### Opponents and progression

- **Bot tracking.** Try improving the bot's aim the longer it tracks you. Can players still learn its habits?
- **Fighter variety.** Try a gunslinger who recovers from dodges faster or a heavy robot that absorbs more damage but leans more slowly. The Warden already uses different guard tactics with the shared combat rules.
- **Progression.** Award credits after wins. Try equipment grades from D to S and trade protection against weight or recovery time. For competitive matches, test equal equipment budgets so experience unlocks more choices without deciding the outcome.

### Private online duels

- **Close dodges.** In a match between friends, send the commitment cue immediately and resolve the shot against the defender's pose when it fires. Under latency, check whether both players agree on the countdown, the warning and which shots landed. Use those results to evaluate networking and rollback options before considering ranked play.
- **Hit detection.** If players disagree about close calls, compare hit shapes attached to bones with shapes calculated from lean, duck, guard and step values. Check that the animation still matches what can be hit throughout each movement.

## Further reading

Read the [original pitch](initial-pitch.md) for the full roster, weapon ideas and match format. The [Unity development and storage guide](development.md) covers the project setup and first implementation steps.
