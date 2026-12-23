# Halfstep roadmap

## Suggested priorities

1. **Visual overhaul.** Finish one view of the freight lift, one recognizable rival and the player's pistol and hands. Animate the movements that tell the player what the rival is doing.
2. **Game feel.** Give shots weight through recoil, hit reactions, sparks and layered audio. Keep the crosshair responsive throughout.
3. **Weapon variety.** Give a revolver and a semi-automatic pistol distinct firing rhythms. Test whether players change how they fight when they switch.
4. **Skills and equipment.** Try a small set of loadout choices once the weapons give players a reason to choose between them.
5. **Private multiplayer.** Let two people play and rematch in a private duel.

Invite people to play the offline build after each visible change. Watch what they notice without coaching. Use scripted duels to catch regressions and obvious exploits. A particular bot win rate shouldn't hold up the art pass.

## First milestone — one playable freight lift

The [first arena pass](lift.png) is playable in [SampleScene](../Assets/Scenes/SampleScene.unity). The original white strips competed with the rival's gun. The new lighting keeps the shutter quiet behind the rival. Claude independently recommended the same order of lift, rival, then first-person pistol.

In Unity, expand **Freight lift → Lift lighting** to tune the warm key, cool rim and work lights. The three **Signal** renderers are linked to the duel countdown. The gantry, side frames and pipes use shared meshes in [Assets/Lift](../Assets/Lift).

### Before the overhaul

![The original lift has bright white strips framing a flat shutter](lift-before.png)

### Temporary Unity study

![The rival aims against a cool steel shutter, framed by warm work lights and cables](lift-study.png)

The study used the gameplay camera at the existing six-meter distance. The muzzle glint stands out in this frame. In the [guard view](lift-guard.png), the amber shield edge is clear but the raised pistol obscures part of the shield. Check that overlap before choosing a larger weapon.

### Implementation order

1. **Lift — playable.** Worn steel, warm work lights, bundled cables and round countdown lamps frame the cool light behind the rival.
2. **Rival — playable.** See the [gameplay view](duelist.png), [close-up](duelist-detail.png) and [concept art](halfstep-concept.png). The [duelist prefab](../Assets/Duelist.prefab) uses an ivory mask, an amber lens, a scarf, a leather jacket and mechanical limbs. The new meshes follow the existing joints. All 13 body hit zones and the muzzle and eye anchors are unchanged. The stance is narrower than the concept to keep the boots aligned with their hit zones.
3. **Pistol and hands — next.** Build a detailed close-up model with worn grips and a mechanical forearm. Keep the current sightline and muzzle location. Polish raise, feint, fire, guard and stim animations against the existing combat timings.

In a short muted Editor check at 1355×538, the original scene averaged 118 FPS and the new lift averaged 117 FPS over three seconds each. The countdown ran from three lights to zero. The rival was visible at both movement limits in 16:9 camera renders. Next, watch a new player at normal speed. Can they tell when the round starts, when the rival commits to a shot and what the shield covers?

## Asset shortlist

Start with free materials and modular props. Spend custom modeling time on the faceplate, scarf and first-person weapon, where the design is most visible.

### Imported lift textures

These [Poly Haven assets are CC0](https://polyhaven.com/license) and require no attribution. The imported versions are the 1K JPG diffuse and OpenGL normal maps downloaded on 2026-12-22. The filenames in [Assets/Lift](../Assets/Lift) use the source IDs and the suffix `_nor_gl` for normal maps.

| Material | Artist | Use |
| --- | --- | --- |
| [Metal Plate 02](https://polyhaven.com/a/metal_plate_02) | Rob Tuytel | Shutter, center floor and structural steel |
| [Metal Plate](https://polyhaven.com/a/metal_plate) | Rob Tuytel | Side tread plates |
| [Rusty Metal 03](https://polyhaven.com/a/rusty_metal_03) | Amal Kumar | Worn rails and painted details |

### Fighter assets

[Assets/Fighter](../Assets/Fighter) contains the original joint-mounted meshes, their materials and a procedural worn ivory finish. The second pass adds a layered optic, jaw vents, reinforced shoulder rim, folded sleeves, stitched seams, cartridge loops and knee vents. The [close-up](duelist-detail.png) uses a separate inspection angle. The [gameplay capture](duelist.png) shows what reads at six meters.

The jacket uses Rob Tuytel's [Brown Leather](https://polyhaven.com/a/brown_leather) from Poly Haven, 1K JPG albedo and OpenGL normal maps downloaded on 2026-12-22. The maps are [CC0](https://polyhaven.com/license) and require no attribution. The armor reuses the lift's Metal Plate 02 normal map.

### Candidates to try

| Need | Source | First check |
| --- | --- | --- |
| Lift fittings | Poly Haven's [Modular Electric Cables](https://polyhaven.com/a/modular_electric_cables) and [Power Box 01](https://polyhaven.com/a/power_box_01), CC0 | Pick a few pieces for the sides. Keep cables out of the aiming area. |
| Safety paint | ambientCG's [Painted Metal 009](https://ambientcg.com/view?id=PaintedMetal009), [CC0](https://docs.ambientcg.com/license/) | Try a narrow strip on the rail and check it against the amber glint. |
| Humanoid proportions | Quaternius [Universal Base Characters](https://quaternius.com/packs/universalbasecharacters), CC0 | Compare the free base mesh with our existing joints before changing the rig. |
| Weapon silhouette | Quaternius [Sci-Fi Gun Pack](https://quaternius.com/packs/scifigun.html), CC0 | Check screen coverage quickly with a simple model. |
| Detailed pistol | Andrei Milin's [Sci-Fi Pistol](https://sketchfab.com/3d-models/sci-fi-pistol-fab28aeb14894752b49149ef00926aff), CC Attribution | Check the rear view, moving parts and exact license before importing. Budget for rigging and credit the artist, source, license and modifications if used. |

For each import, record the source URL, author, version or download date, license and credit requirements alongside the asset. Keep third-party terms distinct from Halfstep's own [license](../LICENSE).
