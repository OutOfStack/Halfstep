# Halfstep art and assets

[Feature roadmap](roadmap.md) · [Gameplay view](duelist.png) · [Concept art](halfstep-concept.png)

## Freight lift

The [Redrock Station prefab](../Assets/Canyon/Station.prefab) adds turning wind pumps, hoist lights, windblown pennants, drifting dust and a separate portrait camera. The [portrait profile](../Assets/Canyon/Portrait.asset) softens the background from 3.15 to 4.5 meters during introductions and rival victories. Keep the camera and title together under **Face-off**. The combat camera stays on the player's eye.

The [station source](../Art/Redrock.blend) contains the fixed steelwork and a rotor reused on both towers. Export both meshes with their origins intact. The prefab sets each rotor's position and scale. The [red pennant](../Assets/Canyon/Pennant.png) is original Halfstep artwork. Its transparent edge defines the worn hem. The poles and wind pumps reuse the lift materials credited below.

The [daylight arena](duelist.png) is playable in [SampleScene](../Assets/Scenes/SampleScene.unity). The horizon sits below the rival's head so the mask reads against open sky.

In Unity, **Freight lift → Canyon** contains the curved **Horizon**, the nearer **Badlands** cliffs and the **Headframe** towers, cables and rails. The [headframe source](../Art/Headframe.blend) exports to [Headframe.fbx](../Assets/Canyon/Headframe.fbx). Keep the material order and bind Rivet to Brass. The new frame carries the original three amber **Signal** lights.

[BountyLift](../Assets/Canyon/BountyLift.cs) lives on **Halfstep** in SampleScene. Its Inspector holds the district meshes, materials, shader and four sounds. The scenery moves around the fixed fighting plane. Returning to the standalone loadout restores the original lights and horizon and stops all three lift audio sources.

**Shaft pass.** Four steel bays pass behind the lift. The grilles, service panels, conduits and collars reuse the deck and signal meshes. A point light travels with the lit grille on each floor. Sunlight and fill fade with the position of the shaft in either direction. The shaft and its lights are inactive during combat.

**Verification.** Compare a full ride with a skip halfway through. Run [check-bounty.cs](../tools/check-bounty.cs) from a fresh muted loadout to check the light returns on arrival, including the summit ride and replay. The first Windows Editor pass completed 24 simulated rounds, passed [check-showcase.cs](../tools/check-showcase.cs) and all 173 EditMode tests. An uncaptured 3.31-second ride sample at 1355 × 538 averaged 9.2 ms per Editor frame. That sample measures update cadence only. Pause and resume worked after arrival. Verify display pacing on hardware and inspect the new lighting on the MacBook before release.

The low **Directional Light** casts diagonal shadows across the lift. The lights under **Freight lift → Lift lighting** fill in the character and gun. Tune ACES, bloom and color in the [scene profile](../Assets/Settings/SampleSceneProfile.asset). Keep dust low over the deck so it clears the rival's visor and muzzle. The shot glint projects along the sightline to the muzzle, in front of the player's gun. Check it with each weapon raised and the two fighters at opposite ends of their movement range.

### Daylight ledges

[Rims.blend](../Art/Rims.blend) packs twelve overlapping boulders and eight shrubs into [one mesh](../Assets/Canyon/Rims.fbx) with two material slots. Keep the origin at the station center. At 43,008 triangles, the FBX and four PNGs total 6.77 MiB before Unity import. The Blender source adds another 15.28 MiB to the checkout. The aiming lane stays open. The ledges move with Badlands and disappear behind the shaft before Nightfall. Moving them with the faster industrial buildings exposed their undersides.

