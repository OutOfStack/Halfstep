# Agent instructions for Halfstep

Halfstep is a playable first-person 3D duel in Unity and C#. Start with [the active milestone](docs/roadmap.md), [current build](README.md), [game brief](docs/game-brief.md) and [development guide](docs/development.md).

## Deliver a playable milestone

- The owner approves the outcome. Within that scope, take creative and technical decisions yourself. Work through art, implementation, in-game review and fixes before handing over a playable result. Ask about consequential design changes, purchases, external uploads or genuine blockers. Routine style, layout and implementation choices are yours.
- Prioritize the first minute a player sees. Use the [concept](docs/halfstep-concept.png) and actual gameplay captures as visual references. Look for suitable licensed, commercially usable assets before building replacements. Spend custom work on details that define Halfstep or are visible in play. Follow the [asset guide](docs/art-and-assets.md).
- Split independent work across agents when useful. Give each a distinct file or asset to own. One integrator controls the live Editor, imports, scene and final review. Ask Claude for a second opinion when the tradeoff warrants it. Share only information the owner has authorized.
- Review fresh captures in motion and at gameplay distance, including the opening, combat and result. Fix visible defects yourself. Verify responsiveness, frame time, restart and pause with the Game view muted. Restore prior Editor settings. Report what changed, how to try it and what remains uncertain.
- Keep balance checks automated. Reserve human playtesting for questions about enjoyment, clarity and feel. Avoid detours into speculative infrastructure or repeated tuning during a presentation pass.

The brief's "What we've decided" and the [proposal status table](docs/proposals.md#status) are settled. Get owner approval for consequential gameplay changes outside the agreed milestone. Reopen an Accepted or Rejected decision only at the owner's request, using the original ID and recording the reason. Presentation work within an approved milestone needs no separate proposal.

## Project

- Unity `7000.0.0b2` (Unity 7 beta), Universal Render Pipeline, Windows prototype. Don't change the Editor version or upgrade packages without asking.
- Halfstep targets **.NET 10** (`net10.0`) and uses **C# 14**. Use modern C# features where they make the code clearer. Unity's bundled compiler resolves `LangVersion=latest` to C# 14.
- Input goes through the Input System (`com.unity.inputsystem`, set as the only input handler) and the project-wide actions in `Assets/InputSystem_Actions.inputactions`. Read input through actions, not `Keyboard.current`, `Mouse.current` or the legacy `Input` class.
- Unity 7 builds C# with MSBuild. `Main.EntryPoint.csproj` and `global.json` are tracked, editable inputs. Generated `*.gen.csproj` files and the solution are not.
- `com.unity.pipeline` is installed, so the Unity CLI (`unity`) can drive a running Editor for this project.

## Unity files

- Never edit `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/`, `Builds/`, generated project files or the root `NuGet.config`.
- Every asset has a `.meta` file holding its ID. Create, move, rename and commit an asset together with its `.meta`, or scene and prefab references break.
- Scenes, prefabs and other assets use text serialization. Prefer an Editor script or the Unity CLI over hand-editing their YAML, and keep any hand edit small.
- Models, editable art, high-resolution images, WAV audio and MP4 video go through Git LFS (see `.gitattributes`). Check `git lfs ls-files` before committing a large binary.
- For every third-party asset, record its source URL, author, version, license and credit requirements when importing it.

## Code

- Keep damage and round outcomes in ordinary C#. `MonoBehaviour` components only connect Unity objects to those rules.
- The bot and the player use the same damage and recovery rules.
- Keep tunable numbers (damage, timing, distances) in data such as ScriptableObjects, not hardcoded.

## Verifying a change

- After a code change, check that the project compiles with zero console errors (`unity command console status` against a running Editor).
- EditMode tests live in `Assets/Tests` and use the Unity Test Framework. Run them with `unity command test run --mode editor --wait` against a running Editor (add `--save` if the scene has unsaved changes).
- Every change to a combat rule gets a test, starting with the checks in `docs/development.md` step 5.
- To compare balance before and after a change, run `tools/duel-harness.cs` in Play mode (see its header) and log the output in `docs/proposals.md`. Check that the user isn't in Play mode first, and don't recompile while Play mode is running.

## Git

- Commit changes on a new branch, never directly on `main`. Start the branch name with the change type, such as `feat/…`, `fix/…`, `docs/…`, `refactor/…`, `test/…` or `chore/…`. Use names like `feat/near-miss-tracers`. Never create branches with a `codex/` prefix.
- Write commit messages in the Conventional Commits style: `type(optional scope): summary`, such as `fix(bot): read the player's dodge after two repeats`.
- Don't add `Co-authored-by` lines or any other attribution to Claude, Codex or another agent, in commit messages or in pull or merge request descriptions.

## Desktop releases

- For normal PRs, run the relevant checks locally and let GitHub run its available checks. Take care of builds yourself. A merge alone doesn't call for a release.
- When the owner asks for a release, include a new numeric Unity `bundleVersion` in the release changes. Use a clean, pushed checkout of the merged commit unless the owner chose a different revision. Follow [Release on GitHub](docs/development.md#release-on-github).
- Run `make release` on Windows with the pinned Editor closed and Mac Build Support installed. Verify both the Windows x64 installer and the Apple silicon ZIP in the same GitHub draft. Never publish without owner approval.
- Treat the ad hoc signed Mac ZIP as a test build. Verify launch, Metal rendering and cross-platform play on a Mac before claiming runtime support for that build. Record any untested steps and signing status in the release notes.

## Skills

Shared skills live in `.agents/skills/`. Claude Code uses relative symlinks in `.claude/skills/` to load the same files.

- For Unity tasks, load the locally installed `using-unity` skill first when available.
- For general game systems (patterns, performance, networking), use the [game-developer skill](.agents/skills/game-developer/SKILL.md).
- For seeded duel comparisons, weapon balance and strategy regressions, use the [halfstep-balance skill](.agents/skills/halfstep-balance/SKILL.md). Mute the Game view before starting automated playtests and restore its previous setting afterward.
