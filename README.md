# Skybound — Mobile Release Candidate

Week 3 mini project for the **Game Developer (Android & iOS)** internship at Skill Nexis:
a two-level 2D platformer built in Unity 6 and C#, taken from a keyboard prototype to a
release candidate that runs on a phone.

This is the Week 3 repository. Week 1 (`catch-the-falling-objects`) and Week 2
(`skybound-platformer`) are the earlier steps; this one starts from that codebase and
adds the Week 3 systems.

## The Week 3 brief

| Requirement | Where it is |
| --- | --- |
| Design a full game level using the **Tilemap** system | `Assets/Scripts/World/LevelMaps.cs` (character maps) + `TileLevelBuilder.cs` (paints a real `Tilemap` with a merged `CompositeCollider2D`) |
| Implement a basic **enemy AI that chases** the player | `Assets/Scripts/Enemies/ChaseEnemy.cs` — line of sight, vertical tolerance, chase memory, ledge refusal |
| **2 enemy types** (patrol + chase) | `PatrolEnemy.cs` and `ChaseEnemy.cs`, same `EnemyBase` with different decision code |
| **Collectibles** | `Coin.cs` — 48 coins across the two levels, pooled particle burst on pickup |
| **Door/flag finish point** | `GoalFlag.cs` + the `G` tile, with a flag animation and a level-clear state |
| **Audio feedback** (music + 3 sound effects) | `AudioManager.cs` — a looping 112 BPM chiptune bed and ten synthesised effects |
| **Particle effect** for coin collection and player death | `ParticleFx.cs` — pooled sprite particles, `CoinBurst` and `DeathBurst` |
| **Touch input** (tap, drag, swipe, virtual controls) | `TouchControls.cs` + `InputRouter.cs` — floating thumb-stick, jump button, swipe-up jump, safe-area layout |
| **Responsive layouts and safe areas** | `SafeArea.cs` + `HudView.cs` — everything is laid out inside `Screen.safeArea` and scaled from the panel height |
| **Mobile optimisation** | One sprite atlas, one material, merged colliders, pooled particles, no per-frame allocations |
| **Android build** | `Assets/Editor/BuildScript.cs` — one menu item for APK and AAB, IL2CPP + ARM64, API 23 |
| **iOS build documentation** | `Docs/05-iOS-Build-Guide.md` |
| **Release checklist** | `Docs/06-Release-Checklist.md` |

The full mapping, including the assignment and practice-set answers, is in
[`Docs/01-Week3-Assignment-Report.md`](Docs/01-Week3-Assignment-Report.md).

## Open and play

1. Install **Unity 6 LTS** (`6000.6.x`) through Unity Hub, with **Android Build Support**
   (and the SDK/NDK/OpenJDK modules) if you want to build for a phone.
2. Unity Hub → **Add → Add project from disk** → select this folder.
3. Open it. The first import takes a minute; `Assets/Scenes/Game.unity` is created and
   opened automatically, and the scene is added to the build settings.
4. Press **Play**.

If the scene is missing, use **Skybound → Rebuild Game Scene**.

## Controls

