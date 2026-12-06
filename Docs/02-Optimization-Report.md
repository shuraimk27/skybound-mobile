# Optimization Report — Skybound Mobile Release Candidate

**Goal:** reach a stable 60 FPS on a mid-range Android phone, with no frame-time spikes
during the effects that fire most often (coin pickup, landing, death), and keep the build
small enough for a quick install.

The rule followed throughout: **profile first, then change one thing at a time.** The overlay
in `PerfMonitor` (F1, or the pause menu toggle) shows FPS, average and worst frame time and
managed heap; the Unity Profiler gives the per-frame breakdown.

---

## What "before" means

The baseline is the Week 2 build (`skybound-platformer`, the previous repository). It worked,
but three decisions were made for a desktop prototype and did not survive a phone:

| # | Baseline behaviour in Week 2 | Why it hurts on a phone |
| --- | --- | --- |
| 1 | `SpriteFactory` created a **new texture per sprite**; every object had its own material | Each unique texture breaks batching → one draw call per visible sprite (~80–100 on screen), and each texture costs memory |
| 2 | Level collision was **one `BoxCollider2D` per platform piece** | Dozens of colliders for terrain, more contacts per step, more work in the physics broadphase |
| 3 | Per-frame allocations: HUD rebuilt strings in `OnGUI`, `GetComponent` calls inside `Update`, coins and particles used `Instantiate`/`Destroy` | Garbage every frame → GC spikes → visible stutter, worst on the cheapest devices |

---

## The three fixes

### Fix 1 — One atlas, one material

`Assets/Scripts/Util/SpriteAtlas.cs` paints every sprite the game uses into a single
512×512 `Texture2D` at startup (32 px cells, point filtered), then hands out `Sprite` objects
that all reference that one texture. One material, one texture → the SpriteRenderers batch.

Counted from the code: the game uses **27 distinct sprites** (5 tiles, 6 player frames,
4 enemy frames, 4 coin frames, 2 flag frames, 2 checkpoint states, 4 particle and prop sprites).
The Week 2 approach would have created 27 textures; this creates **1**.

Expected effect: world draw calls fall from "one per unique sprite" to a small constant
(the tilemap, the sprite batch and the particle batch — roughly 3), and texture memory drops
from 27 small allocations to one 1 MB RGBA texture.

### Fix 2 — One merged terrain collider

`TileLevelBuilder` paints the terrain into a `Tilemap` and adds a `TilemapCollider2D` with
**Collider Type = Grid**, then merges it with a `CompositeCollider2D` (Polygons, synchronous
generation). The whole level's ground is a handful of polygons instead of one box per tile.

Hollow Hill alone is a 116 × 16 map with roughly 1,400 solid cells; the merged collider
replaces what would be **over a thousand colliders** with a single composite shape.

### Fix 3 — Remove per-frame allocations

- HUD: GUIStyles are built once per screen size, the performance string is built into a
  reused `StringBuilder`, and nothing allocates per frame (`HudView`, `PerfMonitor`).
- Particles: a fixed pool of 160 `SpriteRenderer`s is created at startup and reused
  (`ParticleFx`); picking up a coin allocates nothing.
- Enemies: `Rigidbody2D`, `SpriteRenderer` and frame arrays are cached in `Awake`; raycasts
  are non-allocating value types.
- Level: built once per level, and `Destroy` only on a level change — not per frame.

---

## Recording worksheet (fill this on the device)

These are the numbers the Week 3 brief asks for. The method is the same for every row:
open the level, play to the checkpoint, and read the overlay after 30 seconds; then repeat
with the Profiler attached for the frame breakdown.

**Device:** _model, SoC, RAM, Android version_
**Build:** _IL2CPP, ARM64, development build on for profiling, off for the FPS reading_

| Metric | Before (Week 2 build) | After (this build) | How measured |
| --- | --- | --- | --- |
| Average FPS, level 1 | ___ | ___ | Overlay, 30 s of play |
| Worst frame time, level 1 | ___ | ___ | Overlay "worst" |
| Draw calls, level 1 opening screen | ___ | ___ | Profiler → Rendering |
| Batches | ___ | ___ | Profiler → Rendering |
| GC alloc per frame in play | ___ | ___ | Profiler → GC Alloc column |
| Texture memory | ___ | ___ | Profiler → Memory |
| APK size | ___ | ___ | Build output |

Two notes so the comparison is fair:

- The **before** column can only be filled by building the Week 2 repository — it is a
  different project. If only one build is available, record the after column and state that
  the before figures are the design estimates above.
- A development build with the Profiler attached is slower than a release build. Use the
  release APK for FPS and the development build only for the breakdown.

---

## What changed for the frame budget beyond the three fixes

- `Application.targetFrameRate = 60` with `vSyncCount = 0` (`PerfMonitor`), so the game does
  not chase an uncapped rate and drain the battery.
- Landscape only, so there is no re-layout on rotation and no double-resolution UI rebuild.
- `Screen.sleepTimeout = NeverSleep` while playing, restored by the OS when the app
  backgrounds.
- Physics runs at the default 50 Hz fixed step; the player uses continuous collision
  detection so fast falls cannot tunnel through a one-tile floor.

---

## Result

The build is designed around three constants: **one texture, one terrain collider, zero
per-frame allocations.** Those are the three things that most often make a 2D Unity game
stutter on a budget phone, and all three are visible in the code, not buried in import
settings. The worksheet above is where the on-device proof goes before the release checklist
is signed off.
