# Game Design Document — Skybound (Week 3)

**Name:** Skybound — Mobile Release Candidate
**Genre:** 2D side-scrolling platformer, two levels
**Platform:** Mobile (Android first, iOS target), landscape
**Made by:** Shuraim Khan — Week 3 mini project
**Engine:** Unity 6 LTS, C#

---

**Target player.** Someone with five minutes between lectures or on a commute. No tutorial, no
text to read: the first screen is a player, a gap and a coin, and the rules explain themselves.
Each level is 60–90 seconds, so a full run is one sitting.

**Core loop.** Run right → jump a gap or an enemy → collect coins → reach the flag. Level 1
teaches the jump, then the patrol enemy, then the chaser. Level 2 tightens the gaps, adds
spikes and a lift, and puts chasers on open ground where the only escape is height.

**What changed in Week 3.** Week 2 was keyboard-only and built its levels out of rectangles in
code. Week 3 turns the level into a tilemap, adds the second enemy type with a real chase, adds
music and ten effects, adds particle feedback, and makes the whole thing playable with a thumb
on a phone.

---

## Rules and feedback

- A coin is 10 points. Hollow Hill has 22, Skybridge 26.
- Stomping an enemy is 15 points and bounces the player.
- Touching an enemy or spikes, or falling into a pit, costs one of three lives and returns the
  player to the last checkpoint.
- A checkpoint turns from grey to green when claimed.
- Reaching the flag clears the level (+50) and loads the next one; clearing level 2 shows the
  victory screen.
- The HUD always shows level, score, coins collected / coins in the level, and lives.

**Win / lose.** Reach the flag. Lose all three lives and the game-over screen offers a retry of
the same level, not a restart of the whole game.

## The two enemies

| | Patrol | Chaser |
| --- | --- | --- |
| Look | Orange, round, three spines | Violet, horned, angry eyes |
| Behaviour | Walks its ledge, turns at the edge and at walls | Sights the player (6.5 tiles, 2.6 vertically), runs at them, remembers for 3.5 s, then walks home |
| Strength | Predictable; you learn the rhythm and time a jump | Faster; punishes standing still on open ground |
| Counter-play | Jump over it, or stomp it | Climb; it will not walk off a ledge |
| Telegraph | Constant motion | Turns warm orange and plays a two-note alert on first sight |

Two types, two lessons. The patrol teaches timing; the chaser teaches position.

## Level design language

A level is a character map. One character is one tile:

```
#  terrain        =  platform       ^  spikes
C  coin           S  spawn          K  checkpoint
G  goal flag      P  patrol         H  chaser
M  moving platform anchor
```

This is the whole level editor. A designer can change a jump in a text diff, and the validator
will warn if a spawn, goal or enemy ends up in mid-air.

Jump envelope used when placing everything: **2.6 tiles up, about 5 tiles across** at full
speed. Rules the maps follow:

- No gap wider than four tiles unless a platform or lift bridges it.
- No platform more than two tiles above the ground you jump from.
- Nothing dangerous within three tiles of a spawn or a checkpoint.
- Every checkpoint is on the main path, so a death never sends the player back more than one
  screen.

## Controls

**Touch:** a floating thumb-stick on the left (it appears wherever the thumb lands), a jump
button on the right, swipe-up as an alternative jump, pause top-right. **Keyboard:** A/D or
arrows, Space/W/Up, Esc, R, F1.

Jump is held for height and released early for a short hop, so one button gives both a
correction and a full leap.

## Art direction

Flat geometric shapes on a deep navy background: one cyan for the player and anything helpful,
one gold for value, one red for danger, one violet for the hunter. Colour carries the rules —
if it is cyan it helps you, if it is warm it hurts you. Every sprite is painted into one atlas
at startup, so there are no imported art files and nothing to license.

## Sound

All synthesised at runtime: a looping chiptune bed (A minor, 112 BPM), a rising jump, a
two-note coin ping, a falling hurt, a warm checkpoint chord, an arpeggio for a clear, a
four-note victory, plus land, alert, enemy defeat, click and death. Music and effects have
separate volumes, saved with the rest of the settings.

## On a phone

- Landscape, locked.
- Layout inside the safe area, scaled from the panel height.
- 60 FPS target, IL2CPP, ARM64, minimum API 23.
- One texture, one merged terrain collider, no per-frame allocations.
- The screen stays awake while playing.

## Why it is built this way

A level is data, not a scene; a sound is a function, not a file; a sprite is a paint call, not
an import. That keeps the repository small, makes every change reviewable in a diff, and means
the project opens on any machine without a missing reference. The cost is that the editor is
not used for authoring — which is a fair trade for a course project that has to be reproducible
from a clone.
