# Building the first duel in Unity

[Game brief](game-brief.md) · [First playable duel](#first-playable-duel) · Windows and Apple silicon · Unity 7 beta · Universal 3D

Keep the project in one Git repository. The working directory on this PC is `F:\Dev\Halfstep`. A fresh checkout should contain or fetch everything required to build the same duel, including the correct model and the settings that tell Unity how to import it.

## Build and run on Windows

From a fresh clone, run the following commands in PowerShell at the repository root. You need Git LFS, the Unity CLI (`unity`) and a Unity license. A free Personal license works. Sign in and activate it once with `unity auth login`, then `unity license activate --personal --accept-eula`. The first run installs Unity `7000.0.0b2` if it's missing, which takes a while.

If you use [GNU Make](https://www.gnu.org/software/make/), install it with `winget install ezwinports.make`, then run these commands.

```powershell
make setup   # pull LFS files and install the Editor
make run     # build the player if it's missing, then start it
```

Use `make build run` after source changes. The `run` target reuses an existing executable. Run `make` to list the other [shortcuts](../Makefile).

Without Make, use the Unity CLI directly.

```powershell
git lfs install
git lfs pull
unity install 7000.0.0b2 --changeset 60b2a45256de --yes   # version from ProjectSettings/ProjectVersion.txt
unity build . --target StandaloneWindows64 --output Builds/Windows/Halfstep.exe
Start-Process Builds/Windows/Halfstep.exe
```

The player is in `Builds/Windows`. Keep the whole folder together when moving the build. A build can rewrite some files under `Assets/Settings` and `ProjectSettings` when Unity upgrades their format. Review those changes before committing them.

Keep **Strip Unused Post Processing Variants and Resources** off in the URP global settings. The CLI builds with a null graphics device. In this Editor version that makes the build discard the Gaussian depth-of-field shader used by the portrait camera. Check that the wind pumps soften behind the rival in the Windows introduction and that the view is sharp when the countdown ends.

## Package the Windows installer

Use PowerShell 7 and [Inno Setup 6](https://jrsoftware.org/isdl.php) on Windows. Run `winget install -e --id JRSoftware.InnoSetup` if needed. For a custom compiler location, set `$env:ISCC` to the full path of `ISCC.exe`.

- Run `make installer` with the Editor closed to rebuild the player and package it.
- If you already built the player in `Builds/Windows`, run `pwsh -NoProfile -File tools/package-windows.ps1` to package those files directly.

The output is `Builds/Halfstep-<version>-windows-x64-setup.exe`. The version comes from Unity's `bundleVersion`. The Windows CI job uploads the installer separately from the portable player when enabled.

Setup installs for the current user under `%LOCALAPPDATA%\Programs\Halfstep` by default. Keep the same `AppId` in [installer.iss](../tools/installer.iss) for updates. After changing the Unity build layout, compare the installed files with the player and check that uninstall leaves player preferences intact.

### Release on GitHub

An ordinary PR needs no release. For a release, include a new numeric **Player → Version** such as `0.2.0` in the changes before merging.

On Windows, install the [installer prerequisites](#package-the-windows-installer) and [Mac Build Support](#build-the-macos-test-player-on-windows). Sign in with the [GitHub CLI](https://cli.github.com/), close the Editor and run **`make release`** from a clean checkout of the pushed merge commit. The command uses the local Unity license and prepares a **draft** for that commit after both builds succeed. Leave tag creation to the command.

Check the draft contains `Halfstep-<version>-windows-x64-setup.exe` and `Halfstep-<version>-macos-arm64.zip`. Verify installation on Windows and [test the ZIP on Apple silicon](#macbook-playtest). Review the notes and any outstanding checks with the owner before publishing. The Mac ZIP is a test build without Developer ID signing or notarization.

With [hosted Windows builds enabled](#github-actions), you can instead publish a GitHub release directly. Use a tag such as `v0.1.0` matching the tagged commit's `bundleVersion`. The workflow tests that commit, builds the Windows installer and attaches it to the release. It leaves an existing installer with the expected name untouched. If the Windows job is disabled or the serial is unavailable, the build and upload jobs skip. You can still attach an existing installer in GitHub's release editor.

## Build the macOS test player on Windows

Use the same licensed Editor and LFS checkout as the Windows build. [Unity 7 targets Apple silicon only](https://docs.unity.com/en-us/engine/7000.0/manual/platform-specific/apple-mac/macos-delivery/macos-building). Close the project before a command-line build. Install Mac Build Support (CoreCLR) once and have Python 3.10+ on PATH.

```powershell
unity install-modules --editor-version 7000.0.0b2 --module mac-coreclr
make build-mac
```

Without Make, run the two build steps directly.

```powershell
unity build . --target StandaloneOSX --output Builds/macOS/Halfstep.app
python tools/package-macos.py Builds/macOS/Halfstep.app
```

Transfer `Builds/macOS/Halfstep.zip` to the Mac. The [Unity build callback](../Assets/Editor/MacBuild.cs) sets the Halfstep bundle identifier and [local network permission message](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy), then applies an ad hoc signature. The [packaging script](../tools/package-macos.py) checks the ARM64 executable, preserves the signed files and sets Unix permissions in the ZIP.

### Prepare the app on the Mac

Extract the ZIP into a fresh directory with `ditto -x -k Halfstep.zip .`, substituting the downloaded filename. Go straight to verification.

To build directly on a Mac with Git LFS, the pinned Apple silicon Editor and Unity CLI, close the project and run these steps from the checkout.

```sh
unity build . --target StandaloneOSX --output Builds/macOS/Halfstep.app
cd Builds/macOS
```

Verify the app in the directory containing `Halfstep.app`. Gatekeeper may block a downloaded test build. For public distribution, plan a separate [Developer ID signing and notarization pass](https://developer.apple.com/documentation/security/notarizing-macos-software-before-distribution).

```sh
codesign --verify --deep --strict Halfstep.app
open Halfstep.app
```

### MacBook playtest

1. Check Metal rendering and Retina text, adjust window size, switch apps and verify that the mouse locks again after returning to a duel. Try all three weapons and a rematch.
2. Use the same revision on both machines. Open High Noon on a shared private network, allow Local Network access if prompted, create a room on Windows and join from the Mac. Retry after granting permission if discovery timed out. On macOS 15 or newer, review **System Settings → Privacy & Security → Local Network**.
3. Check both players see the same winner and score, rematch, then swap hosts. Verify a disconnect returns the remaining player to a usable menu.

## What runs where

The [Unity CLI](https://docs.unity.com/en-us/unity-cli/reference/editor-project-commands) manages Editor installations and can ask the Editor to import, test and build in the background. The project still needs a licensed Unity Editor on the machine doing that work. Match the exact beta in `ProjectSettings/ProjectVersion.txt` and check compatibility before changing versions. Use `unity open .` at the project root for visual work.

[Blender](https://www.blender.org/about/) is optional for the first prototype. We can make simple geometry in Unity and import ready-made FBX models. For custom art we can run [Blender scripts in the background](https://docs.blender.org/api/main/info_tips_and_tricks.html) on a machine with Blender installed, then export to FBX. Keep editable Blender files outside `Assets/` so opening the project does not depend on a local Blender installation.

## What goes where

| Location | Contents | How to store it |
| --- | --- | --- |
| `Assets/` | C# scripts, scenes, prefabs, materials, animation controllers, art and sounds used by the game | Git for text and small files. Git LFS for large binaries. Track all associated `.meta` files in Git. |
| `Packages/` | `manifest.json`, `packages-lock.json` and any embedded packages | Git. Unity restores registry packages from these declarations. |
| `ProjectSettings/` | Editor version, physics, input, graphics and other shared settings | Git. Use the editor version recorded in `ProjectVersion.txt`. |
| Repository root and `docs/` | Documentation, asset credits, `.gitignore` and any LFS rules in `.gitattributes` | Git |
| `Main.EntryPoint.csproj`, `global.json`, custom C# projects | Editable MSBuild inputs | Git. Unity 7 preserves edits to the entry point. |
| `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/`, `*.gen.csproj`, the generated solution and root `NuGet.config` | Local caches, preferences, IDE output and the machine-specific SDK location | Ignore. Unity regenerates these locally. |
| `Builds/` | The executable, runtime libraries and packaged game data | Ignore. Share the complete build folder as a zipped artifact, labeled with its Git revision. |
| Art archive outside the checkout | Unused asset packs, reference renders, original downloads and optional high-resolution masters | Back up separately. Version original work you need to edit again and record which revision produced the in-game export. |

The installed game, the developer's checkout and the Git history can have very different sizes. For example, one model can exist as an editable source, an exported FBX, a cached Unity import and compressed data in a Windows build. Only the required source and export need versioning. The cache and build can be recreated.

Unity 7 uses [MSBuild by default](https://docs.unity.com/en-us/engine/7000.0/manual/programming-environment/script-compilation/msbuild/unity). Open the project with Unity once before using the generated solution. This restores the Editor's local NuGet feed and generates the assembly projects.

Unity gives assets stable IDs in their [metadata files](https://docs.unity3d.com/6000.3/Documentation/Manual/AssetMetadata.html). Move and rename assets in Unity's Project window so the metadata follows them. Losing the ID can break a scene's references even if the filename stays the same. Keep text serialization enabled so Git can show changes to scenes and prefabs. Unity documents [which import data is generated](https://docs.unity3d.com/6000.0/Documentation/Manual/asset-database-contents.html) and [why the package lock belongs in Git](https://docs.unity3d.com/6000.0/Documentation/Manual/upm-conflicts-auto.html).

## When assets get big

[Git LFS](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-git-large-file-storage) puts a small pointer in the Git commit and stores the corresponding binary on an LFS server. With LFS installed and configured, opening the checkout in Unity still gives you a normal file. One commit can pin the exact model, its metadata and the script that uses it.

The [attributes file](../.gitattributes) tracks models, editable art, high-resolution image formats, WAV audio and MP4 video through LFS. Small PNGs stay in regular Git. For a fresh checkout, install Git LFS, clone the repository and run these at the root before opening Unity.

```powershell
git lfs install --local
git lfs pull
git lfs ls-files
```

Add the model and its `.meta` file, then check `git lfs ls-files` before committing. Apply additional patterns only where useful, such as large WAV recordings or layered PSD files. Adding a rule later leaves older Git history unchanged.

If we choose GitHub, [regular pushes block individual files over 100 MiB](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github). GitHub Free includes [10 GiB of LFS storage and 10 GiB of downloads per billing cycle](https://docs.github.com/en/billing/concepts/product-billing/git-lfs), with a [2 GB limit per LFS file](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-git-large-file-storage). Five distinct 200 MiB revisions of one model use about 1,000 MiB of storage. Old revisions keep counting across billing cycles.

Git LFS can use a [separate server](https://github.com/git-lfs/git-lfs/blob/main/docs/api/server-discovery.md) via `lfs.url` in a committed `.lfsconfig`. If we choose GitHub for Git and a separate GitLab or Gitea project for LFS, configure authentication for both hosts and check retention on the asset host. Test a push and a clean clone before relying on it. [GitHub checks for missing LFS objects](https://docs.github.com/en/repositories/working-with-files/managing-large-files/resolving-git-large-file-storage-upload-failures), so a local URL override alone can leave a push blocked. Never commit credentials.

For third-party assets, record the source URL, author, version, license and any credit requirements when importing. Check sharing rights before pushing source files, even for free downloads. If an asset cannot be shared with everyone who has repository access, document how authorized developers can restore the exact version or pick a replacement.

## First playable duel

Run `unity command script eval --file tools/check-difficulty.cs --timeout 120` from the default muted loadout to compare all three rivals on Easy and Standard. The [seeded check](../tools/check-difficulty.cs) resets bot memory between rounds. The main duel harness uses Standard regardless of the locally saved choice. Change `easy` in a temporary copy to compare Easy.

For the campaign, start from the default loadout in muted Play mode and run `unity command script eval --file tools/check-bounty.cs --timeout 120`. This [integration check](../tools/check-bounty.cs) drives the board and real combat ticks through the summit, then loses a replay and returns to the standalone loadout. It restores the local best score. [BountyChecks](../Assets/Tests/BountyChecks.cs) covers contract payouts, gear, draws and reset behavior in EditMode.

Open [SampleScene](../Assets/Scenes/SampleScene.unity) and press Play. The [loadout prefab](../Assets/Loadout/Loadout.prefab) previews a copy of the scene's tuning. Pick Rust Jack or Sable and a shared weapon, skill and shield setting. Click **Start Duel** to apply the choices and begin the countdown. Press **L** (`Player/Loadout`) to reopen the screen. Esc discards edits. Check that the clock, score, rival and ammo stay unchanged while previewing, and that applying the choices from the result screen resets the score and equips both fighters.

Aim with the mouse, click to fire, hold A/D to move sideways or tap S to duck. In free movement, hold Z/X or mouse back/forward to lean independently. F cycles through free movement, three fixed positions and returning leans. G toggles shields for both fighters. Shields start on. Hold the right mouse button to guard. Each in-match toggle resets the score and bot memory. Mode choices carry into rematches for this Play session. Escape pauses the duel. Click to resume or advance past a result. The **Halfstep** scene object holds the combat and bot settings.

Build one offline round against a bot. The three amber lights go out once, you dodge a committed shot, and you have time to fire back. Either fighter can win, and one click starts a fresh round. Use one pistol and location-based damage. This exercise covers only the original pistol duel. See the [roadmap and backlog](roadmap.md) for the current game and planned work.

### 1. Open the project

Open the repository root with the Editor version in [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt). Keep it outside automatic cloud sync. Check [the ignore rules](../.gitignore), visible metadata and Force Text serialization. Start with [SampleScene](../Assets/Scenes/SampleScene.unity), which already has a camera and light.

After each code change, let the running Editor compile and check for zero errors with `unity command console status`.

### 2. Set up the arena and fighters

Add a bare platform and three countdown lamps. Make one reusable [fighter prefab](https://docs.unity3d.com/6000.0/Documentation/Manual/Prefabs.html) with a pistol. Place two copies facing each other six meters apart. Put the camera at the player's eye level. Adjust the gap until the whole opponent fits in view and their hands and feet are easy to read.

Attach separate colliders to the moving head, torso, gun arm, guard arm and each leg. Label each with its fighter and hit location. Check that the shapes follow the visible body through a lean and a duck, including halfway through each movement.

### 3. Run both fighters through the same rules

Advance combat in plain C# on a fixed tick. Each tick takes both fighters' aim, fire and dodge inputs. The rules control weapon and dodge timing, HP and the round outcome. Use `MonoBehaviour` components to connect the rules to Unity input, moving parts, raycasts and presentation.

Put starting HP, [damage by location](game-brief.md#first-playtest), weapon timings, fighter spacing, dodge distances and recovery times in shared tuning data such as a `ScriptableObject`. Keep each fighter's current HP and timers separate.

Move the head and torso sideways for a lean and lower them for a duck. Leave the legs exposed during a lean. Allow time to recover from each dodge so the opponent can punish a bad guess.

| Phase | What happens |
| --- | --- |
| Raise | Start the 100 ms raise on the fire press. Aim can still follow the opponent. |
| Commit | Lock the shot direction and give the dodge cue. Use the 260 ms commitment setting. The camera can still turn freely. |
| Fire | Apply both fighters' poses for this tick, then trace a ray along the saved direction. Ignore the shooter's own colliders. Pass the first hit location or a miss back to the rules. Apply damage once per hit. |
| Recover | Set recovery to 750 ms, hit or miss. Queue one press in the final 150 ms. A miss adds no movement delay. |

These are tuning values. At the current 20 ms combat tick, the measured raise, commitment and recovery take 5, 14 and 38 ticks respectively. A counter can land after the rival recovers but before their next shot fires.

### 4. Connect the controls and shoot a stationary opponent

Use the project-wide [Input System actions](../Assets/InputSystem_Actions.inputactions). Read mouse aim from `Player/Look` and left click from `Player/Attack`. Use the horizontal component of `Player/Move` for A/D and its negative vertical component for S. `Player/ToggleFootwork` selects the movement mode. Free movement samples held input every combat tick, with `strafeTime` setting the time to cover one `leanDistance`. Steps and leans use the initial press. `Player/ToggleShield` enables or disables `Player/Guard`. Compare one setting at a time.

Buffer fire and stim presses between ticks. Read E with `Player/Interact.WasPressedThisFrame()` so a tap works immediately. A wounded fighter can inject when the pistol is ready and the guard and dodge are inactive. The bot takes the first such opening immediately after your shot if it can use a full dose. In Play mode, aim at the torso and press fire. Move the mouse between Commit and Fire. Verify that the camera turns and the shot still hits the torso. Repeat with the target leaning and check that the same shot can miss while a leg remains exposed.

### 5. Test the combat rules

Add a test for every combat rule you change. Run each case for both fighters, starting at 100 HP. Supply known inputs and hit results, then advance the rules one tick at a time without a camera or animation.

| Case | Expected result |
| --- | --- |
| One torso hit | 75 HP remain. Four torso hits end the round. |
| One limb hit | The gun arm leaves 87 HP, the guard arm 89 HP and the leg 85 HP. |
| Three head hits | The first leaves 60 HP. The second leaves 20 HP. The third ends the round. |
| Head, torso twice, then leg | The first three hits leave 10 HP. The leg hit ends the round. |
| Aim changes during Raise and again after Commit | Only the change before commitment affects the shot. |
| A miss followed by another fire press during recovery | HP stays unchanged and no second shot fires during recovery. |
| Feint from ready or during a raise | `Player/Feint` (Q) lowers the pistol before commitment. No glint, shot or damage. Movement stays available. A new round restores the feint. |
| Feint after lock or after spending the charge | The real shot fires normally. |
| A round win, then a draw at match point | Award one point for the win. Replay the draw at the same score. |
| Either fighter reaches the win target | End the match. A rematch starts at 0–0. |
| Stim after a head hit | 60 HP becomes 70 after half a second and 80 after one second. Block movement, fire and guard until completion. |
| Hit during injection | Apply damage normally. A lethal hit ends the round. The charge stays spent through wins, losses and draws until a new match. |

The [combat tests](../Assets/Tests/DuelChecks.cs) use the Unity Test Framework. Run `unity test . --mode EditMode` with the project closed or `unity command test run --mode editor --wait` against the running Editor outside Play mode.

Mute the Game view before entering Play mode. From the opening loadout, run `unity command script eval --file tools/check-showcase.cs` to check the opening, click to skip, aim, countdown, rival victory camera and immediate restart. The script resets the match and returns to the loadout. Restore the previous mute setting after leaving Play mode.

Run [check-rivals.cs](../tools/check-rivals.cs), [check-impacts.cs](../tools/check-impacts.cs) and [check-arms.cs](../tools/check-arms.cs) the same way. These cover swapping opponents, 50 opening shots per gun and selection, impact cleanup, grip poses and the first-person rig. Also check the recap in a long round. A/D flips pages and a click starts the next round even during the victory pose.

For the [bot aim regression check](../tools/check-bot-aim.cs), open SampleScene and enter Play mode with default free movement. Run `unity command script eval --file tools/check-bot-aim.cs` from the project root. The same duck should produce the same shot direction and hit with or without frames drawn between combat ticks. The P22 check also compares one tick of movement with two ticks in either direction and a duck. Only the longer moves and the duck should trigger the occasional lower aim on the following shot.

The P23 check compares standing, ducking before lock and ducking after lock. An early duck should put the bot's aim 55 cm below standing eye level. Learned lateral leads and predicted ducks still apply. All cases must lock and fire on the same ticks, with the direction fixed after lock.

The P25 check makes two early strafes and expects one bluff before the third real shot. It also checks that a fake from ready or during a raise spends the bot's planned guard only if the shield starts to lift. A partial lift leaves the shield available. In Play mode also try Q after the glint and check the rival cue and round log. Set the Duel component's `feintAfter` to zero in Play mode to compare against a bot that never bluffs.

The [balance harness](../tools/duel-harness.cs) runs only combat ticks. Leave `firstTo` at `null` for single rounds. Set it to 2 or 3 for scored matches and set `matchesPerSession` to control how often the bot forgets the player. The scripted player uses the bot's injection policy. Set `stimHealth` to 0 for the previous baseline.

Click **Start Duel** to apply the loadout before running the harness. From the menu, `DuelSession` runs the last applied settings or the initial defaults. During a duel, press **R** (`Player/ToggleWeapon`) to try revolvers, shotguns and rotation in turn. Press R once more for pistols. Check the weapon and timings in the report header. Use scored matches for rotation because each new match starts with pistols. **T** (`Player/ToggleSkill`) switches both fighters between the stim and Quick Hands. Use E (`Player/Interact`) to activate either skill. Switching restarts the match.

With the Game view muted in Play mode, run `unity command script eval --file tools/weapon-matches.cs --timeout 300` for [200 moving matches](../tools/weapon-matches.cs) with the selected equipment. It resets bot memory every five matches. Compare it with the fixed strategies above. Both scripts use identical equipment on both sides.

| Play mode check | Expected result |
| --- | --- |
| Fire six Longspur shots into empty space | The hammer falls, the cylinder turns once per shot and the sixth shot starts a 90-tick cylinder swap. Feinting spends no ammunition. |
| Fire two Rattler shots | Seven rays resolve independently against the pose at firing. The second shot opens the breech for a 100-tick reload. Check the shell pair in each hand and the ammo count. |
| Move, duck and queue during either reload | Movement stays responsive. The busy off hand cannot guard. A click in the last 150 ms queues the next raise. The camera stays steady. |
| Press E during reload with Quick Hands | Reload accelerates once. The glint and aiming time stay unchanged. A new round keeps the charge spent. A new match restores it. |
| Play four rounds in rotation | Both models and both ammo counts follow pistol, revolver, shotgun, pistol. No ejected parts or tracers carry into a fresh round. |

Both scripts reset the match and bot memory, stop existing audio and mute the duel while running. `DuelAudio` skips playback on a muted source so accelerated shots never enter the mixer. Both scripts check for unexpected playback and restore the previous mute setting. Mute the Game view before entering Play mode and restore it after leaving to cover the time outside the scripts.

With shields enabled, run `unity command script eval --file tools/check-guard.cs` in a fresh Play session. The [shield check](../tools/check-guard.cs) fires rays in both directions with the guard up and down. The lower torso should be protected only while guarding. Head and leg shots should still connect. The check resets the match and bot memory.

Run `unity command script eval --file tools/check-reload.cs` in muted Play mode for the [reload check](../tools/check-reload.cs). It compares both fighters' hit zones through a full Longspur and Rattler reload.

From the fresh muted loadout, run `unity command script eval --file tools/shotgun-aim.cs --timeout 300` for the [P32 comparison](proposals.md#p32--rattler-shotgun). It plays 100 rounds per rival and aim height with the cap disabled, the live cap, then the live cap with faster reactions. Check wins and damage per blast together. The script restores the loadout and bot settings.

Run `unity command script eval --file tools/check-stim.cs` in SampleScene Play mode for the [stim check](../tools/check-stim.cs). Both fighters inject with shields on and off. The injector should stay in the hand, touch the injection site at half dose and be put away afterwards. The check resets the match.

The [P11 shot indicator](proposals.md#p11--decide-whether-your-own-dodge-moves-your-committed-shot) has a separate local check. If your checkout includes `tools/check-shot-shift.cs`, run `unity command script eval --file tools/check-shot-shift.cs` in a fresh Play session with free movement. It checks that turning alone leaves the diamond hidden, strafing reveals the original aim point, the shot lines up with the amber cross and the cue clears on fire. It resets the match and bot memory.

### 6. Give the bot one habit

Have the bot track the player, raise its pistol and commit through the same inputs as the player. Give it one recognizable response with occasional variation. For example, it usually ducks when the player's pistol rises. Keep that tendency across rematches so players can learn it.

Try leaning early enough for the bot to follow, then leaning just after commitment. Check that the late lean can save you and that predicting the bot's duck gives you a better shot.

### 7. Make the timing readable

Drive the pistol animation, recoil, muzzle glint and sound from combat events. Pair the glint with a distinct sound at commitment. Give hits and misses their own visible and audible responses. Aim for feedback within 100 ms of each event and consistent frame timing.

Check that a player can tell when tracking ends, which body part was hit and when the shooter is ready again. Record any timing problems against the relevant [proposal](proposals.md#status) so the owner can decide whether to reopen it.

### 8. Score the match and rematch

Start each round at 100 HP. Block shots until the last lamp goes out. When a fighter runs out of HP, stop combat and award one point to the survivor. A double knockout scores nothing. The [first-to-three format](proposals.md#p13--make-a-duel-last-longer) uses `Tuning.roundsToWin` (default 3). The match clock includes countdowns and excludes pauses and time on result screens.

Click through a win, a loss and a draw. Check that the score and learned responses carry forward while HP, poses and round timers reset. At 2–2, check the deciding-round cue. After the final point, click to rematch at 0–0. The bot retains its free-movement reads across rematches. No continuation click should fire the pistol.

### 9. Build and playtest on Windows

Save the scene and prefab and review the Git diff, including the assets' `.meta` files. Include the arena in [File → Build Profiles](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-settings/build-profiles-reference) and run the Windows build outside the Editor. Before sharing it, verify that a clean clone with LFS can open the scene and produce a working build.

Record round lengths and count unprompted rematches. Use the [six playtest questions](game-brief.md#what-to-watch-for) to check whether players can explain misses, counterattack, choose targets and learn the bot's habit. If waiting or firing as fast as possible wins consistently, revisit timing before adding equipment.

## GitHub Actions

The [Unity workflow](../.github/workflows/unity.yml) runs on published releases and on pull requests and pushes to `main` that change more than docs or Markdown. A Linux job checks C# formatting without a Unity license. The optional Windows job needs a serial because Unity Personal licenses cannot activate on a GitHub-hosted runner. Until enabled, run the tests and builds locally.

On pull requests and pushes the Windows job skips tooling-only changes unless they touch either packager. It installs the pinned Editor and Mac Build Support, compiles with analyzers, runs EditMode tests and builds both desktop players. It publishes the test XML when available and both players and the Windows installer on success. Extract the Windows archive before launching `Halfstep.exe`. For macOS, unpack the artifact to get `Halfstep.zip`, then use the [Mac test instructions](#build-the-macos-test-player-on-windows).

To turn on the Windows job, add `UNITY_LICENSE_SERIAL` in **Settings → Secrets and variables → Actions → Repository secrets**, then set the repository variable `UNITY_WINDOWS_CI` to `true` on the **Variables** tab. Serials come with paid Unity plans. Use a serial that supports unattended [Unity CLI activation](https://github.com/Unity-Technologies/setup-unity-cli#licensing). The workflow returns the seat after the build or a failed test. [GitHub withholds repository secrets](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets) from fork pull requests, so those runs cannot activate Unity.

To reproduce the Windows checks locally, close the project first and run these commands from the repository root with a licensed Editor and Unity CLI installed. Setting `CI` turns analyzer warnings into errors, as in the workflow.

```powershell
$env:CI = 'true'
unity test . --mode EditMode --output test-results.xml --timeout 2400
unity build . --target StandaloneWindows64 --output Builds/Windows/Halfstep.exe --timeout 1200
```

## Formatting and analyzers

[.editorconfig](../.editorconfig) sets the C# formatting and code style. [Directory.Build.props](../Directory.Build.props) adds the .NET 10 recommended analyzers and [Microsoft.Unity.Analyzers](https://github.com/microsoft/Microsoft.Unity.Analyzers) to every project assembly. Unity 7 only imports that file because [ProjectSettings/enableDirectoryBuild.config](../ProjectSettings/enableDirectoryBuild.config) exists. Keep that one-byte file. Registry packages such as URP and Cinemachine aren't analyzed.

- **In the Editor**, analyzer findings appear as console warnings. When the `CI` environment variable is `true`, as on GitHub Actions, they become errors and fail the compile.
- **NuGet.** The Unity analyzers come from nuget.org as a private build dependency, so a first compile needs network access. Change their version only in `Directory.Build.props`.
- **Formatting.** Check before pushing, from the repository root. Any .NET 10 SDK works, including the one bundled with the Editor at `<Editor>/Data/DotNetSdk/dotnet.exe`. Drop `--verify-no-changes` to fix the files instead. Keep the two folders as separate commands: one `--include Assets tools` run at the root reports 0 files checked.

  ```powershell
  dotnet format whitespace Assets --folder --verify-no-changes
  dotnet format whitespace tools --folder --verify-no-changes
  ```

- **Two intentional exceptions.** `Tuning` in [DuelRules.cs](../Assets/Combat/DuelRules.cs) and the balance settings in [Duel.cs](../Assets/Duel.cs) stay public fields, under a narrow `#pragma warning disable CA1051`. The scene stores them by these names, and the [duel harness](../tools/duel-harness.cs) overrides them by name. Every other serialized field is private or internal with `[SerializeField]`. Don't add blanket suppressions. Fix the code, or scope a `#pragma` to the lines that need it and say why.
- **Package warnings.** Cinemachine reports CS8765, and Cinemachine and URP report UAC1001. These come from package code, which we don't edit, and don't fail CI.
