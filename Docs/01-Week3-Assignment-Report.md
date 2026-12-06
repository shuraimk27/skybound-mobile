# Week 3 — Assignment Report

**Course:** Game Developer (Android & iOS)
**Week:** 3 — Mobile Optimization & Device Builds
**Project:** Skybound — Mobile Release Candidate
**Repository:** this repository
**Engine:** Unity 6 LTS (6000.6.x), C#

---

## 1. The four Level Design & AI assignment items

### 1.1 Design a full game level using the Tilemap system

A level is a character map in `Assets/Scripts/World/LevelMaps.cs`. `TileLevelBuilder`
reads it and paints a real Unity `Tilemap`:

- a `Grid` with `cellSize = 1,1`;
- a `Tilemap` with a `TilemapRenderer` (sorting order −5);
- four runtime `TileBase` assets — grass, dirt, stone, wooden platform (`TilePalette.cs`);
- a `TilemapCollider2D` with **Collider Type = Grid**, merged into one
  `CompositeCollider2D` on a static `Rigidbody2D`.

The tile under the surface is grass; two rows down it becomes dirt; deeper it becomes stone.
That is decided by depth in `TileLevelBuilder.TileFor`, so the same `#` character produces a
different-looking tile depending on where it sits.

Two levels ship:

| Level | Size | Idea | Enemies |
| --- | --- | --- | --- |
| Hollow Hill | 116 × 16 tiles | teach the jump, then the patrol, then a chaser | 5 patrol, 2 chaser |
| Skybridge | 128 × 16 tiles | tighter gaps, spikes, a vertical lift, chasers on open ground | 3 patrol, 4 chaser |

Every platform in both levels is at most two tiles above the ground it is reached from, and
every gap is at most four tiles wide — both inside the jump envelope (2.6 tiles high, ~5 tiles
across at full speed). `LevelValidator` re-checks spawn, goal, enemies and props on every load.

### 1.2 Implement a basic enemy AI that chases the player

`Assets/Scripts/Enemies/ChaseEnemy.cs`:

- **Sight:** the player is visible when they are within 6.5 tiles, within 2.6 tiles vertically,
  and `Physics2D.Linecast` reaches them without hitting terrain first.
- **Chase:** it runs at 3.9 tiles/s (the player runs at 7.2, so escape is possible) toward the
  player's horizontal position.
- **Memory:** 3.5 seconds after losing sight, so ducking behind a pillar is not an instant
  escape.
- **Give up and go home:** it walks back to its spawn and resumes a slow patrol.
- **Constraint:** it refuses to walk off a ledge, so climbing is the counter-play — the
  opposite lesson to the patrol enemy, which you jump over.
- **Telegraph:** its sprite tints warm orange and it plays a two-note alert on first sight.

Two enemy types share `EnemyBase` (edge sensing with `Physics2D.Raycast`, wall sensing,
contact damage, and a stomp that kills the enemy and bounces the player). Only the decision
step differs, which keeps both readable in one sitting.

### 1.3 Add background music and 3 different sound effects

All audio is synthesised at 22 kHz mono in `Assets/Scripts/FX/AudioManager.cs` — no imported
files, nothing licensed.

- **Music:** a 4-bar loop in A minor at 112 BPM (square bass, triangle arpeggio, noise hats),
  seamless at the loop point.
- **Ten effects**, including the required three:
  - `Jump` — triangle sweep 340 → 760 Hz;
  - `Coin` — two-note square ping (988, 1319 Hz);
  - `Hurt` — falling square 460 → 110 Hz plus noise;
  - plus land, checkpoint, alert, enemy defeat, UI click, death and level-clear.

Music and effects have separate sliders in the pause menu, saved with `PlayerPrefs`.

### 1.4 Particle effect for coin collection and player death

`Assets/Scripts/FX/ParticleFx.cs` is a fixed pool of 160 sprite particles, built once and
reused — no `Instantiate`/`Destroy` during play. It emits:

