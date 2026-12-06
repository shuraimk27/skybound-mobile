# Week 3 — Practice Set Answers

Answers written after building this project, with a pointer to where each idea appears in the
code. The point of the pointer is that the answer can be checked, not just read.

---

**1. Define touch input (tap, drag, swipe, virtual controls, gestures) and give a real-world example.**

Touch input is the set of interactions a finger makes on a screen without a pointer: a tap
(down and up in one place), a drag (down, move, release), a swipe (a fast directional drag), a
hold (down for a duration), and gestures built from those (pinch, two-finger drag). A virtual
control is a drawn control that behaves like a physical one — a thumb-stick or a button. Real
example: a mobile platformer where the left thumb drags a floating stick and the right thumb
taps a jump button; the same drag with a quick upward flick is used in most short-form video
apps as "skip".

*In this project:* `TouchControls.cs` implements the floating stick (drag), the jump button
(tap), swipe-up as a second jump (swipe), and the pause button (tap).

**2. Difference between two related concepts: responsive layout and safe area.**

A **responsive layout** is the arrangement of elements adapting to the screen's size and
aspect ratio. A **safe area** is the part of the screen the OS guarantees is not covered by a
notch, a rounded corner, the home indicator or the gesture bar. Responsive layout is about
*where things fit*; safe area is about *where things are guaranteed to be visible*. A layout
can be perfectly responsive and still put the jump button under the notch.

*In this project:* `HudView` lays out from a 540-px-tall design and scales with the panel
(responsive), and every rect is offset by `SafeArea.Gui` (safe area).

**3. Five practical checks or steps for mobile graphics (textures, batching, draw calls, lighting).**

1. Keep one texture atlas per material so sprites batch — this project paints all 27 sprites
   into one 512×512 texture (`SpriteAtlas.cs`).
2. Check the draw-call count in the Frame Debugger or Profiler after each art change; if it
   jumps, something new has a unique material.
3. Size textures for the screen, not the source art: a 1024×1024 texture shown at 64 px is
   16× the needed memory.
4. Use point filtering and no mipmaps for crisp pixel-style art (this project does), and
   compress only when the format supports it.
5. Avoid real-time lights in 2D; bake or fake lighting in the sprite itself, and keep
   transparent overdraw to a minimum.

**4. Two common beginner mistakes with frame rate, frame time, memory, loading time and thermal/battery.**

- **Measuring FPS instead of frame time.** "60 FPS" hides the one frame that took 40 ms and
  caused a visible hitch; the worst frame time over a window is what the player feels. This
  project reports both (`PerfMonitor`).
- **Ignoring heat and battery.** A scene that holds 60 FPS for one minute can throttle after
  ten; a phone left at an uncapped frame rate drains the battery and gets hot. Cap the frame
  rate, keep the screen awake only while playing, and test a ten-minute session.

**5. A positive test and a negative test for profiling CPU, GPU, memory and rendering bottlenecks.**

- **Positive:** play level 1 to the checkpoint with the Profiler attached and confirm the
  expected shape — CPU main thread under 16.6 ms, GC allocation near zero during steady play,
  draw calls constant while scrolling.
- **Negative:** force the same frame with the overlay off and with a stress case (all particles
  firing at once, ten coins in one second) and confirm the frame budget is still met; then
  remove one optimisation at a time (atlas off, pooled particles off) and confirm the metric
  moves — if it does not move, the optimisation is not the one doing the work.

**6. What evidence would you collect when validating the Android build (SDK/NDK, app bundles, signing, device testing)?**

The build report (Unity console: result, size, errors), the APK/AAB file with its signature
(`apksigner verify`), the package name and version from `adb shell dumpsys package`, a
screenshot of the app running on the device, `adb logcat -s Unity` from launch to gameplay,
the device matrix rows filled in, and the performance numbers from the overlay. Keep the
keystore fingerprint with the upload record.

**7. How would you prioritise a problem found while working on iOS (Xcode, signing, device testing, App Store)?**

In order: (1) it crashes or cannot install — fix first, nothing else matters; (2) it fails
App Store review or a required declaration — fix before submitting; (3) it looks wrong on the
device (safe area, layout) — fix before release because it is the first impression; (4) it is
cosmetic or a nice-to-have — schedule after release. Signing problems outrank content problems
because they block every test.

**8. A short checklist for platform permissions, privacy, crash reporting and analytics.**

- Ask for no permission you do not use; this game asks for none.
- Declare exactly what you collect: here, only a best score and two volumes, stored locally,
  nothing sent anywhere ("Data Not Collected" on iOS, "No data collected" on Android).
- Add crash reporting only with a clear policy, and never attach user identifiers.
- If analytics is added later, define the question first, then the event and the metric, and
  document it.
- Keep a privacy policy URL live before the first store submission.

**9. How would you test or measure the build-test-fix-repeat workflow and release candidates?**

One reproducible candidate per change set: a version number, a build hash, and a short test
script (smoke test: launch, start level 1, play to checkpoint, die, respawn, pause, resume,
quit). Every candidate gets the same smoke test and the critical rows of the device matrix.
A candidate is promoted only when the smoke test is green and no new critical defect is open.
The checklist in `06-Release-Checklist.md` is that script, written down.

**10. A five-step troubleshooting process for one topic (choosing: "the game stutters").**

1. Reproduce it on the target device with the overlay on; note when it happens (coin pickup?
   death? scrolling?).
2. Capture a Profiler frame during the stutter and read the biggest column: CPU main, GC,
   rendering or physics.
3. Form one hypothesis and change one thing (for example: "coin pickup allocates" → pool the
   particles).
4. Re-measure the same scenario; keep the change only if the number moves.
5. Write down what changed and the before/after numbers so the next person does not repeat it.

---

## Practical exercises

**Optimization exercise.** Three bottlenecks: per-sprite textures (draw calls), per-tile
colliders (physics), per-frame allocations (GC). Fixes and method: see
`02-Optimization-Report.md`.

**Device matrix.** Three classes, twenty cases, with the performance procedure and a defect
log: `03-Device-Test-Matrix.md`.

**Build exercise.** Android APK/AAB with IL2CPP, ARM64 and API 23 (`Skybound` menu), and the
documented iOS path: `04-Android-Build-Guide.md`, `05-iOS-Build-Guide.md`.

---

## Challenge questions

**If your first approach fails, what information would you collect before changing the solution?**
The exact conditions (device, level, action), the frame time and the Profiler breakdown at that
moment, the console/logcat output, and whether the failure is reproducible from a cold start.
Changing the solution without that is guessing.

**Which part of your work could be automated, templated or reused next time?**
The level format and validator, the input router, the audio synthesiser, the particle pool and
the build script are all reusable across the next game. The template is: data-driven levels,
one input state, one audio module, one build menu item.

**What would a professional reviewer look for before accepting your work?**
That the build opens and plays from a clean clone; that the level is data, not hand-placed
scene objects; that the code has one authority per system; that the performance claim has
numbers behind it; that the build is signed and installable; and that the docs let someone
else repeat the build.

**One ethical, privacy, copyright, security or quality risk relevant to this week.**
Shipping a game that asks for permissions it does not need, or collects data without saying so.
This project asks for nothing and sends nothing; the only stored data is a best score and two
volume values, on the device. The other risk is third-party art and audio with an unclear
licence — avoided here because all of it is generated in code.

**What artefact from this week would you put in a portfolio, and why?**
The APK plus the release checklist and the optimisation report, because together they show the
whole job: a playable build, evidence it was tested on a device, and a written before/after for
the performance work. A repository alone shows code; the build and the numbers show delivery.
