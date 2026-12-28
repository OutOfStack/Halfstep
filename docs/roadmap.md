# Halfstep roadmap and backlog

Start here for priorities, future features and deferred experiments. The [game brief](game-brief.md) describes the rules. The [proposal log](proposals.md#status) records decisions and test results. The [art guide](art-and-assets.md) covers production details and credits.

## Next milestones

| Order | Milestone | What players get |
| --- | --- | --- |
| 1 · Playable | [Difficulty and clear menus](#difficulty-and-clear-menus) | A more forgiving route through all three bots and clear rules before pressing Play. |
| 2 · Next | [Visual overhaul](#visual-overhaul) | Better fighter models, first-person hands, animation, lighting and atmosphere. |
| 3 | [Outlaws](#outlaws) | Branching bounties, new opponents, a new arena and visible rewards. |
| 4 | [Public duels](#public-duels) | Find an opponent through a VPS without exchanging a code. |
| 5 | [The Workshop](#the-workshop) | Customize a fighter and bring that look into multiplayer. |
| 6 | [Arsenal](#arsenal) | New weapons, skills and breakable armor. |
| 7 | [Tournaments and release](#tournaments-and-release) | Competitive play, accessibility and desktop release checks. |

This is the proposed order. Look below for [unprioritized ideas](#backlog) and [what already works](#playable--high-noon).

### Difficulty and clear menus

Choose **Easy** or **Standard** on the loadout or the first bounty board. Easy gives the player more openings. Standard reproduced the original seeded results. The local choice and best score for each difficulty persist. [Rules](game-brief.md#bot-difficulty) · [Playtest results](proposals.md#p38--bot-difficulty-and-shared-rules)

**UI rule for every mode and arena** — Show the next action and who a setting affects at the point of choice. Group shared rules under **Both fighters** and personal choices under **Your fighter**. Keep details behind a selection. Use the same terms on both sides of a lobby.

| Screen | What the player should see |
| --- | --- |
| Offline duel | Weapon and skill apply to **Both fighters**. The switch reads **Shields for both**. |
| Bounty Run | **Fixed Pay** and **High Stakes** change the payout independently of difficulty. Both fighters have shields. Shop purchases apply only to you during this run. |
| High Noon | Each player chooses their appearance. The host can edit both fighters' gear until ready. Guests see the rules without edit arrows and get a warning when a change resets readiness. |
| New arenas and public duels | Show one arena preview, shared rules and a clear next action. Keep server addresses and advanced connection settings out of the default flow. |

**Check** — Before starting, a new player can say who has a shield, who can change it and what to click next. During combat the opponent, glint and guard stay readable without extra persistent instructions.

### Visual overhaul

Start with Rust Jack, the first-person arms and the Redrock lift. Use the [concept](halfstep-concept.png) and [current view](duelist.png) for a side-by-side comparison at gameplay distance and during the opening close-up. Establish the quality bar here before producing more fighters.

- **Models and motion.** Improve anatomy, hands, grips, clothing folds, armor joints, material detail and wear. Test a skinned character, cloth movement, foot contact and transitions between dodging, aiming and reloading. Preserve the eye, muzzle and hit zones. See the [character workflow](art-and-assets.md#character-workflow).
- **Lighting and atmosphere.** Compare indirect lighting, contact shadows, reflections, fog, dust, impact particles and color grading in motion. Keep muzzle flashes, the three lamps and shield edges distinct in bright and dark scenes.
- **Rendering experiment.** Investigate optional ray-traced reflections or shadows on compatible hardware. Compare image quality, frame times and input responsiveness against the same scene without them. Keep a strong non-ray-traced path for Windows and Mac. Any rendering pipeline change needs a separate decision.

**Check** — Compare the same camera positions, movements and firefights on both platforms. Keep improvements that remain visible at normal speed without making aiming feel slower.

### Outlaws

Give Bounty Run a fork after Rust Jack. Choose between Sable at Nightfall Mine and **Wraith**, a late dodger at a rain-soaked refinery. Introduce **Bastion**, a patient counterfighter, before the Warden. Show a recognizable tell and give each rival a counter the player can discover.

Try a choice between credits and the defeated rival's gear. Show Flash Coil on the shield and Reserve Cell on the forearm. Test whether the Warden inheriting an unclaimed upgrade makes the choice interesting. Keep combat upgrades inside the run. Consider persistent cosmetic rewards, unlocked fighters and a contract record. Check whether players voluntarily start another run and choose a different route.

### Public duels

Add **Find Duel** beside private **High Noon**. Start with one unranked queue on a VPS. Show search, cancel, opponent found, ready, rematch and return. Keep private room codes available for friends.

The current [relay](../tools/HighNoonRelay/README.md) forwards messages and a player's machine decides hits. For public play, have the VPS pair players, validate inputs and decide hits, damage and results. Use equal equipment rules, exclude campaign upgrades and handle incompatible versions, abuse, disconnects and timeouts. Test Windows against Mac over real internet connections with latency, jitter and packet loss before opening the queue.

### The Workshop

Preview clothing, armor, mechanical parts, glove and weapon finishes on the fighter and in first person. Keep fighters recognizable and hit zones consistent. Show the chosen look to the opponent in private and public matches. Keep competitive power independent of unlocks.

### Arsenal

Try the burst, rail and plasma pistols one at a time. Give each a distinct tell and counter. Compare new skills with the stim and Quick Hands. Prototype one breakable chest plate with visible chips and an audible break before adding more armor slots.

### Tournaments and release

Evaluate ranked matchmaking and tournaments after public matches are reliable. Review audio balance, onboarding, accessible cues and input options. Verify clean installs, a complete run and multiplayer on Windows and macOS.

## Backlog

These are experiments to consider individually. Changes to [settled rules](proposals.md#status) need an explicit decision to reopen them.

- **Tactics.** Steady aim with a clearer tell, different weapon rhythms, advancing after a dodge and pressure near the edge. If stalling appears, compare a timer with aim drift. If rounds end too early, try exchanges separated by a countdown.
- **Damage and feedback.** Try a brief penalty after a limb hit, a pose and armor indicator, cracked visors or a one-to-two-second replay of the final shot. Check whether an injured fighter can still recover. Avoid adding input lag.
- **Opponents.** Consider Ronin, Prototype and other [original roster ideas](initial-pitch.md#a-tournament-across-realities). Test tracking over time or distinct movement and protection tradeoffs. Check whether a second attempt invites a different tactic.
- **Progression.** Explore equipment grades from D to S, protection versus weight, equal gear budgets, stamina and limited ammunition. Recheck [low-aim shotgun balance](proposals.md#muted-weapon-comparisons) before independent loadouts.
- **Network feedback.** Compare both views of close dodges and trades. If players dispute hits, check visual poses against hit zones and evaluate rollback before ranked play.

## Playable — High Noon

Choose **High Noon** on the loadout for a private first-to-three duel on the Redrock lift. On the same network, leave **Relay Address** blank. One player creates the room and the other enters the code. [How to play](game-brief.md#high-noon).

- [x] Create or join a six-character room on the same network or through a [self-hosted relay](../tools/HighNoonRelay/README.md).
- [x] Choose a callsign and fighter. The host sets the shared gun, skill and shield rules. Both players ready up.
- [x] Resolve shots on the host. Show connection quality, handle departures and offer a rematch with a running series score.
- [x] Build the Windows player and compare separate clients over LAN and a delayed relay. See the [High Noon playtest](proposals.md#p37--high-noon).
- [x] Play a duel between Windows and [macOS](development.md#prepare-the-app-on-the-mac). The owner confirmed a match between the PC and MacBook.

**Review next** — Swap hosts and compare close dodges over a real internet connection. Check Retina HUD scaling, Metal rendering and mouse capture after switching apps on the MacBook.

## Playable — Bounty Run

Open [SampleScene](../Assets/Scenes/SampleScene.unity), press **Play**, then select **Bounty Run** at the top of the loadout. **Start Duel** still starts a single match. See the [run rules](game-brief.md#bounty-run) and [playtest notes](proposals.md#p36--bounty-run).

| Stop | Opponent | What to watch for |
| --- | --- | --- |
| Redrock Station | Rust Jack | Vary your dodges as he learns your timing. |
| Nightfall Mine | Sable | Track her across the lift before she draws. |
| The Foundry | The Warden | Bait his shield with a feint, then attack while it recharges. |

- [x] Illustrated bounty board, fixed-pay and high-stakes contracts, three opponents and a summit ending.
- [x] Moving freight lift, changing skylines, location lighting and skippable introductions.
- [x] Credits, three gear upgrades, weapon and skill changes between stops.
- [x] Run report, local best score, replay and return to the standalone loadout.

**Review next** — Measure a first human run against the 10–15 minute target. Check whether each contract feels worth the risk, the gear changes decisions and the boss rewards a well-timed feint.

## Playable — Redrock Station showcase

Pick **Rotation** to try every weapon in one standalone match. Start against **Rust Jack**, then press **L** and switch to **Sable** to compare their openings.

### Showcase checklist

- [x] **1. Professional-quality character and first-person arms — showcase pass.** Rust Jack wears a fitted leather jacket, folded scarf and chipped shoulder armor under his machined mask. Both gloves have stitched panels and layered cuffs. Reviewed the [character and hand assets](art-and-assets.md#fighter-assets) in the Unity introduction, combat, shield, stim, both reloads and round finish. Full-body skinning and cloth deformation are part of the [visual overhaul](#visual-overhaul).
- [x] **2. Environment, lighting and atmosphere.** Warm sunlight and cool fill separate the rival from the layered canyon. Hoist lights, dust, wind pumps and moving pennants frame the lift. The firing glint stays visible behind a raised weapon at both ends of the movement range.
- [x] **3. Introductions and victories.** Each rival has a skippable portrait within the three-second countdown. A win ends with a first-person weapon flourish. A loss cuts to the surviving rival. A click advances immediately.
- [x] **4. Weapon handling and impacts.** Each gun has its own recoil and return. Reloads show ejection and seating. Flashes illuminate nearby surfaces, body hits throw sparks and a shield block sends out cyan rings.
- [x] **5. HUD and menus.** The loadout, portraits, combat, pause and results share a typeface and palette. The movement bar shows position. A/D pages through long round logs.
- [x] **6. Opponents.** Rust Jack reads habits and counters. Sable wears a wide-brimmed hat, draws early and crosses between shots. Both use the same combat rules. See the [seeded checks](../tools/check-rivals.cs).
- [x] **7. Presentation polish.** The muted Windows review player completed five rounds and a rematch at 1280 × 720. The first minute was captured at 24 fps. Portrait blur survived the headless build. A short Editor sample at 1355 × 538 averaged 119 fps on the development machine. The hidden Windows player reached 120 updates per second without capture. Measure displayed frame times separately on target hardware.

**Human review** — Watch a new player pick equipment, read the glint and shield, finish a match and rematch unaided. Listen for missed or overpowering cues. Automated checks verified all 15 clips had signal with playback muted. Compare the [artwork](art-and-assets.md) with the [concept](halfstep-concept.png) at gameplay distance.

## Already playable

- **Weapons.** [Longspur](proposals.md#p31--longspur-revolver), [Rattler](proposals.md#p32--rattler-shotgun), pistol and [rotation](proposals.md#p33--weapon-rotation) for both fighters.
- **[Shared loadout](proposals.md#p35--shared-loadout-screen).** Compare weapon previews, damage, recovery and reloads. Pick a skill and shield setting. Press **L** to change equipment. Recheck [low-aim shotgun balance](proposals.md#muted-weapon-comparisons) before independent loadouts.

## How we check each milestone

- **Automated balance checks** — Replay the same seeds and strategies with the [duel harness](../tools/duel-harness.cs). Compare round duration, hit rates, wins by strategy and unfinished rounds. Record regressions and reproducible exploits in the [proposal log](proposals.md).
- **Human playtests** — Watch what players notice, which choices they make and whether they want a rematch. Keep the [settled combat rules](game-brief.md#what-weve-decided) in place unless the owner reopens them.

See [Art and assets](art-and-assets.md) for the arena, fighter, equipment, visual polish ideas, asset credits and Blender export instructions.
