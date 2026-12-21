# Halfstep

Halfstep is a first-person pistol duel for Windows. Face a bot across a six-meter platform, watch for the glint of its pistol and time your dodge. **First to win three rounds takes the match.**

## Current build

The first offline duel is playable. It has one arena, one pistol, location-based damage and a bot that can anticipate repeated dodges. The fighters and arena use placeholder art. Current playtests cover movement timing, how long the bot remembers and when to use a stim.

The duel starts with **free sideways movement and shields on**. Hold A or D and release anywhere along the line. Press **F** to compare three fixed positions and returning leans. **G** toggles shields independently. Each switch starts a new match at 0–0.

## Play

**Windows build** — Build the game from a clone. You need Git LFS, the Unity CLI (`unity`) and a Unity license. A free Personal license works. Sign in and activate it once with `unity auth login`, then `unity license activate --personal --accept-eula`. The first run installs Unity `7000.0.0b2` if it's missing, which takes a while.

With [GNU Make](https://www.gnu.org/software/make/) (on Windows: `winget install ezwinports.make`):

```powershell
make setup   # pull LFS files and install the Editor
make run     # build the player if it's missing, then start it
```

Run `make` to list the other shortcuts: `build`, `test`, `open`, `format` and `check-format`. They're defined in the [Makefile](Makefile).

Without make, run the same commands in PowerShell from the repository root:

```powershell
git lfs install; git lfs pull
unity install 7000.0.0b2 --changeset 60b2a45256de --yes   # version from ProjectSettings/ProjectVersion.txt
unity build . --target StandaloneWindows64 --output Builds/Windows/Halfstep.exe
Start-Process Builds/Windows/Halfstep.exe
```

The player is in `Builds/Windows`. To share it, copy the whole folder, not just `Halfstep.exe`. A build can rewrite some files under `Assets/Settings` and `ProjectSettings` when Unity upgrades their format. Review those changes before committing them.

**Unity Editor** — Open the repository root in Unity `7000.0.0b2`, open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**. Wait for all three amber lights to go out.

| Control | Action |
| --- | --- |
| Mouse | Aim |
| Left click | Raise the pistol and fire |
| A / D | Hold to move left or right. Release to stop. In step or lean mode, tap once per move. |
| S | Duck and stand up in the same position |
| F | Cycle through free movement → three positions → leans |
| G | Toggle shields |
| Hold right mouse | Raise the shield when enabled. Release to lower it. |
| E | Use your one stim injector for the match |
| Esc | Pause or resume |
| Left click while paused | Resume |
| Left click after a round | Continue, replay a draw or start a rematch after the final score |

Keep aiming while the pistol rises. When the amber marker appears, the shot direction is locked. You can still look around until the shot fires.

In free movement, the white tick on the bottom bar shows your position. The amber mark above it shows where the rival is aiming along the line. The rival remembers how you answer from each spot, across rematches. Repeat the same move or duck there and it starts aiming for it. Switching modes with F or G clears its memory. **Rival aim** appears as the rival raises the pistol and turns amber when the direction locks. Height stays uncertain. If the mark leads your movement, try reversing at the lock.

With shields on, start guarding as the pistol rises. A fully raised shield covers your chest and leaves your head and legs exposed. Lower it before firing or dodging. It takes two seconds to recharge.

Each fighter has **one stim per match**. Tap **E** when wounded, with the pistol ready, shield down and dodge recovery finished. You regain up to 20 HP over one second. You can aim and take damage during that second, but you can't move, fire or guard. Watch the charges beside both health bars. A new round restores health. A new match also restores the charges.

## Project guides

- [Game brief](docs/game-brief.md) covers the design, combat rules and playtest questions.
- [Development guide](docs/development.md) covers setup, tests and Windows builds.
- [Gameplay review log](docs/proposals.md) tracks experiments, results and open decisions.
