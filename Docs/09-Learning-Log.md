# Learning Log — Week 3

The course asks for a short log: what I tried, what failed, what I changed, what I observed.
One entry per working session, newest last.

---

**Session 1 — bringing the Week 2 game onto a tilemap.**

*Tried:* express the level as a character map and paint it into a `Tilemap` instead of spawning
rectangles.
*Failed:* the first version painted a tile per cell but left the collider off the tilemap, so
the player fell through the new level while the old rectangle colliders were still floating
somewhere else.
*Changed:* one `TilemapCollider2D` with **Collider Type = Grid**, merged by a
`CompositeCollider2D` on a static body. That made the painted art and the collision the same
thing.
*Observed:* a level is now a text diff, and the whole terrain is one collision shape instead of
a box per platform.

---

**Session 2 — the first platform layout was unfair.**

*Tried:* place floating platforms three tiles above the ground for coins.
*Failed:* the jump reaches 2.6 tiles, so the platforms were decoration. The first test run
could not collect half the coins.
*Changed:* every platform is now at most two tiles above the ground it is reached from, and the
validator checks that enemies, the spawn, the checkpoint and the goal all have ground under
them.
*Observed:* the level reads better too — a two-tile platform looks reachable, a three-tile one
looks like scenery.

---

**Session 3 — the chaser walked off the world.**

*Tried:* chase the player by moving toward their x position every frame.
*Failed:* the enemy walked straight off the first ledge and disappeared into the pit.
*Changed:* a ledge raycast in `EnemyBase.GroundAhead` gates every step, for both enemy types.
The chaser now stops at the edge of its platform.
*Observed:* the accident became the design — climbing is now the counter-play to the chaser,
which is the opposite of the patrol.

---

**Session 4 — one texture instead of thirty-four.**

*Tried:* keep the Week 2 approach of making a texture per sprite.
*Failed:* counting it showed 27 textures and 27 materials, which means the SpriteRenderers
cannot batch; on a phone that is a draw call per object.
*Changed:* a single 512×512 atlas painted at startup, and every sprite is a rectangle in it.
*Observed:* the world and the props now render as a small constant number of batches, and the
atlas is one megabyte no matter how many sprites are added.

---

**Session 5 — touch that does not fight itself.**

*Tried:* a fixed thumb-stick in the bottom-left corner.
*Failed:* on a 20:9 phone the stick sat under the gesture bar, and a thumb reaching for the
corner could both move and pause.
*Changed:* the stick is floating (it appears where the thumb lands), the pause button is
excluded from the stick zone, and everything is laid out inside `Screen.safeArea`.
*Observed:* the first tap is always a move, and the pause button needs a deliberate tap in the
corner.

---

**Session 6 — audio without files.**

*Tried:* synthesise the music and effects the way Week 2 synthesised its six sounds.
*Failed:* the first loop clicked at the loop point, and the first mix clipped.
*Changed:* fade the first and last 12 ms of the loop, normalise each clip to a target peak, and
keep music and effects on separate volumes.
*Observed:* the loop is inaudible at the seam and the jump does not drown the coin.

---

**Session 7 — the phone build.**

*Tried:* one menu item that sets the mobile Player settings and builds.
*Failed:* the first build was Mono, 32-bit only, and would not install on a modern 64-bit-only
device.
*Changed:* IL2CPP, ARM64, minimum API 23, landscape locked, application id and version set in
code so a fresh clone builds the same way.
*Observed:* the build is reproducible from the menu; the only manual step is the upload
keystore for the store build.

---

**Session 8 — measuring instead of guessing.**

*Tried:* "it feels 60" as evidence.
*Failed:* a single 40 ms frame during a coin burst was invisible in an FPS average but obvious
in play.
*Changed:* an in-game overlay that reports average and worst frame time plus heap, and a
worksheet in the optimisation report for the device numbers.
*Observed:* the worst-frame number is the one that predicts whether a player feels a stutter.

---

## What I would do with another week

- Put the menus on a real Canvas, keeping the touch layout in safe-area space.
- Add a third level built around the lift, and a boss variant of the chaser.
- Add crash reporting and a tiny analytics event set (level started, level cleared, death) with
  a privacy note that matches it.
- Record the device numbers and fill the worksheet so the optimisation claim is evidence, not
  intent.
