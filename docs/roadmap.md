# Halfstep roadmap and backlog

Start here for priorities, future features and deferred experiments. The [game brief](game-brief.md) describes the rules. The [proposal log](proposals.md#status) records decisions and test results. The [art guide](art-and-assets.md) covers production details and credits.

## Resume here

**High Noon now needs only a room code.** Current builds connect to the [Netcup relay](../deploy/k8s/README.md) automatically. Both players need internet access and matching builds. [0.2.0](https://github.com/OutOfStack/Halfstep/releases/tag/0.2.0) predates this flow and cannot duel with protocol 2 clients.

**Try it.** Open **High Noon** on both machines. Select **Host a Room** and share the six-character code privately. The guest enters the code and selects **Join**. Check the host's shared rules, then both select **Ready Up**.

**Visual freeze.** The [cinematic art pass](#cinematic-art-pass) closes the planned overhaul. Keep further art work to defects, readability, platform compatibility and assets needed for approved content. Windows checks passed. Check Metal on the MacBook and first launch on a cold graphics cache. The audio mix still needs human review.

**Next assignment.** Run the [MacBook playtest](development.md#macbook-playtest) on separate networks. Use the matching `0.2.2` builds in `Builds/Phase6/0.2.2/` on the Windows PC. The earlier `0.2.1` pair predates the fixes for late ready cancellations, one-way stalls and shot feedback after a stim. Mac launch, rendering and a real remote duel still need verification.

**Parallel project.** The Last Courtesy lives in the separate sibling folder `../unnamed_game`. Open it as its own Codex project and start with its `AGENTS.md` and `README.md`. Its Unreal Engine experiments and three creative agents belong there. Only [The Last Shift](#the-last-shift) is a Halfstep experiment. Defer a free-roaming shooter campaign and public matchmaking. Reassess the scope after the lift encounter and a remote friend playtest.

Update this section after each playable pass with what changed, how to see it, evidence, remaining risks and the next concrete assignment.

## Next milestones

| Order | Milestone | What players get |
| --- | --- | --- |
| 1 · Playable | [Difficulty and clear menus](#difficulty-and-clear-menus) | A more forgiving route through all three bots and clear rules before pressing Play. |
| 2 · Playable | [Visual overhaul](#visual-overhaul) | Three distinct stops, new character motion, a clearer loadout and readable weapon feedback. |
| 3 · Parked | [The Last Shift](#the-last-shift) | Editor and development builds only. Revisit when the encounter has a clear purpose. |
| 4 · Playable on Windows | [Final art milestone](#cinematic-art-pass) | Cinematic openings and finishes, one breakable prop and a consistent finish across all three rivals and stops. |
| 5 · Phases 1–5 complete | [High Noon Online](#high-noon-over-the-internet) | Invite a friend on another network with just a room code. |
| 6 · Optional | Small content update | Consider one weapon, up to two opponents and one arena after testing with remote friends. |
| 7 | [Release and maintenance](#release-and-maintenance) | Check installs, controls, performance and cross-platform play. Fix defects and focus new development on The Last Courtesy. |

See the [backlog](#backlog) and [what already works](#playable--high-noon).

### Difficulty and clear menus

Choose **Easy** or **Standard** on the loadout or the first bounty board. Easy gives the player more openings. Standard reproduced the original seeded results. The local choice and best score for each difficulty persist. [Rules](game-brief.md#bot-difficulty) · [Playtest results](proposals.md#p38--bot-difficulty-and-shared-rules)

**UI rule for every mode and arena** — Show the next action and who a setting affects at the point of choice. Group shared rules under **Both fighters** and personal choices under **Your fighter**. Keep details behind a selection. Use the same terms on both sides of a lobby.

| Screen | What the player should see |
| --- | --- |
| Offline duel | Weapon and skill apply to **Both fighters**. The switch reads **Shields for both**. |
| Bounty Run | **Fixed Pay** and **High Stakes** change the payout independently of difficulty. Both fighters have shields. Shop purchases apply only to you during this run. |
| High Noon | Each player chooses their appearance. The host can edit both fighters' gear until ready. Guests see the rules without edit arrows and get a warning when a change resets readiness. |
| New arenas and online rooms | Show one arena preview, shared rules and a clear next action. Keep server addresses and advanced connection settings out of the default flow. |

**Check** — Before starting, a new player can say who has a shield, who can change it and what to click next. During combat the opponent, glint and guard stay readable without extra persistent instructions.

### Visual overhaul

Compare the [concept](halfstep-concept.png) with [Rust Jack at Redrock Station](duelist.png), captured on the Balanced preset after the cinematic art pass. The [art guide](art-and-assets.md#motion-and-lighting-review) records the costs, comparisons and rejected trials.

- [x] **Fighters.** Jack's opening, moving iris, fitted coat and scarf. Sable's weighted poncho. Rigid Warden plates. Shared stance, boot contact, sleeve fit and first-person cuff.
- [x] **Route.** [Scanned ledges and brush](art-and-assets.md#daylight-ledges), moving shaft, lanterns, winding house, foundry, changing light, dust, steam, embers and atmospheric audio.
- [x] **Readability.** Tighter contact shading, richer color, distinct armor and shield flashes, recoil settling, rival thumbnails, recovery and reload feedback.
- [x] **Second pass.** Added [lift machinery and character detail](art-and-assets.md#second-character-and-lift-pass), a deck probe, light scattering and per-device graphics presets. The three rasterized options remain available. Ray GI traces indirect light. URP still uses shadow maps and probe reflections.
- [x] **Windows Editor.** Matched opening and combat captures, a three-stop motion review, 173 EditMode tests, a 24-round run, skips, pause, replay and seeded checks. Aim, hit zones, action timings and multiplayer rules are unchanged.

### MacBook visual check

- [ ] Use a [Mac build of the same revision](development.md#prepare-the-app-on-the-mac). The v0.1.0 download predates these assets. Check the loadout portraits, High Noon fields and round log at Retina scale and in a smaller window.
- [ ] In **Graphics**, try windowed and fullscreen resolutions, revert one and keep another. Restart to verify the saved mode, dimensions and quality. Compare Fast, Balanced and High on the same ride. Check Ray GI only if offered. Watch the side posts and floor as the light changes, especially on the first cold launch and after switching cameras.
- [ ] Start a duel at Redrock. Watch the opening cut, skip it on replay and break the gauge. Check the fragments, a round finish and the repaired gauge on rematch. As the gust passes, duck and check that dust stays behind Jack's face, shield and firing cue. Pause mid-gust, then resume. Look for a hard edge or grain crawling along the posts at Retina resolution.
- [ ] Play **Bounty Run → Easy → Fixed Pay**. On Metal, check Jack's eye and pennants while ducking, the poncho fringe under Sable's hat, the Warden's visor and the molten stream. Watch for missing shaders, flashing leaves and gaps during a skip or return trip.
- [ ] Fire, guard, reload, pause, switch apps and resume. Check pointer capture and compare frame pacing at a recorded resolution. Listen for wind, cable, brake and smelter levels against the draw cue. Follow the [two-machine playtest](development.md#macbook-playtest) before release.

### The Last Shift

**Parked.** Standard builds hide this experiment. Keep it out of the public menu until players can understand why the descent matters and what their choice changes.

In the Unity Editor or a development build, select **The Last Shift** in the loadout header. This standalone scene uses Jack and the Sidewinder with the selected difficulty, skill and shield setting. It awards no credits and changes no Bounty Run or High Noon rules.

1. Play one ordinary round with all three draw lamps in view. Click **Descend** from either result. The brake catches between floors.
2. Two lamps go out. Jack lowers his gun and signals for silence. A hand closes around the last light.
3. When the sight returns, look around and decide whether to fire. A fresh click draws the creature. Waiting 4.5 seconds lets it pass. **Esc** pauses and resumes. Both outcomes end the scene. **Main Menu** returns to the loadout and **Retry Descent** replays only the encounter.

[The muted scene check](../tools/check-last-shift.cs) exercises the opening draw, interrupted countdown, pause, both endings, retry and return. [Art notes](art-and-assets.md#the-last-shift) cover the staging and sound. [Pause checks](../tools/check-pause.cs) cover standalone and Bounty Run navigation.

**Playtest finding.** The hand and Jack's warning did not clearly communicate the danger of firing. Clicking through the ending felt like an endless loop. The loadout now identifies a short scene. Each ending explains the outcome and offers an explicit return or retry. Check whether a new player understands the warning before the outcome. Keep campaign expansion deferred.

### Cinematic art pass

The [concept](halfstep-concept.png) and Jack on the Redrock lift set the visual direction. The [final art notes](art-and-assets.md#final-art-pass) record asset changes, measurements and limits.

- **Rivals.** Jack's [mask, scarf and sleeves](art-and-assets.md#rust-jack-sculpt), Sable's hat, clasp and rangefinder, and the Warden's mechanical iris and forged armor carry through to their bounty portraits. All three share [planted footwork](art-and-assets.md#rust-jack-footwork). The coat and poncho follow the body while the cuirass stays rigid.
- **First person.** The [gloves and wrist armor](art-and-assets.md#first-person-hands) fit all three weapons. Watch the Longspur grip, cylinder change, stim and victory flourish.
- **Route.** [Redrock's ledges and deck](art-and-assets.md#daylight-ledges) catch the [crosswind](art-and-assets.md#redrock-crosswind). The gust fades in the shaft. Look for ore wagons at the winding house and the crane over the foundry.
- **Camera and scenery.** The skippable opening starts at the draw hand, hat or badge and settles on the eyes before live aim. The finish follows the winner from deck level on defeat. A missed shot can shatter the lift gauge locally. The gauge has no effect on hits, damage or online rules.
- **Checks.** 179 EditMode tests and 11 muted Play mode checks passed on Windows. Reviewed draw and guard cues on all four presets and tested the gauge with all three weapons. See the [remaining Mac checks](#macbook-visual-check).

### High Noon over the internet

Two friends use outbound WebSocket connections to a single [.NET relay](../tools/HighNoonRelay/README.md). The relay pairs a six-character invitation with one guest in memory. Both clients simulate the duel at 50 Hz and the host resolves shots. A disconnect ends the room. Keep accounts, public matchmaking, chat, host migration and ranked play out of this milestone.

| Phase | Deliverable | Status |
| --- | --- | --- |
| 1 · Network tests | [Replay the same inputs](../Assets/Tests/HighNoonChecks.cs) with either shooter, all three weapons, 40–200 ms round trips, jitter and repeated interruptions. Compare timings, stalls, health and results. | Done |
| 2 · Responsiveness | Predict local movement, aim cues, recoil, muzzle flash and gunshot sound. Confirm hits, damage and victory on the host. Smooth the rival's movement on catch-up and flag slow or stalled connections. | Done |
| 3 · Relay reliability | Limit attempts, connections and traffic. Clean up abandoned invitations. Reject incompatible rules before play and distinguish departure, timeout, full rooms and service errors. | Done |
| 4 · Hosting | [Deploy the tested relay digest](../deploy/k8s/README.md#continuous-deployment) from GHCR to Netcup MicroK8s on relay changes to `main`. Run one pod behind Traefik, cert-manager and a Calico policy. Verify health, trusted forwarding and WSS on port 443. | Done |
| 5 · Invitations | Connect online automatically. Remove LAN and the address field. Show who controls the shared rules before readying up. | Done |
| 6 · Remote test | Put Windows and Mac on different networks. Use only a code, swap hosts, compare close dodges and trades, disconnect and rematch. Check Metal and Retina UI. | Builds ready |
| 7 · Release | Ship the verified Windows and Apple silicon packages together after the remote test. | Planned |

**Local evidence.** Across 36 seeded runs, local movement and shot timing matched offline play with zero refused submissions. A 240 ms interruption still delayed the confirmed simulation by up to 280 ms. Muted Unity checks against a scripted peer through a local relay covered both roles at 222–227 ms RTT. The guest recovered after a 450 ms pause in delivery, showed three recoil events for three shots and agreed with the host on the winner. Check real network conditions in phase 6 before drawing conclusions about fairness.

**Hosted checks.** Pairs of current clients and pairs using the 0.2.0 transport passed separate public WSS tests from one Windows PC. Tests covered full rooms, ordered traffic in both directions, a 16 KiB packet and clean departure. The [image checks](https://github.com/OutOfStack/Halfstep/actions/runs/52831350873) exercised trusted and untrusted forwarding. Verify independent IP limits and play a full match on separate networks in phase 6.

### Release and maintenance

Review audio balance, onboarding, accessible cues and input options. Verify clean installs, a complete run and multiplayer on Windows and macOS. After release, fix defects and focus new development on The Last Courtesy.

## Backlog

**Deferred ideas.** These are options to revisit individually if players want more after internet invitations. None is required for release. Keep the optional content update small. The larger progression, customization and competitive systems below have no scheduled milestone. Changes to [settled rules](proposals.md#status) need an explicit decision to reopen them.

### Outlaws

Give Bounty Run a fork after Rust Jack. Choose between Sable at Nightfall Mine and **Wraith**, a late dodger at a rain-soaked refinery. Introduce **Bastion**, a patient counterfighter, before the Warden. Show a recognizable tell and give each rival a counter the player can discover.

Try a choice between credits and the defeated rival's gear. Show Flash Coil on the shield and Reserve Cell on the forearm. Test whether the Warden inheriting an unclaimed upgrade makes the choice interesting. Keep combat upgrades inside the run. Consider persistent cosmetic rewards, unlocked fighters and a contract record. Check whether players voluntarily start another run and choose a different route.

### The Workshop

Preview clothing, armor, mechanical parts, glove and weapon finishes on the fighter and in first person. Keep fighters recognizable and hit zones consistent. Show the chosen look to the opponent in private matches. Keep competitive power independent of unlocks.

### Arsenal

Try the burst, rail and plasma pistols one at a time. Give each a distinct tell and counter. Compare new skills with the stim and Quick Hands. Prototype one breakable chest plate with visible chips and an audible break before adding more armor slots.

### Tournaments

Consider invite-only tournaments if groups want organized play.

### Other experiments

- **Tactics.** Steady aim with a clearer tell, different weapon rhythms, advancing after a dodge and pressure near the edge. If stalling appears, compare a timer with aim drift. If rounds end too early, try exchanges separated by a countdown.
- **Damage and feedback.** Try a brief penalty after a limb hit, a pose and armor indicator, cracked visors or a one-to-two-second replay of the final shot. Check whether an injured fighter can still recover. Avoid adding input lag.
- **Opponents.** Consider Ronin, Prototype and other [original roster ideas](initial-pitch.md#a-tournament-across-realities). Test tracking over time or distinct movement and protection tradeoffs. Check whether a second attempt invites a different tactic.
- **Progression.** Explore equipment grades from D to S, protection versus weight, equal gear budgets, stamina and limited ammunition. Recheck [low-aim shotgun balance](proposals.md#muted-weapon-comparisons) before independent loadouts.
- **Network feedback.** Compare both views of close dodges and trades. If players dispute hits, check visual poses against hit zones and evaluate rollback before ranked play.

## Playable — High Noon

Choose **High Noon** on the loadout for a private online first-to-three duel on the Redrock lift. [How to play](game-brief.md#high-noon).

- [x] Host or join by code through the [online relay](../tools/HighNoonRelay/README.md). The muted [Unity smoke test](../tools/check-high-noon.cs) exercised both roles on one PC, verified shared rules and readiness resets, rejected mismatched builds, and confirmed one shot and a clean leave.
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

- [x] **1. Professional-quality character and first-person arms — showcase pass.** Rust Jack wears a fitted leather jacket, folded scarf and chipped shoulder armor under his machined mask. Both gloves have stitched panels and layered cuffs. Reviewed the [character and hand assets](art-and-assets.md#fighter-assets) in the Unity introduction, combat, shield, stim, both reloads and round finish. The [skinning comparison](art-and-assets.md#motion-and-lighting-review) favored flexible clothing and rigid mechanical joints.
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
