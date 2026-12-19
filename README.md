# HALFSTEP

*Working title · First-person 3D duels · Unity and C# · Concept stage*

Three amber lights go out. Across the platform, a duelist in a battered leather jacket raises a mechanical arm. You slip left. Their shot chips your shoulder plate. You have time for one clean shot before they recover. Do you crack their visor, slow their gun arm, or hit the knee they keep dodging on?

![Early concept art of a robot duelist facing the player's pistol on an industrial lift](docs/halfstep-concept.png)

*Early concept art. Keep the readable silhouette and worn materials. Push the arena toward darker industrial spaces.*

## What we've decided

- **Combat.** Aim freely in first person. Weapons have believable weight and recoil. Dodges are a little faster and wider than life, with enough recovery time to punish a bad guess.
- **Characters.** Pick a base fighter, then customize weapons, clothing, armor and mechanical parts. A different fighter should still be recognizable after changing gear.
- **World.** A gritty industrial tournament connects different realities. A tactical officer, a gunslinger and a humanoid mech can share the same arena. Scuffed metal, worn fabric, practical lighting and visible repairs tie them together. Aim for realistic 3D proportions and materials.
- **Development.** Use Unity with C# and start with free assets. Build an offline duel against a bot first. Private online 1v1 is the next multiplayer goal.

## How a duel works

Both fighters face each other at a fixed distance. A countdown starts the exchange. Read the opponent's stance, move the threatened body part out of the way, and aim at the opening they leave. Several hits decide a round, even with precise aim.

**Dodge the commitment to shoot.** The bot raises its weapon, tracks you, then commits to an aim point just before firing. A late lean can save you. An early lean gives the bot time to follow. The weapon animation must tell you when the shot is coming. The bot uses the same damage and recovery rules as the player.

**Move the actual target.** A lean shifts your head and torso while leaving your legs exposed. A raised forearm can take a hit meant for your chest. The visible pose and the game's hit detection have to agree.

**Test forward pressure separately.** One idea is to let a successful dodge earn a step forward. The rival gives up the same amount of ground, keeping the distance constant. Try it after stationary duels work and check whether giving up ground creates an interesting choice.

## First playtest

Use one bare platform, two simple humanoid rigs, one pistol type and an instant rematch. Try a six-meter gap, then adjust until the opponent's hands and feet are easy to read. Start with mouse aim, left click to fire, A/D to lean and S to duck.

These are starting values for a 100 HP fighter before armor. Test location-based damage first, then add temporary effects individually.

| Target | Damage | Effect to try later |
| --- | ---: | --- |
| Head | 55 | Visor cracks visibly |
| Torso | 35 | A chest plate can break |
| Gun arm | 18 | Next shot takes longer to steady |
| Guard arm | 15 | Guard recovers more slowly |
| Leg | 20 | Next dodge has less reach |

After a few rounds, check three things.

1. Can you explain which movement made a shot miss?
2. Is there a good reason to aim somewhere other than the chest?
3. Do you want a rematch before there are rewards?

If standing still and firing as fast as possible wins, tune the firing cue, recovery and dodge timing before adding equipment.

## After the first duel

1. **Armor and progression.** Start with one visible breakable plate. Award credits after wins. Try equipment grades from D to S and trade protection against weight or recovery time. For competitive matches, test equal equipment budgets so experience unlocks more choices without deciding the outcome.
2. **Fighter variety.** Try a quick gunslinger with a mechanical arm, a tactical officer with a reinforced guard and a heavy industrial robot. Reuse a humanoid skeleton where possible. One freight lift could stop in different worlds between matches.
3. **Online play.** Try a private match between two friends. Check countdown timing and whether both players agree on close dodges and hits under latency before considering ranked play.

Read the [original pitch](docs/initial-pitch.md) for the full roster, weapon ideas and match format. The [Unity development and storage guide](docs/development.md) covers the project setup and first implementation steps.
