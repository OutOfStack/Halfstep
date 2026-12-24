# Halfstep roadmap

## Playable — Redrock Station showcase

Open [SampleScene](../Assets/Scenes/SampleScene.unity) and press **Play**, or [build for Windows](development.md#build-and-run-on-windows). Pick **Rotation** to try every weapon in one match. Start against **Rust Jack**, then press **L** and switch to **Sable** to compare their openings. [Skills and equipment](#1-skills-and-equipment) are next.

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

## After the showcase

### 1. Skills and equipment

[Quick Hands](proposals.md#p34--quick-hands) gives up healing for a faster recovery or reload. Press **T** to compare it with the stim. Use the loadout screen to explain the trade before adding more equipment.

**First playable check** — Keep the weapon fixed and switch equipment. Does that change when you attack, defend or heal?

### 2. macOS support

Build a standalone macOS player using Metal and test it on the owner's MacBook. Start with the same offline duel and controls as Windows.

**First playable check** — Launch outside the Editor, finish a match with each weapon and rematch. Check mouse capture after switching apps, HUD scaling on the Retina display, lighting, materials and frame times during shots and shield raises.

### 3. Private multiplayer

Let two friends start a private online duel, play a first-to-three match and rematch together.

**First playable check** — Play from two machines. Check that both players see the same countdown, shot outcomes, score and match result under network delay.

## How we check each milestone

- **Automated balance checks** — Replay the same seeds and strategies with the [duel harness](../tools/duel-harness.cs). Compare round duration, hit rates, wins by strategy and unfinished rounds. Record regressions and reproducible exploits in the [proposal log](proposals.md).
- **Human playtests** — Watch what players notice, which choices they make and whether they want a rematch. Keep the [settled combat rules](game-brief.md#what-weve-decided) in place unless the owner reopens them.

See [Art and assets](art-and-assets.md) for the arena, fighter, equipment, visual polish ideas, asset credits and Blender export instructions.
