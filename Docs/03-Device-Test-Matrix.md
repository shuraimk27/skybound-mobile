# Device Test Matrix

Every row is a device class that matters for this game, and the checks to run on it. A build
is releasable when all **critical** checks pass on at least one device of each class and there
are no open **high** defects.

## Classes

| Class | Example | Screen | Refresh | Why it is in the matrix |
| --- | --- | --- | --- | --- |
| A — small, slow | 4.7" 720p, 2 GB RAM, Android 9 | 1280 × 720 | 60 Hz | The floor: if it holds 60 here, it holds everywhere |
| B — mainstream | 6.5" 1080p, 6 GB RAM, Android 13 | 2400 × 1080 | 120 Hz | Most of the audience; tests the safe area and the frame cap |
| C — tablet / large | 10" 2K, 8 GB RAM, Android 14 | 2560 × 1600 | 60 Hz | Layout at a very different aspect ratio |

Add an iOS row when a Mac is available (iPhone SE class and a notched iPhone).

## Test cases

| # | Area | Check | Critical? | A | B | C |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Launch | Cold start to title screen under 8 s | yes | | | |
| 2 | Touch — move | Thumb-stick appears where the thumb lands; player moves both directions | yes | | | |
| 3 | Touch — jump | Jump button works; tap = short hop, hold = full jump | yes | | | |
| 4 | Touch — swipe | Swipe up on the right half jumps | yes | | | |
| 5 | Touch — conflict | Two thumbs at once: move + jump simultaneously | yes | | | |
| 6 | Safe area | No button under the notch, rounded corner or gesture bar | yes | | | |
| 7 | Layout | HUD readable at the class's resolution; no overlap at 20:9 | yes | | | |
| 8 | Audio | Music loops without a click; jump/coin/hurt all audible | yes | | | |
| 9 | Volume | Music and effects sliders act independently and persist after restart | no | | | |
| 10 | Gameplay | Both enemy types behave: patrol turns at ledges, chaser chases and gives up | yes | | | |
| 11 | Collision | No falling through a one-tile floor at full speed; no getting stuck on seams | yes | | | |
| 12 | Particles | Coin burst and death burst visible, no frame spike | yes | | | |
| 13 | Checkpoint | Death returns to the checkpoint, not the level start | yes | | | |
| 14 | Performance | Average 60 FPS, no frame above 33 ms in normal play | yes | | | |
| 15 | Battery | 10 minutes of play, battery drop recorded, device not hot to the touch | no | | | |
| 16 | Background | Home button mid-level, return: state preserved, no audio stuck | yes | | | |
| 17 | Interruption | Incoming call / notification: game pauses, resumes cleanly | yes | | | |
| 18 | Low memory | Trigger "Do not keep activities", return: game restarts to menu, no crash | no | | | |
| 19 | Orientation | Device rotated: game stays landscape | yes | | | |
| 20 | Install | APK installs over the previous test build (same signing key) | yes | | | |

## How to run the performance rows

1. Build the release APK: `Skybound → Build Android APK (test device)`.
2. Install: `adb install -r Builds/Android/Skybound.apk`.
3. Launch, start level 1, and play to the checkpoint at the flag.
4. Press **F1** for the overlay; write down average FPS and worst frame time after 30 seconds.
5. For the breakdown, install a **development build** (`Build Options → Development Build`),
   attach the Unity Profiler over USB, and record draw calls, batches and GC allocation in the
   opening screen and during a coin pickup.

## Defect log (fill in as you test)

| Date | Device | Case # | What happened | Severity | Fixed in |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

## Sign-off

- [ ] All critical cases pass on class A
- [ ] All critical cases pass on class B
- [ ] All critical cases pass on class C
- [ ] No open high-severity defects
- [ ] Performance numbers recorded in `02-Optimization-Report.md`
