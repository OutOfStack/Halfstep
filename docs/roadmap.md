# Halfstep roadmap

## Suggested priorities

1. **Weapon choice.** Keep the current pistol as the baseline. Add a revolver with a recognizable silhouette, visible cylinder action and distinct recoil. Start with a pre-match choice that gives both fighters the same weapon. Make sure players can identify it across the lift.
2. **Skills and equipment.** Try a small set of loadout choices once the weapons give players a reason to choose between them.
3. **Private multiplayer.** Let two people play and rematch in a private duel.

## How to check balance

Keep the current pistol and bot as a reference. When combat changes, replay the same seeds and strategies with the [duel harness](../tools/duel-harness.cs). Compare round duration, hit rates, wins by strategy and unfinished rounds. Investigate reproducible exploits or regressions before changing values. Record comparisons in the [proposal log](proposals.md).

Use human playtests for things the harness can't tell us. Can players recognize the rival's weapon, see a shield lift and understand what hit them? Do they want another match? Keep working on content between balance checks.

## First milestone — one playable freight lift

The [daylight arena](duelist.png) is playable in [SampleScene](../Assets/Scenes/SampleScene.unity). The horizon sits below the rival's head so the mask reads against open sky.

In Unity, **Freight lift → Canyon** contains the curved **Horizon**, the nearer **Badlands** cliffs and the **Headframe** towers, cables and rails. Tune the sun on **Directional Light** and the character and pistol lights under **Freight lift → Lift lighting**. The three **Signal** renderers still drive the countdown. The old shutter, side walls and work lights are disabled.

At the six-meter duel distance, the raised pistol can obscure part of the shield. Check that the amber shield edge stays visible when testing larger weapons.

### Implementation order

1. **Lift — playable.** Warm sunlight from the left, cool skylight and reflected ground light illuminate the steel deck. The 3D cliffs shift against the distant mesas as the player strafes.
2. **Rival — playable.** Compare the [gameplay view](duelist.png) with the [concept art](halfstep-concept.png). The rival starts in a wide stance with the off hand raised, then steps into the original fighting stance before the countdown ends. The [duelist prefab](../Assets/Duelist.prefab) keeps all 13 body hit zones and the original muzzle and eye anchors.
3. **Pistol and hands — playable.** The first-person pistol has a cycling slide, gloved hand and armored forearm. The front sight lights up at commitment. The pistol moves right to clear the shield. Both fighters grip the stim injector in their left hand. The player presses it to the gun-arm cuff. The rival draws it from the belt, presses it to the chest and returns the empty injector. The dose drains on contact while healing follows the full one-second action.

In a short muted Editor check at 1355×538, the original scene averaged 118 FPS and the new lift averaged 117 FPS over three seconds each. The countdown ran from three lights to zero. The rival was visible at both movement limits in 16:9 camera renders. Next, watch a new player at normal speed. Can they tell when the round starts, when the rival commits to a shot and what the shield covers?

## Hit reactions

The rival's mask snaps back, the jacket twists, each arm recoils independently and the struck knee buckles. First-person hits move the hands while the camera stays steady. Headshots and shield blocks throw sparks. The final hit drops the player's hands or brings the rival to the floor. The result appears immediately and the round log follows the fall. Click at any time to continue.

Tune **Flinch Time** and **Fall Time** on the duelist prefab. Run [check-reactions.cs](../tools/check-reactions.cs) in muted Play mode to check recovery, aim and hit zones. At normal speed, watch whether a flinch can be mistaken for a dodge or an interrupted shot.

## Closing the gap with the concept

Check the new equipment at normal speed. Can players distinguish a feint from a committed shot, track the rival through recoil and see when the shield is ready? Watch for clipping during rapid transitions between firing, guarding and healing.

### Character studies for later

1. Make front, side, back and three-quarter reference views of the same gunslinger. Check proportions, shoulder asymmetry, the tilt of the mask and where the coat and trousers fold under tension.
2. Compare one higher-detail character against the current Blender model. Try a reference-based mesh from Meshy, Tripo or Hunyuan3D if approved. Alternatives include combining artist-made clothing with our mechanical parts or commissioning a character sculpt. Check licensing, cost and whether source art may be uploaded before choosing a service. No new tools or services are required for the current pass.
3. Sculpt folds, overlapping leather, functional joints and chipped armor. Retopologize, unwrap and bake the high-poly details. Give leather, cloth, ivory paint and exposed metal distinct roughness and wear. Compare the result under identical lighting at six meters and up close.
4. Try a skinned rig with believable weight shifts and secondary cloth motion. Verify the eye, muzzle, shield and body zones against the existing combat poses before replacing the joint-mounted model.

## Asset shortlist

Start with free materials and modular props. Spend custom modeling time on the faceplate, scarf and first-person weapon, where the design is most visible.

### Canyon assets

[Assets/Canyon](../Assets/Canyon) contains the Blender meshes for the cliffs and hoist structure. The distant mesas, sky and moon share a curved panorama designed for the duel's aiming range. Recheck the edges if the camera gains free rotation. The panorama (`Redrock.png`) and rock texture (`Sandstone.png`) were generated for Halfstep using OpenAI image generation. The [concept](halfstep-concept.png) guided the panorama. The steelwork reuses the lift materials below.