Both Poly Haven imports are the 1K FBX editions with diffuse and OpenGL normal maps downloaded 2026-12-29. [CC0 1.0](https://polyhaven.com/license) permits commercial use without attribution. No paid assets were used.

- **Sunstone** uses [Namaqualand Boulder 03](https://polyhaven.com/a/namaqualand_boulder_03), photographed by Dario Barresi and modeled by Jenelle van Heerden. The reduced closed rock held up better from below than [Rock Face 02](https://polyhaven.com/a/rock_face_02).
- **Dry brush** uses [Wild Rooibos Bush](https://polyhaven.com/a/wild_rooibos_bush), modeled by James Ray Cock and photographed by Jenelle van Heerden. Keep variants C, D and E rooted below the surface. The two-sided cutout uses 0.35 alpha clipping and mipmap coverage preservation to retain distant leaves.

### Nightfall Mine and the Foundry

The [winding house](../Art/Mineworks.blend) and [copper works](../Art/Foundry.blend) are original Blender models. Each exports as a single mesh with its origin at the deck center. Export FBX with -Z forward, Y up, Apply Transform and FBX Units Scale. Preserve the four slots in order. Channel, Oxide and Brass cover the three metal surfaces. The fourth slot takes the amber window material in the mine and [Smelting](../Assets/Canyon/Smelting.shader) in the foundry. The stream and catch pot use a UV vertical offset of 12 to separate flowing metal from fixed vents. The light, sparks and smoke follow the pot behind the left rail. Keep the space behind the rival clear for the gun and glint.

The mine contains 13,920 triangles and the foundry 22,602. We compared the bare rail, lamps on the outer posts and two inward-facing fixtures during the descent and on arrival. The outer posts hid the bulbs behind the hoist. The short inner stands keep their light below the countdown and illuminate the shield arm. Both use [Rail lantern](../Assets/Canyon/Rail%20lantern.fbx), adapted from Mateusz Sadek's [Industrial Pipe Lamp](https://polyhaven.com/a/industrial_pipe_lamp), Poly Haven 1K FBX downloaded 2026-12-29. [CC0 1.0](https://polyhaven.com/license), no attribution required. We combined the original parts, reduced each lamp from 8,626 to 1,896 triangles and reused steel and amber instead of importing another texture set.

The four 48 kHz stereo WAVs in [Assets/Canyon](../Assets/Canyon) are original effects generated with OpenAI Sound. Canyon Wind and Smelter crossfade across their loop seams. Cable Drum runs under each trip and ducks before the stop. Lift Brake replaces it on arrival, including skips. The four source WAVs total 4.83 MiB. Keep the Game view muted during automation. The accelerated harness also mutes the duel source so it never queues the lift tracks.

Preparation, integration and review took about 18 minutes with parallel Blender work. On Windows the updated ride averaged 9.3 ms over 355 frames at 1355 × 538, close to the earlier 9.2 ms sample. This short Editor comparison cannot establish GPU cost. Muted checks covered the wind and drum levels, all four stops, skip, pause, replay, scene lighting reset and 24 simulated rounds. Review the combined mix on speakers or headphones and check Metal rendering on the MacBook.

### Playable assets

1. **Lift — playable.** Warm sunlight from the left, cool skylight and reflected ground light illuminate the steel deck. The 3D cliffs shift against the distant mesas as the player strafes.
2. **Rival — playable.** Compare the [gameplay view](duelist.png) with the [concept art](halfstep-concept.png). The rival starts in a wide stance with the off hand raised, then steps into the original fighting stance before the countdown ends. The [duelist prefab](../Assets/Duelist.prefab) keeps all 13 body hit zones and the original muzzle and eye anchors.
3. **Pistol and hands — playable.** The first-person pistol has a cycling slide, gloved hand and armored forearm. The front sight lights up at commitment. The pistol moves right to clear the shield. Both fighters grip the stim injector in their left hand. The player presses it to the gun-arm cuff. The rival draws it from the belt, presses it to the chest and returns the empty injector. The dose drains on contact while healing follows the full one-second action.

In a short muted Editor check at 1355×538, the original scene averaged 118 FPS and the new lift averaged 117 FPS over three seconds each. The countdown ran from three lights to zero. The rival was visible at both movement limits in 16:9 camera renders. Next, watch a new player at normal speed. Can they tell when the round starts, when the rival commits to a shot and what the shield covers?

### The Last Shift

The [pit hand](../Assets/Canyon/ShiftHand.cs) is an original runtime mesh with a wrist restraint, tendons and five hooked nails. Two blend keys curl the fingers around the first lamp in the signal array, the last to go dark. It uses the existing oxide material with three surface tints. The mesh and one shadowed inspection light are created on the first descent and reused on retries. The [scene](../Assets/Duel.Shift.cs) keeps the machinery and pennants still while the lift is stalled. The moving light, dimmed shaft and Jack's warning carry the scene without a dialogue prompt.

The wind and hoist cut out at the brake. A synthesized metal strain uses its own noise source to leave bot randomness alone. The Windows Editor review used muted captures of both outcomes. Check the mix with headphones and compare the last lamp against the unlit grilles on Metal. No third-party assets were added for this encounter.

## Hit reactions

The rival's mask snaps back, the jacket twists, each arm recoils independently and the struck knee buckles. First-person hits move the hands while the camera stays steady. [DuelEffects](../Assets/DuelEffects.cs) pools muzzle lights, smoke, directional sparks and cyan shield ripples. Each gun has its own recoil and return. The slide moves ahead of the wrist as the gun settles.

The final hit drops the player's hands or brings the rival to the floor. A surviving rival gets a close-up after the fall. A winning player keeps the first-person view for a weapon flourish. The result appears immediately and the round log follows the fall. Click at any time to continue.

Tune **Flinch Time** and **Fall Time** on the duelist prefab. Run [check-reactions.cs](../tools/check-reactions.cs) in muted Play mode to check recovery, aim and hit zones. At normal speed, watch whether a flinch can be mistaken for a dodge or an interrupted shot.

## Closing the gap with the concept

Check the new equipment at normal speed. Can players distinguish a feint from a committed shot, track the rival through recoil and see when the shield is ready? Watch for clipping during rapid transitions between firing, guarding and healing.

### Character workflow

These steps support the [visual overhaul](roadmap.md#visual-overhaul).

1. Make front, side, back and three-quarter reference views of the same gunslinger. Check proportions, shoulder asymmetry, the tilt of the mask and where the coat and trousers fold under tension.
2. Compare one higher-detail character against the current Blender model. Try a reference-based mesh from Meshy, Tripo or Hunyuan3D if approved. Alternatives include combining artist-made clothing with our mechanical parts or commissioning a character sculpt. Check licensing, cost and whether source art may be uploaded before choosing a service. No new tools or services are required for the current pass.
3. Sculpt folds, overlapping leather, functional joints and chipped armor. Retopologize, unwrap and bake the high-poly details. Give leather, cloth, ivory paint and exposed metal distinct roughness and wear. Compare the result under identical lighting at six meters and up close.
4. Try a skinned rig with believable weight shifts and secondary cloth motion. Verify the eye, muzzle, shield and body zones against the existing combat poses before replacing the joint-mounted model.

## Asset sources and export instructions

Start with free materials and modular props. Spend custom modeling time on the faceplate, scarf and first-person weapon, where the design is most visible.

### Canyon assets

[Assets/Canyon](../Assets/Canyon) contains the Blender meshes for the cliffs and hoist structure. The distant mesas, sky and moon share a curved panorama designed for the duel's aiming range. Recheck the edges if the camera gains free rotation. The panorama (`Redrock.png`) and rock texture (`Sandstone.png`) were generated for Halfstep using OpenAI image generation. The [concept](halfstep-concept.png) guided the panorama. The steelwork reuses the lift materials below.

### Imported lift textures

These [Poly Haven assets are CC0](https://polyhaven.com/license) and require no attribution. The imported versions are the 1K JPG diffuse and OpenGL normal maps downloaded on 2026-12-22. The filenames in [Assets/Lift](../Assets/Lift) use the source IDs and the suffix `_nor_gl` for normal maps.

| Material | Artist | Use |
| --- | --- | --- |
| [Metal Plate 02](https://polyhaven.com/a/metal_plate_02) | Rob Tuytel | Center floor and structural steel |
| [Metal Plate](https://polyhaven.com/a/metal_plate) | Rob Tuytel | Side tread plates |
| [Rusty Metal 03](https://polyhaven.com/a/rusty_metal_03) | Amal Kumar | Worn rails and painted details |

### Fighter assets

[The Warden](../Assets/Fighter/Warden.prefab) uses the duelist rig and four replacement shells. His copper armor, visor cage and marshal badges are original Halfstep meshes. Run [Warden.py](../Art/Warden.py) in Blender from the repository root to export [Warden.blend](../Art/Warden.blend) and bake its color and normal maps. Keep the Steel, Leather, Glass and Light slots. The three 16:9 board posters in [Assets/Loadout](../Assets/Loadout) are Unity renders of the actual rivals under their respective station lights.

[Sable](../Assets/Fighter/Sable.prefab) inherits the duelist rig and changes only the Optics, Jacket, GunArm and GuardArm shells. The brim adds no hit zone. Run [sable.py](../Art/sable.py) in Blender from the repository root to bake and export [Sable.blend](../Art/Sable.blend) to [Assets/Fighter](../Assets/Fighter). Keep the 4096² color atlas, 2048² normal map and Cloth, Leather, Glass, Steel and Light materials together.

Rust Jack's [Deadeye mask](../Art/Deadeye.blend) replaces the original Optics shell mesh in the duelist prefab. Export the single mesh in joint-local coordinates using the settings below. Sort faces by material before export so Unity imports Blackened, Porcelain, Nickel, Bronze, Lens and Spark in that order. The [iris shader](../Assets/Fighter/Deadeye.shader) needs the convex glass mapped to a centered UV disk. Spark covers the two small glints. Swapping them makes the entire window white. Run [check-showcase](../tools/check-showcase.cs) with Jack selected after reimporting.

The [Duster source](../Art/Duster.blend) owns the jacket, rolled collar, scarf, sleeves and ivory shoulder plate. The [Duster FBX](../Assets/Fighter/Duster.fbx) supplies `Jacket`, `GunArm` and `GuardArm` to the corresponding shell objects. Keep the original joint pivots. Bake the three posed meshes together to capture contact shadows, then clear transforms on an export copy. Keep the 4096² color map and 2048² tangent normal map together. The Duster materials share these maps. Welt and Oxblood use Hide, and Bronze uses Nickel.

The gloves and jacket use [Brown Leather](https://polyhaven.com/a/brown_leather) for fine grain. The kerchief and trousers use [Book Pattern](https://polyhaven.com/a/book_pattern) for cotton weave. Both are Rob Tuytel's 1K OpenGL normal maps from Poly Haven, downloaded 2026-12-24, [CC0 1.0](https://polyhaven.com/license), no attribution required. The files are `Leather Grain.jpg` and `Cotton Weave.jpg` in [Assets/Fighter](../Assets/Fighter). Import as repeating normal maps and use the URP Lit detail normal slot.

Edit the [Blender source](../Art/Gunslinger.blend) for the rival, including the sidearm. The file contains the posed meshes, procedural materials, lights and a portrait camera. Unity uses [Gunslinger.fbx](../Assets/Fighter/Gunslinger.fbx) and two Cycles bakes in [Assets/Fighter](../Assets/Fighter), a 4096² color atlas and a 2048² tangent-space normal map. The close-up uses a separate inspection angle. The gameplay capture shows the rival at six meters.

For re-export, work on a copy. Leave out the linked copies `Right Boot` and `Right Shin`. Clear location, rotation and scale on the 12 unique mesh objects to restore joint-local coordinates. Keep mesh and material names intact. Export those objects as FBX with -Z forward, Y up, Apply Transform and FBX Units Scale. Unity places each part on its existing joint. Keep the source, FBX and TGA files in Git LFS.

The mechanical fingers are part of `Vambrace`. Its base mesh is a fist. Keep `Relaxed` and `HalfCurl` in that order, set both weights to zero for export and leave Apply Modifiers off. The rival and first-person glove share the same grip timing. Check that the panels clear the knuckles as the shield opens and the rival's hand relaxes when shields are disabled.

### Rust Jack countdown

The opening camera starts far enough back to show the gun. Keep the gun and mask sharp inside the cinematic bars. The portrait volume starts blurring the background at 3.15 m. The head turn and iris use the existing countdown. Skipping clears the aperture override, and the gun arm settles into the shared stance before firing is possible.

At 1280×720 the higher scarf, lapels and amber eye remained visible across the deck. The brazed split and thumb folds read mostly in close-up. Comparing Poly Haven grain strengths of 0.37 and 1.3 under the same light showed the stronger normal map competing with the jacket stitching. Keep the reshaped Blender silhouette and use 0.8 on Duster Hide. The scarf retains its original weave.

Deadeye lost 1,700 triangles, the gun glove gained 1,440 and the jacket kept its topology. The three FBXs grew by about 40 KiB in total. The iris reuses the existing lens slot and adds no texture or light. Preparation and review took roughly 12 minutes using the existing Blender sources and texture maps.

The muted Windows Editor check covered the countdown, draw, block, sidestep and round finish. At 1355×538 the opening averaged 9.61 ms across 197 frames and the duel averaged 9.41 ms across 219 frames. These are short whole-frame samples. They don't isolate the GPU cost of the new shader. Recheck it under Metal on the MacBook.

### Graphics presets

The [loadout button](../Assets/Loadout/GraphicsMenu.cs) cycles the local `Halfstep.Graphics` preference. Both the portrait and aiming cameras change together. Start with Balanced. Compare High and Ray GI on the same shot to isolate the change in indirect lighting.

| Preset | 3D render scale | Main shadow map | Light scattering | Indirect light |
| --- | ---: | ---: | --- | --- |
| Fast | 80% | 1024 | Off | District ambient colors |
| Balanced | 100% | 2048 | Off | District ambient colors |
| High | 125% | 4096 | On | District ambient colors |
| Ray GI | 125% | 4096 | On | Surface Cache GI |

The last option requires inline ray tracing support. An unavailable or invalid saved preset falls back to Balanced. Keep [PC_Renderer](../Assets/Settings/PC_Renderer.asset) at index 0 and [PC_RayGI](../Assets/Settings/PC_RayGI.asset) at index 1 in [PC_RPAsset](../Assets/Settings/PC_RPAsset.asset). Mirror future ambient occlusion changes in both. The settings menu changes a runtime copy of the pipeline asset. The UI renders at native resolution.

[Unity's Surface Cache GI](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/surface-cache-gi-introduction) traces diffuse bounce light. It requires raw mesh buffers and static batching off. Keep the 56 m volume and three cascades in the [scene profile](../Assets/Settings/SampleSceneProfile.asset). With two cascades at 22 m the back of the canyon went black. Dense leaves and moving lights remain useful stress cases. Watch for flicker on the transition from the portrait to the duel.

All presets use a 128 px box-projected reflection probe. It updates one face at a time on startup, at each stop and on return to the standalone arena. Its near clip excludes the fighters at the ends of the deck. [Lift Dust](../Assets/Canyon/LiftDust.shader) samples the main light's shadow map at ten points up to the nearest opaque surface, with reduced density in the aiming lane. A density of 0.055 washed out the machinery on the sunlit side. We kept 0.025.

**Windows Editor measurements.** The RTX 5080 selected Unity's hardware backend. At 1355 × 538 the four warmed stationary views averaged 9.09–9.16 ms per frame over 1.5 s each. A first cold GI experiment averaged 26.05 ms over 1.2 s. A Ray GI ride averaged 9.1 ms over 363 frames. The small Editor window and frame pacing limit these comparisons. Check a cold standalone launch at target resolution before making performance claims. [check-graphics](../tools/check-graphics.cs) covers the menu cycle, camera selection, label width, scale, shadow resolution and probe. [MacBook review](roadmap.md#macbook-visual-check) remains open.

### Second character and lift pass

Jack's [Duster](../Art/Duster.blend) gained deeper leather folds, a stitched strap with four cartridge loops, a buckle and an enameled shoulder badge. The new pieces reuse the existing maps and add 10,754 triangles and about 449 KiB to the FBX. Give these pieces separate UV space before rebaking the atlas. The loadout and bounty board share a fresh in-engine portrait. The hips lead the chest into a duck. The jacket takes the recoil before the scarf swings forward. [check-rivals](../tools/check-rivals.cs) verifies the cloth response and fixed combat anchors.

[Winches.blend](../Art/Winches.blend) contains the original paired cable drums, stanchions, chains and loose hardware. Export the fixed assembly at world zero to [Winches.fbx](../Assets/Canyon/Winches.fbx). Export one drum with its translation cleared on a copy to [Drum.fbx](../Assets/Canyon/Drum.fbx). Keep Channel, Plate, Brass and Oxide in order. The combined cost is 30,324 triangles and 726 KiB of FBX files. Both drums turn twice per stop and reverse on ascent. [check-bounty](../tools/check-bounty.cs) checks travel, settling, mine exhaust and skips. The additional models use our original meshes and existing licensed materials. No new texture source or external upload was needed.

### Motion and lighting review

The [fighter](../Assets/DuelFighter.cs) binds Jack's coat and Sable's poncho to the existing chest, belt and a moving scarf tip. This gives the hem and braid some give while turning, ducking or taking a hit. It uses three weighted bones, with no cloth simulation. The Warden's plated cuirass stays rigid. Keep the FBX bones in Chest, Belt, Scarf order with identity rest transforms. In Jack's export copy clear the rig, mesh transforms and jacket parent inverse together. Include the armature and disable Apply Modifiers. [Sable's exporter](../Art/sable.py) handles her rig.

The shared gun cuff adds 1,408 triangles and reuses the two 2048² maps after rebaking. The three updated character FBXs grew by about 379 KiB over the preceding mask pass. The revolver and shotgun roll back into the palm within the existing recoil interval. During a sidestep the lower boot stays planted through the overlapping lift arcs. This correction, the sleeve fit and the weight shift affect visible meshes only.

Compare the same draw at each stop with the [renderer](../Assets/Settings/PC_Renderer.asset) and [profile](../Assets/Settings/SampleSceneProfile.asset). We reduced the occlusion radius from 0.30 to 0.19 and increased strength from 0.40 to 0.52 for tighter contact around boots and armor seams. Contrast moved from −9 to −6 and saturation from −13 to −9. Keep the district sky, bounce and ground colors, localized dust, furnace steam and embers. A brighter ambient fill with linear fog from 7 to 72 m faded the panorama. Half-resolution opaque screen-space reflections after opaques washed out the daylight silhouette. Neither trial ships.

The [Unity 7 renderer comparison](https://docs.unity3d.com/7000.0/Documentation/Manual/render-pipelines-feature-comparison.html) rules out built-in ray-traced reflections and shadows in URP. Those effects still use probes and shadow maps in the Ray GI preset. [Impact lighting](../Assets/DuelEffects.cs) uses one reusable, unshadowed point light for a brief amber armor flash or blue shield reflection. The weapon bar reads the local recovery or reload timer, including Quick Hands. It changes no firing or network timing.

The full-body trial added joint weights to 11 more pieces covering 86,593 vertices. In matching crouch and draw views the knee plates bent with the leg and the change to the sleeves was slight. Keep the mechanical pieces rigid. [Check both rivals](../tools/check-rivals.cs) at 33 points through the stride. Originally both soles cleared the deck by 7 mm halfway through. At least one now reaches the deck within 1 mm at every sample.

**Windows Editor review, 2026-12-29.** Compared matching three-second openings, draw and guard views and reviewed a 24-second scripted sequence at 1280 × 720 covering all three rivals and guns. Checked the loadout, bounty board, private duel setup, combat and round log separately. With recording off at 1355 × 538 the lift averaged 9.3 ms over 357 frames, the opening 9.56 ms over 197 and the duel 9.56 ms over 215. These short Editor samples do not measure display latency or predict Metal performance.

All 173 EditMode tests passed. Muted Play mode covered a 24-round run, replay, restarts, pause, reactions, shields, stim, aim and reloads. Run [check-bot-aim](../tools/check-bot-aim.cs) in a fresh default loadout. Its standing-lock expectation assumes Jack. Recheck the [MacBook](roadmap.md#macbook-visual-check) on this revision and listen to the combined mix before release.

### Pistol and equipment

The [Sidewinder source](../Art/Sidewinder.blend) contains the original combined frame and glove, a separate slide, and the shield, injector and dose. The two fighters share the shield and injector models. The green [serum](../Assets/Sidewinder/Serum.mat) distinguishes healing from the amber firing cue. In pistol matches the rival carries the sidearm from the gunslinger file.

All three first-person guns share [RightGlove](../Art/RightGlove.blend). Run [right_glove.py](../Art/right_glove.py) with Blender from the repository root to bake the two 2048² maps and export [RightGlove.fbx](../Assets/Sidewinder/RightGlove.fbx). The script uses the original Longspur gauntlet to separate the old glove from the pistol frame. Keep `BareFrame` and its glove child under the pistol's `Frame` toggle. The revolver and shotgun each use the same glove mesh on `Gauntlet`. Check [weapon switches and wrist motion](../tools/check-arms.cs) and [reloads](../tools/check-reload.cs) in muted Play mode.

For [Unity export](../Assets/Sidewinder), clear object transforms in a copy and keep the five mesh names. Export with the same FBX settings as the rival. The meshes share a 4096² color map and 2048² normal map. The `Signal` slot uses the same lit material as the countdown. Tune slide travel and guard clearance on the duelist prefab.

The forearm shield uses [FoldingGuard.fbx](../Assets/Sidewinder/FoldingGuard.fbx). To rebuild it, run [folding_guard.py](../Art/folding_guard.py) with Blender's Python from the repository root. It reads the original Guard in Sidewinder.blend, cuts nine panels and exports two shape keys in order, `Sides` and `Ends`. Keep that order and the existing material assignments. The `DuelFighter` component on the duelist prefab controls the forearm mount and the folded position in first person.

The first-person [left glove](../Art/LeftGlove.blend) closes as the wrist turns. The base mesh is a fist. Keep the shape keys in order, `Relaxed` then `HalfCurl`. The latter lets the fingertips arc around the palm when raising or lowering the shield. The cuff shares the pistol arm's textures.

To re-export, bake the color and normal maps for `Left leather` at 1024² with both weights at zero. In a copy, replace its material slots with `Left Glove`, join `Left cuff` and `Saddle and knuckle guards` into it and export the combined mesh as `LeftGlove` with the pistol's FBX settings. Leave Apply Modifiers off to preserve the shape keys.

The glove and folded panels share the left wrist. Rotate the glove child to adjust the grip independently of the shield. Adjust `foldedView` and `foldedScale` for the resting view. The shield returns to full size when raised. Check both views with [check-guard.cs](../tools/check-guard.cs).

### Loadout screen

The [Canvas prefab](../Assets/Loadout/Loadout.prefab) uses an original illustrated canyon and transparent 1440 × 820 Blender renders of the three weapons. When a model changes, render its gun parts without the hands, using a three-quarter side view and a transparent film. Replace the corresponding `Hero.png` in [Assets/Loadout](../Assets/Loadout) and keep its meta file.

Oswald Bold by Vernon Adams (2011–2012) comes from the TextMesh Pro Examples & Extras fonts in [Unity UI 7.0.0](https://docs.unity3d.com/Packages/com.unity.ugui@7.0/manual/index.html). Keep the copyright and [SIL Open Font License 1.1](../Assets/Loadout/Oswald-Bold%20-%20OFL.txt) with redistributed font copies. Oswald is a reserved font name.

### Longspur revolver

Both fighters use the [Longspur prefab](../Assets/Longspur/Longspur.prefab). Its round barrel, fluted cylinder, high spur hammer and curved walnut grip distinguish it from the pistol. The player's gauntlet and the rival's mechanical fingers fit the same frame. The Bore marker places the existing muzzle anchor at the barrel tip. Only the weapon moves under recoil. The camera and shot direction stay steady.

The [Blender source](../Art/Longspur.blend) contains five meshes with procedural materials. Keep the cylinder and hammer origins on their rotation axes. Export from a copy with object transforms cleared, using the pistol's FBX settings. The prefab positions the parts. Keep the mesh names and material order, the [FBX](../Assets/Longspur/Longspur.fbx), and the shared 2048² color and 1024² normal maps together.

### Rattler shotgun and reloads

The [Rattler source](../Art/Rattler.blend) uses the same export settings. Its [prefab](../Assets/Rattler/Rattler.prefab) places the twin barrels at the hinge and the paired shells at the breech. Keep the Barrels and Shells pivots when updating the [FBX](../Assets/Rattler/Rattler.fbx). Both guns reuse a second copy of their ammunition mesh for ejection. The left hand brings a fresh cylinder or pair of shells to the right hand.

[DuelAudio](../Assets/DuelAudio.cs) synthesizes all three reports, the release and seating clicks and the Quick Hands cue once at startup. The rival's glint sound stays the same across weapons. The models and sounds were authored for Halfstep.

### Candidates to try

| Need | Source | First check |
| --- | --- | --- |
| Lift fittings | Poly Haven's [Modular Electric Cables](https://polyhaven.com/a/modular_electric_cables) and [Power Box 01](https://polyhaven.com/a/power_box_01), CC0 | Pick a few pieces for the sides. Keep cables out of the aiming area. |
| Safety paint | ambientCG's [Painted Metal 009](https://ambientcg.com/view?id=PaintedMetal009), [CC0](https://docs.ambientcg.com/license/) | Try a narrow strip on the rail and check it against the amber glint. |
| Humanoid proportions | Quaternius [Universal Base Characters](https://quaternius.com/packs/universalbasecharacters), CC0 | Compare the free base mesh with our existing joints before changing the rig. |
| Weapon silhouette | Quaternius [Sci-Fi Gun Pack](https://quaternius.com/packs/scifigun.html), CC0 | Check screen coverage quickly with a simple model. |
| Detailed pistol | Andrei Milin's [Sci-Fi Pistol](https://sketchfab.com/3d-models/sci-fi-pistol-fab28aeb14894752b49149ef00926aff), CC Attribution | Check the rear view, moving parts and exact license before importing. Budget for rigging and credit the artist, source, license and modifications if used. |

For each import, record the source URL, author, version or download date, license and credit requirements alongside the asset. Keep third-party terms distinct from Halfstep's own [license](../LICENSE).
