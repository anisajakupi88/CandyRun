# 🍬 Candy Run – Sweet Adventure

A 3D endless runner made in **Unity 6.7 LTS** with the **Universal Render Pipeline (URP)**, built for the **web (WebGL)**.
A girl runs automatically through a candy world on a three-lane track. Switch lanes, jump over chocolate walls, dodge rolling gumballs and collect as many candies as you can.

This is a **Computer Graphics course project**. Its goal is to show the main graphics topics of the course (transformations, modeling, textures, our own shaders, lighting and rendering, and animation) inside one playable game.

**Team:** _add names here_  
**Course:** _add course name_ · **Professor:** _add name_  
**Play online:** _add itch.io / GitHub Pages link if uploaded_

---

## Contents

1. [How to play](#how-to-play)
2. [How to run the project](#how-to-run-the-project)
3. [Features](#features)
4. [Required topics](#required-topics)
5. [Technical details](#technical-details)
6. [WebGL and performance](#webgl-and-performance)
7. [Project structure](#project-structure)
8. [Problems we solved](#problems-we-solved)
9. [Credits](#credits)

---

## How to play

| Key / input | Action |
|---|---|
| **A** / **Left Arrow** | Move one lane left |
| **D** / **Right Arrow** | Move one lane right |
| **Space** | Jump |
| **Esc** or **P** | Pause / resume (P also works in fullscreen, where the browser uses Esc to leave fullscreen) |
| **C** | Switch the camera between perspective and orthographic |
| **Left mouse click** | Click a rolling gumball to pop it |

**Scoring:** a normal candy gives **+10**, a glowing hologram bonus candy gives **+50**. Hitting a chocolate wall or a gumball ends the run. The best score is saved between sessions.

---

## How to run the project

### Requirements
- **Unity 6.7 LTS** (6000.7.0f1) with **Web Build Support** installed (Unity Hub → Installs → gear icon → Add modules)
- Blender (only to open the source model in `SourceArt/`)

### Open in the editor
1. Clone the repository.
2. In Unity Hub: **Add → Add project from disk** and select the project folder. The first import takes a few minutes.
3. Make sure the platform is **Web**: **File → Build Profiles → Web → Switch Profile**. The active platform is stored per computer, so this may be needed after cloning.
4. Open `Assets/_Project/Scenes/Game.unity` and press **Play**.

### Build for the browser
1. **File → Build Profiles → Web**. Leave **Development Build** unticked, and make sure the scene list contains **Game**.
2. Click **Build And Run** and choose a folder **outside** `Assets` (for example `Builds/WebFinal`).
3. Unity starts a local server and opens the game in the browser. Click the game once so it receives keyboard input.

> Don't open `index.html` by double-clicking it. Browsers block local files. Use **Build And Run** or upload the build to a web host (itch.io, GitHub Pages). The build uses **Gzip with decompression fallback**, so it works on any host.

---

## Features

- **Start menu**, **instructions**, **score display**, **pause menu**, **game over** screen with **best score**, **restart**, **main menu** and **quit** (Quit is hidden in the browser, because a web page can't close its own tab).
- **Endless procedural track** that is generated in code and recycled while running.
- **Candies** that spin, bob and pop with a keyframe animation and a sprinkle particle burst.
- **Candy arcs** over walls, placed with our own **Bézier curve** code.
- **Chocolate walls** (jump over them) and **rolling gumballs** driven by real physics (pop them with the mouse).
- **Hologram bonus candies** using our own Fresnel shader, with their own point light.
- **Animated character** (rigged, with a Blend Tree for lane changes, a jump and a fall animation).
- **Candy-land world:** pastel marshmallow border, chocolate trees, candy canes, macarons, cupcakes, lollipops, a flowing **chocolate river** and drifting **cotton-candy clouds**.
- **Music and sound effects**, a pastel **skybox**, **fog**, real-time **shadows**, **reflections** and **post-processing**.
- **Perspective / orthographic camera switch** with a smooth transition.

---

## Required topics

| Topic | What we did | Where |
|---|---|---|
| **Parent-child hierarchy** | `Player` (physics) → `Visual` → `Girl` (mesh and Animator). Spot light and reflection probe are children of the player. Track chunks are children of `TrackManager`; spawned content and decoration are children of each chunk. Scenery props are built from child shapes under an empty root. | Game scene, prefabs |
| **Move / rotate / scale with deltaTime** | Rigidbody velocity integrated every physics step; camera smoothing with `1 − e^(−k·Δt)`; candy spin angle = speed × deltaTime; clouds drift with speed × deltaTime; random scale of scenery. | `PlayerController`, `CameraFollow`, `Candy`, `CloudDrift`, `ChunkDecor` |
| **Quaternion rotation** | Candies spin by multiplying a small `Quaternion.AngleAxis` rotation onto their rotation every frame. The Blend Tree blends bone rotations with quaternion interpolation. | `Candy.cs`, `GirlAnimator` |
| **Perspective / orthographic switch** | Key **C** blends between `Matrix4x4.Perspective` and `Matrix4x4.Ortho` with SmoothStep easing. | `CameraModeSwitch.cs` |
| **Model-View-Projection** | Written out in both vertex shaders (`TransformObjectToWorld`, then `TransformWorldToHClip`). Only the projection changes with key C. `ScreenPointToRay` runs the chain backwards for mouse picking. | Both shaders, `CameraModeSwitch`, `MouseClicker` |
| **Blender model, UV-unwrapped** | Wrapped candy (UV sphere and two cones), transforms applied, Smart UV Project with island margin, exported as FBX. The `.blend` file is kept in `SourceArt/`. | `SourceArt/candy.blend`, `Models/candy.fbx` |
| **Procedural mesh in C#** | Track chunk built from vertices, triangles (clockwise winding), normals, UVs, tangents and bounds. The same mesh is used for the MeshCollider. | `TrackChunk.cs` |
| **Own Bézier curve** | Cubic Bézier point and tangent functions written by hand, used to place candy arcs that match the jump. | `Bezier.cs`, `CandyArc.cs` |
| **PBR maps (albedo, normal, metallic-smoothness)** | Foil wrapper with albedo, normal map and a metallic-smoothness map packed from metallic + roughness by our own editor tool. Glossy candy body. | `CandyWrapperMat`, `Editor/MetallicSmoothnessPacker.cs` |
| **Tiling / offset** | Track texture set with `SetTextureScale` / `SetTextureOffset`; foil tiled 2 × 2; river offset animated. | `ProceduralTrackTexture`, `ChocolateRiver`, `CandyWrapperMat` |
| **Animated UVs** | Hologram scanlines scroll on the GPU with `_Time`; the chocolate river texture offset changes every frame in C#. | `FresnelHologram.shader`, `ChocolateRiver.cs` |
| **Procedural texture** | Striped track texture and wavy chocolate river texture generated pixel by pixel in C#, both tiling seamlessly. | `ProceduralTrackTexture.cs`, `ChocolateRiver.cs` |
| **Skybox** | Procedural skybox with a pastel blue sky; also used for ambient light and reflections. | `CandySky` material |
| **Filtering / mipmaps** | Mipmaps generated, trilinear and anisotropic filtering, compared with Point filtering and no anisotropy. | `ProceduralTrackTexture.cs` |
| **Shader 1: Blinn-Phong + normal mapping** | Own HLSL shader: ambient (spherical harmonics / light probes) + Lambert diffuse + Blinn-Phong specular for every light, tangent-space normal mapping, shadows, additional lights, SRP Batcher compatible. Used on the chocolate walls. | `BlinnPhongNormal.shader`, `ChocolateMat` |
| **Shader 2: Fresnel hologram (transparent, emissive)** | Own HLSL shader: Fresnel rim, additive transparent blending, ZWrite off, HDR emissive color, flicker, scrolling scanlines, no shadows. Used on the bonus candy. | `FresnelHologram.shader`, `HoloCandy` |
| **Directional, point and spot lights** | Sun (real-time), pink spot light following the player, cyan point light on the bonus candy. | Game scene, `HoloCandy` prefab |
| **Real-time shadows** | Shadow maps for the sun (2 cascades) and the spot light; point lights without shadows for performance. | URP asset, lights |
| **Baked lighting / Light Probes** | Static candy arch lit by a baked lamp (lightmap); a light probe group passes the baked light on to the moving player. | `StartArch`, `StartProbes` |
| **Reflection Probe** | Real-time, 64 px, time-sliced, box-projected probe that follows the player. | `PlayerReflections` |
| **Linear color** | Color Space set to Linear; data textures (normal, metallic, roughness) imported without sRGB. | Player Settings, texture imports |
| **Post-processing** | Bloom, tonemapping, color adjustments and vignette. | `Global Volume` |
| **Physics.Raycast mouse interaction** | Click a gumball to pop it: `ScreenPointToRay`, a layer mask without the player, trigger colliders ignored. | `MouseClicker.cs` |
| **Culling and WebGL performance** | Frustum culling with correct bounds, far plane 200 m with fog, per-layer cull distance for decoration, pooling, shared materials, Gzip, code stripping, FPS counter. | `LayerCulling.cs`, `FPSCounter.cs`, project settings |
| **Rigged character + Animator Blend Tree** | Humanoid character from Mixamo. 1D Blend Tree on `Side` (left strafe / run / right strafe), plus Jump and Die states. Root motion is ignored, because physics moves the player. | `GirlAnimator`, `PlayerAnimation.cs`, `IgnoreRootMotion.cs` |
| **Keyframe animation with easing** | Candy pop: an `AnimationCurve` with keyframes and flat (ease-in / ease-out) tangents, played by a coroutine. | `Candy.cs` |
| **Rigidbody physics** | Player jump `v = √(2gh)`, gravity, interpolation, frozen rotation; gumballs roll by friction. | `PlayerController.cs`, `Gumball.cs` |
| **Collision events** | `OnTriggerEnter` collects candies; `OnCollisionEnter` ends the run. Both filtered by tags. | `Candy.cs`, `PlayerCrash.cs` |
| **Particles** | Sprinkle burst when a candy is collected or a gumball is popped. | `CandyBurst` prefab |

---

## Technical details

### Transformations
**Model-View-Projection.** Every vertex goes through three matrices. The **model** matrix places the object in the world (position, rotation and scale, including its parents). The **view** matrix moves the world so the camera sits at the origin looking forward; it is the inverse of the camera's transform. The **projection** matrix turns the 3D view into clip space. In perspective, positions are divided by depth, so distant objects look smaller and parallel lines meet at a vanishing point. In orthographic projection, the view is a box and size doesn't depend on distance. The GPU then divides by w and maps the result to pixels.

In our shaders, `TransformObjectToWorld` is the model step and `TransformWorldToHClip` is view × projection. Pressing **C** only changes the projection matrix: the script builds both matrices and blends them number by number with SmoothStep easing, then hands control back to Unity's normal camera modes.

**Hierarchy.** A child's world transform is its parent's transform combined with its own local transform. The physics body (`Player`) and the visible model (`Girl`) are separate, so the model can be swapped or animated without touching the physics.

**Delta time.** Anything that moves per frame is multiplied by `Time.deltaTime`, so the speed is the same at any frame rate. The camera uses `1 − e^(−k·Δt)` for smoothing, because a fixed lerp factor would move faster at higher frame rates.

### Modeling
**Procedural track.** Each chunk is 7.5 m wide (three lanes of 2.5 m) and 50 m long. `TrackChunk` builds a grid of 4 × 21 = 84 vertices and 120 triangles. Triangles are listed **clockwise**, which Unity treats as the front side. Normals point up. U runs from 0 to 1 across the track, and V is the distance in meters divided by 5, so the texture repeats every 5 m and lines up exactly between chunks. Tangents are calculated for normal mapping, and bounds for culling. `TrackManager` keeps 5 chunks and moves the oldest one to the front when the player has passed it (object pooling).

**Bézier curve.** `B(t) = (1−t)³·P0 + 3(1−t)²t·P1 + 3(1−t)t²·P2 + t³·P3`. The four weights always add up to 1, so every point is a weighted average of the control points, and the curve stays inside them. The control points `(0,1,0)`, `(0,3.5,3)`, `(0,3.5,9)` and `(0,1,12)` give a peak of about 2.9 m and a length of 12 m, which matches the jump (2 m high, about 1.28 s at 10 m/s). `Tangent` is the derivative of the curve. Note: equal steps of t don't give exactly equal distances along the curve; arc-length parameterization would fix that but wasn't needed here.

**Blender candy.** A UV sphere (24 segments, 12 rings) stretched along X, with a cone on each side as the wrapper ends, joined, scaled to about 0.9 m and with all transforms applied. Unwrapped with Smart UV Project and a small island margin, so colors don't bleed between UV islands at lower mipmap levels. Two material slots: candy body and wrapper.

### Textures
**PBR.** The foil wrapper uses a CC0 texture set: albedo (tinted pink), normal map and a metallic-smoothness map. URP expects smoothness in the alpha channel of the metallic map, so our editor tool `MetallicSmoothnessPacker` combines the metallic map with the inverted roughness map (smoothness = 1 − roughness). Packing two maps into one texture saves a texture fetch and memory.

**sRGB and Linear.** Color textures are stored with gamma correction (sRGB). Normal, metallic and roughness maps hold data, so sRGB is turned off for them. The project uses Linear color space, so lighting is calculated on physically correct values.

**Procedural textures.** The track texture is computed pixel by pixel: diagonal stripes from `(x + y) mod 64`, lane lines at 1/3 and 2/3 of the width, and a border. The chocolate river texture comes from layered sine waves. Both patterns repeat a whole number of times, so they tile without seams.

**Mipmaps and filtering.** Mipmaps are smaller, pre-averaged copies of a texture. Far away, one screen pixel covers many texels, and without mipmaps the result flickers (aliasing). Point filtering looks blocky, bilinear blends 4 texels, trilinear also blends between two mipmap levels, and anisotropic filtering takes extra samples along the stretched direction, which keeps the long track sharp at low viewing angles.

**Animated UVs.** The hologram scanlines use `worldY × linesPerMeter − time × speed` as the texture coordinate, so they scroll upward on the GPU. The chocolate river changes its texture offset every frame in C#, based on `Time.time`, so all chunks have the same offset and the waves line up between chunks.

### Shading
**Blinn-Phong with normal mapping** (`BlinnPhongNormal.shader`)
- **Ambient:** `SampleSH(N)`, light from the sky and light probes.
- **Diffuse (Lambert):** `max(0, N·L)`. Surfaces facing the light are brighter.
- **Specular (Blinn-Phong):** half vector `H = normalize(L + V)` and `pow(max(0, N·H), shininess)`. Higher shininess gives a smaller, sharper highlight. Blinn-Phong uses the half vector instead of Phong's reflected vector, which is cheaper and behaves better at low angles.
- **Normal mapping:** the normal map holds tangent-space directions. The **TBN matrix** (tangent, bitangent, normal) rotates them into world space, and the lighting uses that normal. The chocolate-bar normal map was created from a grayscale height map with Unity's "Create from Grayscale".
- Also: a ShadowCaster pass (the walls cast shadows), main-light shadows, a loop over additional lights (point and spot, Forward+ compatible), DepthOnly and DepthNormals passes, and all material values in one CBUFFER for the SRP Batcher.

**Fresnel hologram** (`FresnelHologram.shader`)
- **Fresnel:** `pow(1 − saturate(N·V), power)`. 0 where the surface faces the camera, 1 at the silhouette, so the edges glow.
- **Transparency:** Transparent queue, `Blend SrcAlpha One` (additive: it only adds light), `ZWrite Off`.
- **Emissive:** HDR color above 1, which bloom turns into a glow. The shader doesn't use the scene lights.
- **Extras:** scrolling scanlines (animated UVs), a slight flicker, and no shadow pass, because a hologram is light.

### Rendering
- **Lights:** a directional sun (real-time, soft shadows), a pink spot light that follows the player (with shadows), and a cyan point light on each bonus candy (no shadows, because point-light shadows need six renders).
- **Shadow mapping:** the scene is rendered from the light's point of view storing only depth. A pixel is in shadow if something closer to the light covers it. Cascades split the sun's shadow map into ranges, so shadows near the camera are sharper.
- **Baked lighting and light probes:** the candy arch at the start line is static and lit by a baked lamp, stored in a lightmap, so it costs nothing at runtime. Moving objects can't use lightmaps, so a light probe group stores the baked light at points in space, and the player picks up the warm glow when running under the arch.
- **Reflection probe:** renders the surroundings into a small cube map that shiny surfaces sample. Real-time, 64 px, updated one face per frame (time slicing), box-projected.
- **Post-processing:** bloom (threshold 1), tonemapping, color adjustments and vignette.
- **Fog:** linear fog from 60 m to 180 m, which also hides chunks appearing far ahead.
- **Mouse picking:** `ScreenPointToRay` turns the mouse position into a ray (the inverse of view and projection), and `Physics.Raycast` finds the first gumball it hits.

### Animation and physics
- **Character:** a Mixamo humanoid. Humanoid retargeting lets the animations play on the character's skeleton.
- **Blend Tree:** a 1D Blend Tree driven by `Side` (the sideways velocity, −1 to 1) mixes left strafe, run and right strafe, so lane changes are smooth. `Grounded` switches to the jump animation, and the `Die` trigger plays the fall. Root motion is ignored (`Apply Root Motion` off and `IgnoreRootMotion`), because the Rigidbody moves the player.
- **Keyframe animation with easing:** collected candies grow and shrink along an `AnimationCurve` with flat tangents (ease in and ease out), played in a coroutine.
- **Physics:** the jump speed is `v = √(2gh)`, from setting kinetic energy equal to potential energy. Input events only set flags, and movement happens in `FixedUpdate`, so no key press is lost. Gumballs are pushed once when the player is near, and friction makes them roll.
- **Collisions:** candies are triggers (`OnTriggerEnter`), walls and gumballs are solid (`OnCollisionEnter`). Both check tags.
- **Particles:** a burst of 25 sprinkles with gravity and size over lifetime; it removes itself when finished.

### Game flow and sound
- `GameManager` is a small **state machine** (Menu, Playing, Paused, GameOver). One method decides which UI panels are visible, sets `Time.timeScale` (0 freezes physics, animation and everything that uses deltaTime) and enables or disables player input.
- **Restart** reloads the scene; a small PlayerPrefs flag skips the menu after a restart. The **best score** is saved with PlayerPrefs, which uses the browser's storage in WebGL.
- `AudioManager` uses three Audio Sources (music, effects, UI clicks). `AudioListener.pause` pauses the game audio in the pause menu, while UI clicks still play. Effects get a small random pitch so repeats don't sound robotic. Browsers only allow sound after a click, which the Play button provides.

---

## WebGL and performance

| Decision | Why |
|---|---|
| Object pooling of 5 track chunks; decoration created once per chunk | No creating and destroying objects during play, which avoids garbage-collection stutters (more noticeable on the mostly single-threaded web) |
| Frustum culling with correct mesh bounds | Objects outside the view are skipped automatically |
| Far clip plane 200 m + linear fog 60–180 m | Nothing beyond 200 m is drawn, and the fog hides the edge |
| Per-layer cull distance of 80 m for small decoration | Fewer draw calls with no visible difference |
| No occlusion culling | Unity's occlusion culling is baked for static scenes, but our world is generated and moving |
| Shared materials, SRP Batcher-compatible shaders | Many objects drawn efficiently |
| No colliders or shadows on small props; no point-light shadows | Less physics work and fewer shadow renders |
| Shadow distance 50 m, 2 cascades, MSAA 2x, SSAO off | Balance between quality and browser performance |
| Reflection probe 64 px, time-sliced; lightmap max 512 | Cheap but still visible |
| 1K textures, packed PBR maps, mono sound effects | Smaller download and less memory |
| Gzip + decompression fallback, data caching, code stripping | Smaller download that works on any host and loads faster the second time |

**Measured frame rate** (FPS counter in the top-right corner):

| Browser / computer | Before optimizations | After optimizations |
|---|---|---|
| _fill in_ | _ FPS | _ FPS |

---

## Project structure

```
Assets/_Project/
├── Audio/          music and sound effects
├── Input/          CandyControls.inputactions
├── Materials/      track, candy, chocolate, hologram, sky, scenery materials
├── Models/         candy.fbx, Girl/ (character and animations)
├── Prefabs/        TrackChunk, candies, HoloCandy, ChocolateWall, Gumball, CandyArc,
│                   CandyBurst, Marshmallow, scenery props, CottonCloud
├── Scenes/         Game.unity
├── Scripts/        all C# scripts (see below)
│   └── Editor/     MetallicSmoothnessPacker.cs (editor-only tool)
├── Shaders/        BlinnPhongNormal.shader, FresnelHologram.shader
└── Textures/       foil PBR maps, chocolate height map, scanlines
SourceArt/          candy.blend (original Blender file)
DEVLOG.txt          development log
```

| Script | Purpose |
|---|---|
| `PlayerController` | Running, lane changes, jump, ground check |
| `CameraFollow` | Smooth follow camera |
| `CameraModeSwitch` | Perspective / orthographic switch with matrix blending |
| `TrackChunk` | Procedural track mesh |
| `TrackManager` | Endless track with pooled chunks |
| `ChunkContent` | Random, fair placement of candies and obstacles |
| `ChunkDecor` | Marshmallows, scenery and clouds per chunk |
| `Bezier`, `CandyArc` | Own Bézier curve, candy arcs |
| `Candy` | Spin, bob, collect, pop animation |
| `ScoreManager` | Score, HUD, best score |
| `PlayerCrash` | Obstacle collision, game over |
| `Gumball` | Rolling obstacle |
| `MouseClicker` | Mouse raycast to pop gumballs |
| `PlayerAnimation`, `IgnoreRootMotion` | Animator parameters, no root motion |
| `ProceduralTrackTexture`, `ChocolateRiver` | Procedural textures, tiling, animated UVs |
| `CloudDrift` | Drifting clouds |
| `GameManager` | Menus, pause, game over, restart, quit |
| `AudioManager` | Music and sound effects |
| `LayerCulling`, `FPSCounter` | Culling distances, performance measurement |
| `MetallicSmoothnessPacker` | Editor tool that packs PBR maps |

---

## Problems we solved

| Problem | Cause and fix |
|---|---|
| Player fell through the new track | The procedural mesh wasn't being generated; fixed the script file and component setup |
| Only one wall got the new material | The material was set on a scene copy, not on the prefab. Changes for all copies go on the prefab |
| Blender candy invisible in Unity | Its scale was 0 on two axes; reset to 1 |
| Platform reset to Windows on the second computer | The active platform is stored per computer, not in the repository; switched back to Web |
| Low image quality | Game view zoom and the Mobile quality level for Web; set zoom to 1 and PC quality for Web |
| Jump played the death animation | All Mixamo clips are named "mixamo.com", so Jump and Die were swapped; assigned the clips from the expanded files |
| Character slid and ran away from the camera | Root motion from non-in-place clips was applied; turned off Apply Root Motion and added `IgnoreRootMotion` |
| Chocolate river looked purple | A very glossy surface reflecting a purple sky at a low angle (Fresnel); lowered smoothness and changed the sky |

---

## Credits

| Asset | Source | License |
|---|---|---|
| Character and animations | [Mixamo](https://www.mixamo.com) (Adobe) | Free, royalty-free |
| Foil wrapper textures | [TextureCan – Metal 0005](https://texturecan.com/details/25) | CC0 |
| Sound effects and music | _fill in source_ | _fill in license_ |
| Candy model, scenery props, shaders, procedural textures, scripts | Made for this project | — |

Made with Unity 6.7 LTS, Blender and GitHub.