### Imported lift textures

These [Poly Haven assets are CC0](https://polyhaven.com/license) and require no attribution. The imported versions are the 1K JPG diffuse and OpenGL normal maps downloaded on 2026-12-22. The filenames in [Assets/Lift](../Assets/Lift) use the source IDs and the suffix `_nor_gl` for normal maps.

| Material | Artist | Use |
| --- | --- | --- |
| [Metal Plate 02](https://polyhaven.com/a/metal_plate_02) | Rob Tuytel | Shutter, center floor and structural steel |
| [Metal Plate](https://polyhaven.com/a/metal_plate) | Rob Tuytel | Side tread plates |
| [Rusty Metal 03](https://polyhaven.com/a/rusty_metal_03) | Amal Kumar | Worn rails and painted details |

### Fighter assets

Edit the [Blender source](../Art/Gunslinger.blend) for the rival, including the sidearm. The file contains the posed meshes, procedural materials, lights and a portrait camera. Unity uses [Gunslinger.fbx](../Assets/Fighter/Gunslinger.fbx) and two Cycles bakes in [Assets/Fighter](../Assets/Fighter), a 4096² color atlas and a 2048² tangent-space normal map. The close-up uses a separate inspection angle. The gameplay capture shows the rival at six meters.

For re-export, work on a copy. Leave out the linked copies `Right Boot` and `Right Shin`. Clear location, rotation and scale on the 12 unique mesh objects to restore joint-local coordinates. Keep mesh and material names intact. Export those objects as FBX with -Z forward, Y up, Apply Transform and FBX Units Scale. Unity places each part on its existing joint. Keep the source, FBX and TGA files in Git LFS.

The mechanical fingers are part of `Vambrace`. Its base mesh is a fist. Keep `Relaxed` and `HalfCurl` in that order, set both weights to zero for export and leave Apply Modifiers off. The rival and first-person glove share the same grip timing. Check that the panels clear the knuckles as the shield opens and the rival's hand relaxes when shields are disabled.

### Pistol and equipment

The [Blender source](../Art/Sidewinder.blend) contains the first-person frame, glove and forearm as one mesh, a separate slide, and the shield, injector and dose. The two fighters share the shield and injector models. The rival still carries the sidearm from the gunslinger file.

For [Unity export](../Assets/Sidewinder), clear object transforms in a copy and keep the five mesh names. Export with the same FBX settings as the rival. The meshes share a 4096² color map and 2048² normal map. The `Signal` slot uses the same lit material as the countdown. Tune slide travel and guard clearance on the duelist prefab.

The forearm shield uses [FoldingGuard.fbx](../Assets/Sidewinder/FoldingGuard.fbx). To rebuild it, run [folding_guard.py](../Art/folding_guard.py) with Blender's Python from the repository root. It reads the original Guard in Sidewinder.blend, cuts nine panels and exports two shape keys in order, `Sides` and `Ends`. Keep that order and the existing material assignments. The `DuelFighter` component on the duelist prefab controls the forearm mount and the folded position in first person.

The first-person [left glove](../Art/LeftGlove.blend) closes as the wrist turns. The base mesh is a fist. Keep the shape keys in order, `Relaxed` then `HalfCurl`. The latter lets the fingertips arc around the palm when raising or lowering the shield. The cuff shares the pistol arm's textures.

To re-export, bake the color and normal maps for `Left leather` at 1024² with both weights at zero. In a copy, replace its material slots with `Left Glove`, join `Left cuff` into it and export the combined mesh as `LeftGlove` with the pistol's FBX settings. Leave Apply Modifiers off to preserve the shape keys.

The glove and folded panels share the left wrist. Rotate the glove child to adjust the grip independently of the shield. Adjust `foldedView` and `foldedScale` for the resting view. The shield returns to full size when raised. Check both views with [check-guard.cs](../tools/check-guard.cs).

### Candidates to try

| Need | Source | First check |
| --- | --- | --- |
| Lift fittings | Poly Haven's [Modular Electric Cables](https://polyhaven.com/a/modular_electric_cables) and [Power Box 01](https://polyhaven.com/a/power_box_01), CC0 | Pick a few pieces for the sides. Keep cables out of the aiming area. |
| Safety paint | ambientCG's [Painted Metal 009](https://ambientcg.com/view?id=PaintedMetal009), [CC0](https://docs.ambientcg.com/license/) | Try a narrow strip on the rail and check it against the amber glint. |
| Humanoid proportions | Quaternius [Universal Base Characters](https://quaternius.com/packs/universalbasecharacters), CC0 | Compare the free base mesh with our existing joints before changing the rig. |
| Weapon silhouette | Quaternius [Sci-Fi Gun Pack](https://quaternius.com/packs/scifigun.html), CC0 | Check screen coverage quickly with a simple model. |
| Detailed pistol | Andrei Milin's [Sci-Fi Pistol](https://sketchfab.com/3d-models/sci-fi-pistol-fab28aeb14894752b49149ef00926aff), CC Attribution | Check the rear view, moving parts and exact license before importing. Budget for rigging and credit the artist, source, license and modifications if used. |

For each import, record the source URL, author, version or download date, license and credit requirements alongside the asset. Keep third-party terms distinct from Halfstep's own [license](../LICENSE).
