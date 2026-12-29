# Halfstep roadmap and backlog

Start here for priorities, future features and deferred experiments. The [game brief](game-brief.md) describes the rules. The [proposal log](proposals.md#status) records decisions and test results. The [art guide](art-and-assets.md) covers production details and credits.

## Resume here

**Cinematic art pass — in progress.** `feat/cinematic-art-pass` builds on `feat/the-last-shift`, which builds on `feat/lift-visual-overhaul`. Start with [Rust Jack at Redrock](#cinematic-art-pass). Use **Start Duel** for his opening close-up and **The Last Shift** for the warning under the shaft lights.

**Current state.** [PR #11](https://github.com/OutOfStack/Halfstep/pull/11) merged difficulty, clearer menus and desktop packaging. The [v0.1.0 playtest](https://github.com/OutOfStack/Halfstep/releases/tag/v0.1.0) has Windows and Apple silicon downloads. The character and mine changes on `feat/lift-visual-overhaul` are newer than those builds. Check the current branch and working tree before editing.

**Try it.** In SampleScene, press **Play** and click **Graphics** on the loadout. Compare **High** with **Ray GI** on a device with inline ray tracing. Choose **Bounty Run → Easy → Fixed Pay**. Watch the cable drums on the way down and the sunlight through the frame. Beat Rust Jack to reach Sable's winding house at dusk, then Sable to reach the Warden's copper works. Win the run to ride back to the summit.

**Latest pass.** [Redrock's crosswind](art-and-assets.md#redrock-crosswind) is playable on all four graphics presets. In a fresh **Start Duel**, watch the left pennant lift first. Sunlit dust crosses behind Jack about six seconds in, then clears the right cliff. High and Ray GI also catch the hoist's shadows in the air.

**Next assignment.** Continue the [cinematic art pass](#cinematic-art-pass) with the opening, finish and one cosmetic scenery break. Keep camera moves outside live aiming. Check the first Ray GI frame on a cold launch. The [MacBook check](#macbook-visual-check), audible mix and first-time player read of Jack's gesture are still open. Keep the encounter optional. [Internet invitations](#high-noon-over-the-internet) follow the art milestone.

**Parallel project.** The Last Courtesy lives in the separate sibling folder `../unnamed_game`. Open it as its own Codex project and start with its `AGENTS.md` and `README.md`. Its Unreal Engine experiments and three creative agents belong there. Only [The Last Shift](#the-last-shift) is a Halfstep experiment. Defer a free-roaming shooter campaign and public matchmaking. Reassess the scope after the lift encounter and a remote friend playtest.

Update this section after each playable pass with what changed, how to see it, evidence, remaining risks and the next concrete assignment.

## Next milestones

| Order | Milestone | What players get |
| --- | --- | --- |
| 1 · Playable | [Difficulty and clear menus](#difficulty-and-clear-menus) | A more forgiving route through all three bots and clear rules before pressing Play. |
| 2 · Playable | [Visual overhaul](#visual-overhaul) | Three distinct stops, new character motion, a clearer loadout and readable weapon feedback. |
| 3 · Playable experiment | [The Last Shift](#the-last-shift) | A familiar countdown breaks down. Read the rival to find out why. |
| 4 · In progress | [Cinematic art pass](#cinematic-art-pass) | More lifelike characters, tactile surfaces, moving weather and cinematic finishes. |
| 5 | [High Noon over the internet](#high-noon-over-the-internet) | Invite a friend on another network with just a room code. |
| Later | [Outlaws](#outlaws) | Branching bounties, new opponents, a new arena and visible rewards. |
| Later | [The Workshop](#the-workshop) | Customize a fighter and bring that look into multiplayer. |
| Later | [Arsenal](#arsenal) | New weapons, skills and breakable armor. |
| Later | [Tournaments and release](#tournaments-and-release) | Competitive play, accessibility and desktop release checks. |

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

Use the [concept](halfstep-concept.png) for direction. The [gameplay image](duelist.png) predates the overhaul. The current [art guide](art-and-assets.md#motion-and-lighting-review) records the costs, comparisons and rejected trials.

- [x] **Fighters.** Jack's opening, moving iris, fitted coat and scarf. Sable's weighted poncho. Rigid Warden plates. Shared stance, boot contact, sleeve fit and first-person cuff.
- [x] **Route.** [Scanned ledges and brush](art-and-assets.md#daylight-ledges), moving shaft, lanterns, winding house, foundry, changing light, dust, steam, embers and atmospheric audio.
- [x] **Readability.** Tighter contact shading, richer color, distinct armor and shield flashes, recoil settling, rival thumbnails, recovery and reload feedback.
- [x] **Second pass.** Added [lift machinery and character detail](art-and-assets.md#second-character-and-lift-pass), a deck probe, light scattering and per-device graphics presets. The three rasterized options remain available. Ray GI traces indirect light. URP still uses shadow maps and probe reflections.
- [x] **Windows Editor.** Matched opening and combat captures, a three-stop motion review, 173 EditMode tests, a 24-round run, skips, pause, replay and seeded checks. Aim, hit zones, action timings and multiplayer rules are unchanged.

### MacBook visual check

- [ ] Use a [Mac build of the same revision](development.md#prepare-the-app-on-the-mac). The v0.1.0 download predates these assets. Check the loadout portraits, High Noon fields and round log at Retina scale and in a smaller window.
- [ ] Cycle **Graphics** and restart to check the local preference. Compare Fast, Balanced and High on the same ride. Check Ray GI only if offered. Watch the side posts and floor as the light changes, especially on the first cold launch and after switching cameras.
- [ ] Start a duel at Redrock. As the gust passes, duck and check that dust stays behind Jack's face, shield and firing cue. Pause mid-gust, then resume. Look for a hard edge or grain crawling along the posts at Retina resolution.
- [ ] Play **Bounty Run → Easy → Fixed Pay**. On Metal, check Jack's eye and pennants while ducking, the poncho fringe under Sable's hat, the Warden's visor and the molten stream. Watch for missing shaders, flashing leaves and gaps during a skip or return trip.
- [ ] Fire, guard, reload, pause, switch apps and resume. Check pointer capture and compare frame pacing at a recorded resolution. Listen for wind, cable, brake and smelter levels against the draw cue. Follow the [two-machine playtest](development.md#macbook-playtest) before release.

### The Last Shift

Select **The Last Shift** in the loadout header. This standalone scene uses Jack and the Sidewinder with the selected difficulty, skill and shield setting. It awards no credits and changes no Bounty Run or High Noon rules.

1. Play one ordinary round with all three draw lamps in view. Click **Descend** from either result. The brake catches between floors.
2. Two lamps go out. Jack lowers his gun and signals for silence. A hand closes around the last light.
3. When the sight returns, look around and decide whether to fire. A fresh click draws the creature. Waiting 4.5 seconds lets it pass. **Esc** pauses and resumes. Click after either outcome to replay just the descent or press **L** to leave.

[The muted scene check](../tools/check-last-shift.cs) exercises the opening draw, interrupted countdown, pause, both endings, retry and return. [Art notes](art-and-assets.md#the-last-shift) cover the staging and sound. Human interpretation and the audible mix are still open.

**Playtest.** Without a text prompt, do players notice Jack's warning, hesitate and understand what responded to their shot? Compare with the ordinary draw. If the scene works, try a mimic that copies feints half a beat late or a blind bell keeper that follows gunfire. Defer a larger campaign until one encounter earns another.

### Cinematic art pass

Aim for high-end indie or AA quality. Use the [concept](halfstep-concept.png) and the [character workflow](art-and-assets.md#character-workflow) to set the standard. Prove one complete scene with Rust Jack on the Redrock lift before extending the work to Sable, the Warden and their stops.

**Playable now.** Jack's [mask, scarf and sleeves](art-and-assets.md#rust-jack-sculpt) have a new close-up pass. Watch the chin grille and raised scarf edge as he looks up. His updated portrait also appears on the bounty board.

The [first-person hands and wrist armor](art-and-assets.md#first-person-hands) are in all three loadouts. Try the Longspur first. Watch the lower fingers close around the curved grip, the wrist flex on firing and the off hand seat a new cylinder after six shots. Use the stim for a close view of both cuffs.

Jack's [lower body and coat](art-and-assets.md#rust-jack-footwork) now follow the supporting boot through sidesteps, stops and crouches. Watch his belt drop as he widens his stance and the jacket corners lift over it. The scarf remains skinned after a cloth trial. Sable and the Warden retain their previous movement.

The [Redrock environment](art-and-assets.md#daylight-ledges) now has eroded sandstone shelves, a wider gap between the distant cliffs and a weathered steel deck. Duck for the painted mark under Jack's boots. Watch the deck drains, rock layers and wind pump during the first descent. The deck travels through all three stops.

1. **Character sculpt and materials.** Refine anatomy, silhouette, tailored clothing, mechanical joints and the first-person arms. Compare the mask and fabric in the opening close-up, then check whether the changes still read at six metres.
2. **Animation and contact.** Improve skeletal weight transfer, foot planting, grip and reload contacts. Test cloth simulation against the existing skinned coat in a sidestep, crouch and sudden stop. Keep the more convincing result that preserves responsiveness.
3. **Environment and terrain.** Compare film-quality scans and custom meshes for the deck, foreground rocks and canyon walls. Check scale, repetition, contact shadows and transitions from the moving lift. Record provenance, licensing and memory cost.
4. **Weather and atmosphere.** [Playable and measured on Windows](art-and-assets.md#redrock-crosswind). The gust moves the pennants and wind pumps, fades in the shaft and stops with the lift brake. The lamps, firing glint and guard remained visible in captures on all four presets.
5. **Camera and destruction.** Stage a stronger opening and finish. Test one localized break with fragments, dust and lasting damage to scenery. Keep cuts skippable and camera movement outside live aiming. Destruction is cosmetic.

**Review each pass** with matched captures in motion, frame times at a recorded resolution and a muted regression run. Check the first-person view and the other player's view. Preserve hit zones, aim, timings and shared rules. Verify the non-ray-traced path on Windows and Metal before release.

### High Noon over the internet

The [existing relay](../tools/HighNoonRelay/README.md) already supports remote friends when both enter the same WebSocket URL. Host it on a VPS and supply the secure relay address in the game. Keep **Host a Room** and **Join**. The host shares a six-character code and the friend enters it. Keep LAN available and put custom relay settings behind an advanced option.

Keep the current host-decided rules and short-lived invitations. Limit connection attempts and bandwidth at the relay. Handle expired codes, unavailable service and disconnects clearly. Test Windows and Mac on different networks, swap hosts and rematch without either player entering a URL. No public queue, stranger matching or public chat is planned.

### Outlaws

Give Bounty Run a fork after Rust Jack. Choose between Sable at Nightfall Mine and **Wraith**, a late dodger at a rain-soaked refinery. Introduce **Bastion**, a patient counterfighter, before the Warden. Show a recognizable tell and give each rival a counter the player can discover.

Try a choice between credits and the defeated rival's gear. Show Flash Coil on the shield and Reserve Cell on the forearm. Test whether the Warden inheriting an unclaimed upgrade makes the choice interesting. Keep combat upgrades inside the run. Consider persistent cosmetic rewards, unlocked fighters and a contract record. Check whether players voluntarily start another run and choose a different route.

### The Workshop

Preview clothing, armor, mechanical parts, glove and weapon finishes on the fighter and in first person. Keep fighters recognizable and hit zones consistent. Show the chosen look to the opponent in private and public matches. Keep competitive power independent of unlocks.

### Arsenal

Try the burst, rail and plasma pistols one at a time. Give each a distinct tell and counter. Compare new skills with the stim and Quick Hands. Prototype one breakable chest plate with visible chips and an audible break before adding more armor slots.

### Tournaments and release

Consider invite-only tournaments if groups want organized play. Review audio balance, onboarding, accessible cues and input options. Verify clean installs, a complete run and multiplayer on Windows and macOS.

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
