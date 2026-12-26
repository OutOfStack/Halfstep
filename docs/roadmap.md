# Halfstep roadmap

## Active milestone — High Noon

Two friends meet on the Redrock lift for a private first-to-three duel. Keep local aim and movement responsive. Give both players the same countdown, shot results, round log and score.

- [x] Create or join a six-character room on the same network or through a [self-hosted relay](../tools/HighNoonRelay/README.md).
- [x] Choose a callsign and fighter. The host sets the shared gun, skill and shield rules. Both players ready up.
- [x] Resolve shots on the host. Show connection quality, handle departures and offer a rematch with a running series score.
- [x] Build the Windows player and compare separate clients over LAN and a delayed relay. See the [High Noon playtest](proposals.md#p37--high-noon).
- [ ] Build and verify the [macOS player](development.md#build-the-macos-test-player-on-windows). Check Metal rendering, Retina HUD scaling, mouse capture and switching apps on Apple silicon.

**Playtest gate** — Put two players in separate game processes. Test a late duck, shield, feint, trade, reload, rematch and disconnect. Compare hit locations and scores at local speed and under delay. Repeat on Windows and Mac hardware and watch for disputed hits and voluntary rematches.

## Playable — Bounty Run

Open [SampleScene](../Assets/Scenes/SampleScene.unity), press **Play**, then select **Bounty Run** at the top of the loadout. **Start Duel** still starts a single match. See the [run rules](game-brief.md#bounty-run) and [playtest notes](proposals.md#p36--bounty-run).

| Stop | Opponent | What to watch for |
| --- | --- | --- |
| Redrock Station | Rust Jack | Vary your dodges as he learns your timing. |
| Nightfall Mine | Sable | Track her across the lift before she draws. |
| The Foundry | The Warden | Bait his shield with a feint, then attack while it recharges. |

- [x] Illustrated bounty board, standard and high-stakes contracts, three opponents and a summit ending.
- [x] Moving freight lift, changing skylines, location lighting and skippable introductions.
- [x] Credits, three gear upgrades, weapon and skill changes between stops.
- [x] Run report, local best score, replay and return to the standalone loadout.

**Review next** — Measure a first human run against the 10–15 minute target. Check whether each contract feels worth the risk, the gear changes decisions and the boss rewards a well-timed feint.

## Playable — Redrock Station showcase

Pick **Rotation** to try every weapon in one standalone match. Start against **Rust Jack**, then press **L** and switch to **Sable** to compare their openings.

### Showcase checklist

- [x] **1. Professional-quality character and first-person arms — showcase pass.** Rust Jack wears a fitted leather jacket, folded scarf and chipped shoulder armor under his machined mask. Both gloves have stitched panels and layered cuffs. Reviewed the [character and hand assets](art-and-assets.md#fighter-assets) in the Unity introduction, combat, shield, stim, both reloads and round finish. Full-body skinning and cloth deformation remain [longer-term art work](art-and-assets.md#character-studies-for-later).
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

## Next milestones

### 1. Character customization and equipment

Make the selected fighter and purchased gear visible in the duel. Preserve recognizable silhouettes and shared rules in private matches.

### 2. Content expansion

Expand the roster, weapons and environments. Give each new rival a readable opening and a counter the player can discover. Keep [Quick Hands](proposals.md#p34--quick-hands) and the stim as the baseline for evaluating new skills.

**First playable check** — Can a player recognize the new threat and pick a different tactic on the second attempt?

### 3. Bounty Run expansion

Give repeat players branching contracts, rival choices and longer-term progression. Keep campaign purchases separate from private duels.

### 4. Release polish

Review final character deformation, animation transitions, audio balance, input and accessibility. Test a clean install through the end of a run on both desktop platforms.

## How we check each milestone

- **Automated balance checks** — Replay the same seeds and strategies with the [duel harness](../tools/duel-harness.cs). Compare round duration, hit rates, wins by strategy and unfinished rounds. Record regressions and reproducible exploits in the [proposal log](proposals.md).
- **Human playtests** — Watch what players notice, which choices they make and whether they want a rematch. Keep the [settled combat rules](game-brief.md#what-weve-decided) in place unless the owner reopens them.

See [Art and assets](art-and-assets.md) for the arena, fighter, equipment, visual polish ideas, asset credits and Blender export instructions.
