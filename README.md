# Halfstep

Halfstep is a first-person pistol duel for Windows. The offline prototype is playable against a bot in first-to-three matches.

![The mechanical gunslinger on the lift above the canyon in Unity](docs/duelist.png)

## Current build

- **Playable today** — One arena, one pistol, free sideways movement, leaning, ducking, shields, feints and location-based damage. The bot adapts to rapid fire. Matches support instant rematches.
- **Gameplay decisions** — The [proposal log](docs/proposals.md#status) records settled rules and active playtests.
- **Art** — The lift opens onto a sunlit canyon. The mechanical gunslinger, first-person pistol and armored forearm are playable. Both fighters use a shield and a stim injector.
- **Multiplayer** — Private online duels are planned for a later build.

## Play

**Windows** — If you have a build, run `Halfstep.exe` from the extracted folder. To build from source, follow the [Windows setup guide](docs/development.md#build-and-run-on-windows).

**Unity Editor** — Open the repository in Unity `7000.0.0b2`, open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**.

[Controls and HUD](docs/game-brief.md#controls-and-hud) · [Duel rules](docs/game-brief.md#how-a-duel-works) · [Playtest questions](docs/game-brief.md#what-to-watch-for)

## Development

The [roadmap](docs/roadmap.md) covers the freight lift, asset sources and the next visual milestone.

The project uses Unity 7 beta, URP, .NET 10 and C# 14. See the [development guide](docs/development.md) for setup, tests and builds. With the prerequisites installed, run `make setup` once and `make build run` to rebuild and play the latest code.

## License

Halfstep's source code, including C# files under `Assets/`, is licensed under MIT. OutOfStack reserves all rights it holds in the game assets, including scenes, prefabs, materials and artwork. See [LICENSE](LICENSE) for the full terms.
