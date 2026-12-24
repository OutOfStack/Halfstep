# Halfstep

Halfstep is a first-person dueling game for Windows. Play a single offline match or take the freight lift through a three-opponent bounty hunt.

![The mechanical gunslinger on the lift above the canyon in Unity](docs/duelist.png)

## Current build

- **[Bounty Run](docs/game-brief.md#bounty-run)** — Three contracts, a traveling lift, an outfitter and a final showdown with the Warden. Completed runs have a local high score.
- **Gameplay decisions** — The [proposal log](docs/proposals.md#status) records settled rules and active playtests.
- **Redrock Station** — Choose Rust Jack for a duel against a countershooter or Sable for an aggressive opening. Both rivals have their own introduction and victory pose. See the [showcase checklist](docs/roadmap.md).
- **Multiplayer** — Private online duels are planned for a later build.

## Play

**Windows** — If you have a build, run `Halfstep.exe` from the extracted folder. To build from source, follow the [Windows setup guide](docs/development.md#build-and-run-on-windows).

**Unity Editor** — Open the repository in Unity `7000.0.0b2`, open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**.

Choose **Bounty Run** at the top of the loadout to see the first contract. For a standalone match, choose your rival and equipment and click **Start Duel**.

[Controls and HUD](docs/game-brief.md#controls-and-hud) · [Duel rules](docs/game-brief.md#how-a-duel-works) · [Playtest questions](docs/game-brief.md#what-to-watch-for)

## Development

The [roadmap](docs/roadmap.md) tracks Bounty Run, content expansion, macOS support, private multiplayer and release polish. [Art and assets](docs/art-and-assets.md) covers the arena, fighters, equipment, credits and export instructions.

The project uses Unity 7 beta, URP, .NET 10 and C# 14. See the [development guide](docs/development.md) for setup, tests and builds. With the prerequisites installed, run `make setup` once and `make build run` to rebuild and play the latest code.

## License

Halfstep's source code, including C# files under `Assets/`, is licensed under MIT. OutOfStack reserves all rights it holds in the game assets, including scenes, prefabs, materials and artwork. See [LICENSE](LICENSE) for the full terms.
