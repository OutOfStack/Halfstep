# Agent instructions for Halfstep

Halfstep is a playable first-person 3D duel prototype in Unity and C#. Read [README.md](README.md) for the current build, [the game brief](docs/game-brief.md) for design decisions and [the development guide](docs/development.md) for project setup. The brief's "What we've decided" section is settled. Only implement proposed changes when the user has approved them.

Check the [proposal status table](docs/proposals.md#status) before suggesting or reviewing gameplay changes. Treat Accepted and Rejected decisions as settled unless the user reopens them. Reuse the original ID and record what prompted the review.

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

## Skills

Shared skills live in `.agents/skills/`. Claude Code uses relative symlinks in `.claude/skills/` to load the same files.

- For Unity tasks, load the locally installed `using-unity` skill first when available.
- For general game systems (patterns, performance, networking), use the [game-developer skill](.agents/skills/game-developer/SKILL.md).
- For seeded duel comparisons, weapon balance and strategy regressions, use the [halfstep-balance skill](.agents/skills/halfstep-balance/SKILL.md). Mute the Game view before starting automated playtests and restore its previous setting afterward.
