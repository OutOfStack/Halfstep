# Halfstep roadmap

The [current build](../README.md#current-build) has a shared loadout screen, three weapons, rotating rounds and two skills. **Next up is skills and equipment.**

## 1. Weapon variety

Press **R** to cycle both fighters through pistol, [Longspur revolver](proposals.md#p31--longspur-revolver), [Rattler shotgun](proposals.md#p32--rattler-shotgun) and [rotation](proposals.md#p33--weapon-rotation). The revolver swaps its cylinder after six shots. The shotgun opens for two new shells after the second blast.

**First playable check** — Can you recognize the rival's weapon across the lift, anticipate a reload and use the opening to counter? Does switching each round change your tactics?

## 2. Loadout screen

Preview each weapon's damage, recovery, capacity and reload time. Choose one weapon or rotation, a skill and the shield setting for both fighters before the countdown. Press **L** to change the loadout between matches. Check [low-aim shotgun balance](proposals.md#muted-weapon-comparisons) before offering independent loadouts.

**First playable check** — Choose a weapon, play a match, then switch weapons for the next match without reopening the game or changing Unity settings.

## 3. Skills and equipment

[Quick Hands](proposals.md#p34--quick-hands) gives up healing for a faster recovery or reload. Press **T** to compare it with the stim. Use the loadout screen to explain the trade before adding more equipment.

**First playable check** — Keep the weapon fixed and switch equipment. Does that change when you attack, defend or heal?

## 4. macOS support

Build a standalone macOS player using Metal and test it on the owner's MacBook. Start with the same offline duel and controls as Windows.

**First playable check** — Launch outside the Editor, finish a match with each weapon and rematch. Check mouse capture after switching apps, HUD scaling on the Retina display, lighting, materials and frame times during shots and shield raises.

## 5. Private multiplayer

Let two friends start a private online duel, play a first-to-three match and rematch together.

**First playable check** — Play from two machines. Check that both players see the same countdown, shot outcomes, score and match result under network delay.

## How we check each milestone

- **Automated balance checks** — Replay the same seeds and strategies with the [duel harness](../tools/duel-harness.cs). Compare round duration, hit rates, wins by strategy and unfinished rounds. Record regressions and reproducible exploits in the [proposal log](proposals.md).
- **Human playtests** — Watch what players notice, which choices they make and whether they want a rematch. Keep the [settled combat rules](game-brief.md#what-weve-decided) in place unless the owner reopens them.

See [Art and assets](art-and-assets.md) for the arena, fighter, equipment, visual polish ideas, asset credits and Blender export instructions.
