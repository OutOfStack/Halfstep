# Building the first duel in Unity

[Game brief](../README.md) · Windows prototype · Unity 7 beta · Universal 3D

Keep the project in one Git repository. The working directory on this PC is `F:\Dev\Halfstep`. A fresh checkout should contain or fetch everything required to build the same duel, including the correct model and the settings that tell Unity how to import it.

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

## A C# developer's first iteration

1. **Open the project.** Keep the Unity project at the Git root and outside automatic cloud sync. Check [the ignore rules](../.gitignore), visible metadata and Force Text serialization. Start with one saved scene.
2. **Assemble the arena.** A scene is a saved arrangement of objects. Place a floor, camera, lights and two simple figures. A [prefab](https://docs.unity3d.com/6000.0/Documentation/Manual/Prefabs.html) is a reusable object template. Make one fighter prefab with separate hit shapes for head, torso, arms and legs, attached to the parts that move.
3. **Implement one rule in C#.** Start with ordinary C# for damage and round outcomes. Attach a `MonoBehaviour` component to connect a Unity object to the rule. For one pistol shot, trace a ray from the aim point into the scene, identify the first body part hit and apply damage. Both the bot and the player use the same rule.
4. **Run it in the Editor.** Press Play, shoot the torso and check that 100 HP becomes 65. Add the lean and verify that the same shot can now miss the torso while a leg remains hittable. Tune the bot's firing delay in the [Inspector](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/inspecting-scripts). Reapply the chosen scene component values after leaving Play mode because temporary edits reset.
5. **Keep a small test.** Check that one head hit leaves 45 HP and a second ends the round. Playtest whether the opponent's pose gives enough warning to dodge. Save the scene and prefab, review the Git diff and commit the working change with its metadata.
6. **Build a milestone.** Use [File → Build Profiles](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-settings/build-profiles-reference) to include the arena and build for Windows. Run the build outside the Editor. Before sharing it, verify that a clean clone with LFS can open the same scene without missing assets and produce a working build.

The first milestone is a complete offline round with a countdown, a bot that commits to a shot, a dodge that actually changes what gets hit, and a rematch. Save networking and equipment progression for after that loop feels good.
