# Halfstep

Halfstep is a first-person pistol duel for Windows. Face a bot across a six-meter platform, watch for the glint of its pistol and time your dodge. One click starts a rematch.

## Current build

The first offline duel is playable. It has one arena, one pistol, location-based damage and a bot that can anticipate repeated dodges. The fighters and arena use placeholder art. Shot timing, dodge balance and movement smoothing are still in playtesting.

Multiplayer, customization and armor are planned for later. The current build uses leans and ducks. Sidesteps are still a [proposal](docs/proposals.md#p15--replace-the-returning-lean-with-a-sidestep).

## Play

**Windows build** — Download the Windows artifact from a successful [Unity workflow run](https://github.com/OutOfStack/Halfstep/actions/workflows/unity.yml), extract the whole archive and launch `Halfstep.exe`. Keep the data folder and runtime libraries beside it.

**Unity Editor** — Open the repository root in Unity `7000.0.0b2`, open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**. Wait for all three amber lights to go out.

| Control | Action |
| --- | --- |
| Mouse | Aim |
| Left click | Raise the pistol and fire |
| A / D | Lean left or right |
| S | Duck |
| Esc | Pause or resume |
| Left click while paused or after a round | Resume or rematch |

Keep aiming while the pistol rises. When the amber marker appears, the shot direction is locked. You can still look around until the shot fires.

## Project guides

- [Game brief](docs/game-brief.md) covers the design, combat rules and playtest questions.
- [Development guide](docs/development.md) covers setup, tests and Windows builds.
- [Gameplay review log](docs/proposals.md) tracks experiments, results and open decisions.