- **Coin:** 10 gold sparks + 4 bright specks, 0.5 s, gravity 24;
- **Death:** 20 cyan shards + 10 darker ones, 0.85 s, gravity 20;
- **Enemy defeat, landing dust and jump puff** use the same system with different parameters.

A short camera shake (`ScreenShake`) rides on top of hits, deaths and heavy landings.

---

## 2. The practical exercises

### 2.1 Optimization exercise — profile, find three bottlenecks, fix them, record before/after

Full write-up: [`02-Optimization-Report.md`](02-Optimization-Report.md). Summary:

| # | Bottleneck | Fix | Where |
| --- | --- | --- | --- |
| 1 | One texture + material per sprite → one draw call each | Paint every sprite into one 512×512 atlas | `SpriteAtlas.cs` |
| 2 | A `BoxCollider2D` per platform tile | One `TilemapCollider2D` merged by a `CompositeCollider2D` | `TileLevelBuilder.cs` |
| 3 | Per-frame allocations (HUD strings, `GetComponent` in `Update`, particle `Instantiate`) | Cached styles, cached component references, fixed particle pool | `HudView.cs`, `ParticleFx.cs`, `EnemyBase.cs` |

### 2.2 Device matrix

Full matrix and how to run it: [`03-Device-Test-Matrix.md`](03-Device-Test-Matrix.md). It covers
three device classes (4.7" 60 Hz, 6.5" 120 Hz, 10" tablet), Android 9 through 15, both
orientations (locked landscape, but verified on a rotated device), touch behaviour, audio,
interruptions, and low battery / low memory modes.

### 2.3 Build exercise — Android test build + iOS build steps

- Android: `Skybound → Build Android APK (test device)` produces
  `Builds/Android/Skybound.apk` with IL2CPP, ARM64, API 23, landscape, application id
  `com.shuraimk.skybound`. Guide: [`04-Android-Build-Guide.md`](04-Android-Build-Guide.md).
- iOS: the project is ready (same scene, same settings), but the build requires macOS and
  Xcode. Steps, signing and App Store requirements:
  [`05-iOS-Build-Guide.md`](05-iOS-Build-Guide.md).

---

## 3. Mini project — Mobile Release Candidate

> Build a complete game level with tilemaps, 2 types of enemies (patrol + chase),
> collectibles, a door/flag finish point, and audio feedback.

Delivered: two complete tilemap levels with 48 coins, both enemy types, a flag finish that
animates and ends the level, a synthesised soundtrack and ten sound effects, touch controls
with a thumb-stick and jump button, safe-area UI, pause / game over / victory screens, a
checkpoint, three lives, best-score saving, a performance overlay, and a one-click Android
build. The release checklist is [`06-Release-Checklist.md`](06-Release-Checklist.md).

---

## 4. Practice set — model answers

Short, practical answers to the ten written questions and the challenge questions are in
[`07-Practice-Set-Answers.md`](07-Practice-Set-Answers.md). Each answer points at the code or
the document where the idea is used, so the notes and the project reinforce each other.

---

## 5. What was hard, and what I would do next

- **Making the jump readable on a phone.** The first layouts had platforms three tiles up;
  the jump only reaches 2.6, so they were unreachable. A validator rule and a hand pass fixed
  every platform to a maximum of two tiles above its approach.
- **Chasers that do not fall off the world.** The first chase implementation walked straight
  off ledges and died. The ledge raycast now gates every step, which also produced the
  counter-play of climbing to escape.
- **Touch that does not fight the UI.** The thumb-stick is floating rather than fixed, and the
  pause button is excluded from the stick zone, so a thumb near the corner never both moves
  and pauses.

Next: replace IMGUI with a real Canvas for the menus, add a third level built around the lift,
and put the audio behind a small mixer so music and effects can have their own ducking.
