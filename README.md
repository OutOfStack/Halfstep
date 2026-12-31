# Halfstep

Halfstep is a first-person dueling game. Face a friend in a private match, challenge a rival offline or take the freight lift through a three-opponent bounty hunt.

![First-person duel at Redrock Station as Rust Jack takes aim across the canyon lift](docs/duelist.png)

## Current build

- **[High Noon](docs/game-brief.md#high-noon)** — Invite a friend to a private online duel with a six-character room code. Win three rounds to take the match and keep score across rematches.
- **[Bounty Run](docs/game-brief.md#bounty-run)** — Three contracts, a traveling lift, an outfitter and a final showdown with the Warden. Completed runs have a local high score.
- **The Last Shift** — A short standalone scene with two endings. Play one pistol round with Rust Jack, then click to descend. Watch the lamps. At the end, choose **Main Menu** or **Retry Descent**.
- **Gameplay decisions** — The [proposal log](docs/proposals.md#status) records settled rules and active playtests.
- **Redrock Station** — Choose Rust Jack for a duel against a countershooter or Sable for an aggressive opening. Both rivals have their own introduction and victory pose. See the [showcase checklist](docs/roadmap.md).

## Play

**Windows** — Download `Halfstep-<version>-windows-x64-setup.exe` from [GitHub Releases](https://github.com/OutOfStack/Halfstep/releases), run it, then open **Halfstep** from Start. The installer is unsigned, so Windows may show a SmartScreen warning. Uninstall through **Settings → Apps → Installed apps**. Your preferences and Bounty Run scores are kept.

For the portable ZIP, extract the whole folder and run `Halfstep.exe`. To build either version, see the [Windows setup guide](docs/development.md#build-and-run-on-windows).

**macOS** — See [Apple silicon test builds](docs/development.md#build-the-macos-test-player-on-windows) for packaging and launch instructions.

**Unity Editor** — Open the repository in Unity `7000.0.0b2`, open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**.

Click **Graphics** beside the Halfstep logo to choose **Windowed** or **Fullscreen**, resolution and quality. Select **Apply**, then **Keep Changes** within 12 seconds to save a new display mode. **Esc** cancels. Balanced is the default quality. [Ray GI](docs/art-and-assets.md#graphics-presets) adds ray-traced indirect lighting on supported devices. The v0.1.0 prerelease predates these settings.

Open **High Noon** on two matching builds with internet access. One player selects **Host a Room** and shares the code privately. The other enters it and selects **Join**. The host sets the weapon, skill and shields for both players. Review the shared rules, then both ready up.

The [0.2.0 prerelease](https://github.com/OutOfStack/Halfstep/releases/tag/0.2.0) predates automatic connection. If both players use 0.2.0, enter `wss://hs-relay.outofstack.dev` on both machines first.

Choose **Easy** or **Standard** for bots, then **Bounty Run** for the campaign or **Start Duel** for a single match. Easy gives you more openings. Standard keeps the original difficulty.

[Controls and HUD](docs/game-brief.md#controls-and-hud) · [Duel rules](docs/game-brief.md#how-a-duel-works) · [Playtest questions](docs/game-brief.md#what-to-watch-for)

## Development

The [roadmap and backlog](docs/roadmap.md) is the single list of priorities, planned features and ideas to test. [Art and assets](docs/art-and-assets.md) covers the arena, fighters, equipment, credits and export instructions.

The project uses Unity 7 beta, URP, .NET 10 and C# 14. See the [development guide](docs/development.md) for setup, tests and builds. With the prerequisites installed, run `make setup` once and `make build run` to rebuild and play the latest code.

## License

Halfstep's source code, including C# files under `Assets/`, is licensed under MIT. OutOfStack reserves all rights it holds in the game assets, including scenes, prefabs, materials and artwork. See [LICENSE](LICENSE) for the full terms.