| Input | Action |
| --- | --- |
| A / D or ← / → | Move |
| Space, W or ↑ | Jump (hold for a higher jump, tap for a short hop) |
| Esc | Pause / resume |
| R | Restart the level |
| F1 or ` | Performance overlay |
| Touch: drag the left half | Thumb-stick, appears wherever your thumb lands |
| Touch: tap the right button | Jump |
| Touch: swipe up on the right half | Jump (alternate gesture) |
| Touch: button top-right | Pause |

## Build for a phone

- **Android APK for a test device:** `Skybound → Build Android APK (test device)`.
  Output: `Builds/Android/Skybound.apk`, signed with the debug keystore.
- **Store bundle:** `Skybound → Build Android App Bundle (store)` → `Builds/Android/Skybound.aab`.
- **iOS:** the Unity project is ready; the build itself needs macOS and Xcode. Steps are in
  [`Docs/05-iOS-Build-Guide.md`](Docs/05-iOS-Build-Guide.md).

Settings applied by the build script: landscape only, IL2CPP, ARM64, minimum API 23,
application id `com.shuraimk.skybound`, version 1.0.0.

## Project structure

```
Assets/
  Editor/
    ProjectSetup.cs        Creates the scene on first open, keeps build settings pointed at it
    BuildScript.cs         Android APK / AAB builds and the Player settings they need
  Scripts/
    Core/
      GameBootstrap.cs     Builds the running game from an empty scene
      GameManager.cs       State machine, score, lives, checkpoints, save file
      Tuning.cs            Every gameplay number in one file
    Input/
      InputRouter.cs       Keyboard + touch merged into one input state
      TouchControls.cs     Thumb-stick, jump button, swipe, pause, safe-area layout
    Player/
      PlayerController2D.cs  Movement, coyote time, jump buffer, knockback, i-frames
      PlayerAnimator.cs      Idle / run / jump / fall, squash and stretch
    World/
      LevelMaps.cs         Both levels as character maps — the level editor
      TilePalette.cs       The four runtime Tile assets
      TileLevelBuilder.cs  Paints the Tilemap, merges colliders, spawns props
      LevelValidator.cs    Warns about broken maps on load
      Coin.cs GoalFlag.cs Checkpoint.cs Hazard.cs MovingPlatform.cs CameraFollow.cs
    Enemies/
      EnemyBase.cs         Shared movement, edge/wall sensing, contact damage, stomp
      PatrolEnemy.cs       Type 1: patrols a ledge
      ChaseEnemy.cs        Type 2: sees, chases, remembers, gives up, goes home
    FX/
      AudioManager.cs      Procedural music and effects
      ParticleFx.cs        Pooled particle bursts
      ScreenShake.cs       Short camera kicks
    UI/
      HudView.cs           Menus, HUD, pause, end screens, touch controls
      SafeArea.cs          Screen.safeArea wrapper
    Util/
      SpriteAtlas.cs       Every sprite painted into one 512x512 texture
      PerfMonitor.cs       FPS / frame time / memory overlay
Packages/manifest.json     Only the built-in modules the game needs
ProjectSettings/           Editor version pin
Docs/                      Assignment report, optimisation, test matrix, build guides, checklist
```

**Everything is built from code.** There are no prefabs, no imported art, no audio files and
no scene wiring to break: the level is a text map, the art is painted into an atlas at
startup, and the audio is synthesised. The repository opens on any machine without missing
references, and every balance change is a one-line diff.

## How it is put together

- **Levels are data.** `LevelMaps` is two character maps; `#` is terrain, `=` a platform,
  `^` spikes, `C` a coin, `P` a patrol, `H` a chaser, `K` a checkpoint, `G` the flag, `S` the
  spawn. `TileLevelBuilder` paints them into a `Tilemap` and spawns the props. The same file
  can be edited by hand in a pull request.
- **One input state.** `InputRouter` merges keyboard and touch, so the player controller
  never asks what kind of device it runs on.
- **One authority for state.** `GameManager` owns menu / playing / paused / respawning /
  cleared / game over / victory, and only it moves the player between them.
- **Failure is loud.** `LevelValidator` runs on every load and warns about a bad map; the
  performance overlay (F1) shows frame time and heap growth.

## Performance notes

The load-bearing decisions for a phone build:

1. **One atlas, one material.** Every sprite is painted into a single 512×512 texture at
   startup (`SpriteAtlas`), so the world and the props batch together instead of one draw
   call per sprite.
2. **Merged collision.** The whole terrain is one `TilemapCollider2D` merged through a
   `CompositeCollider2D`, not thousands of per-tile colliders.
3. **No per-frame allocations.** Touch state, particles, enemies and the HUD reuse fixed
   arrays and cached styles; particles are a fixed pool of 160 sprites.
4. **60 FPS target, landscape, IL2CPP, ARM64.** `PerfMonitor` sets the target frame rate and
   keeps the screen awake during play.

The full before/after write-up is in [`Docs/02-Optimization-Report.md`](Docs/02-Optimization-Report.md);
the device matrix is in [`Docs/03-Device-Test-Matrix.md`](Docs/03-Device-Test-Matrix.md).

## Verification status

The project is checked for: equal-width level rows, one spawn and one goal per level, every
enemy and prop standing on solid ground, platforms within jump height of the ground they are
reached from, and no coin inside terrain (`LevelValidator` + the generator used to author the
maps). It has **not** been opened in the Unity editor inside this environment — the editor is
not available here — so do one Play and one Android build before submitting, and record the
device numbers in the test matrix.

## Credits

No third-party assets, fonts or audio. Every sprite and every sound is generated in code at
runtime. Built with Unity 6 LTS and C#.
