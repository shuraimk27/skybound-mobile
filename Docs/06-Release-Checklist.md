# Release Checklist

Run this before every submission build. Anything unchecked is either fixed or written down
with a reason.

## Code and content

- [ ] Project opens with no console errors in the Editor.
- [ ] `Assets/Scenes/Game.unity` exists and is in **File → Build Profiles → Scene List**.
- [ ] Both levels load, and `LevelValidator` logs no warnings.
- [ ] Spawn, checkpoint, goal and both enemy types work in both levels.
- [ ] 48 coins collectable; the counter matches the level's total.
- [ ] Dying returns to the last checkpoint; losing the third life shows the game over screen.
- [ ] Clearing level 2 shows the victory screen; the best score is saved and survives a restart.
- [ ] Pause, restart, main menu and resume all work, including from the pause menu mid-level.
- [ ] No `Debug.Log` spam during normal play.

## Input and layout

- [ ] Thumb-stick, jump button and swipe-up all work on a real touch screen.
- [ ] Two-finger play (move + jump) works.
- [ ] Every button sits inside `Screen.safeArea` on a notched phone.
- [ ] HUD is readable on a 4.7" phone and does not stretch on a tablet.
- [ ] Landscape is locked; rotating the device does not change the layout.

## Audio

- [ ] Music loops without a click at the loop point.
- [ ] Jump, coin, hurt, checkpoint, level-clear, death and UI click are all audible.
- [ ] Music and effects volumes are independent and persist after an app restart.
- [ ] Audio pauses when the app is backgrounded and resumes without doubling.

## Performance

- [ ] Average 60 FPS in both levels on the class-B test device, with the overlay on.
- [ ] No single frame above 33 ms during a coin burst or a death.
- [ ] No GC allocation spikes during play (Profiler → GC Alloc).
- [ ] Draw calls and batches recorded in `02-Optimization-Report.md`.
- [ ] Ten minutes of play: device not hot, battery drop acceptable.

## Android build

- [ ] Release APK installs on a clean device and launches under 8 seconds.
- [ ] Release AAB builds with the upload keystore and is signed.
- [ ] Package name `com.shuraimk.skybound`, version `1.0.0` (code `1`).
- [ ] Minimum API 23, target automatic, IL2CPP, ARM64 only.
- [ ] App icon and product name are set.
- [ ] Keystore and passwords are **not** in the repository (`.gitignore` covers them).
- [ ] Store listing: short and full description, screenshots, privacy policy URL.

## iOS build (on a Mac)

- [ ] Xcode project builds and runs on a device with your team's signing.
- [ ] Safe area verified on a notched iPhone.
- [ ] Archive uploads to App Store Connect; TestFlight build installs.
- [ ] App Privacy: "Data Not Collected". No tracking SDK, no ads.
- [ ] Screenshots for 6.7" and 6.5" iPhones (and iPad if supported).

## Store metadata

- [ ] Description mentions: two levels, touch controls, no ads, no in-app purchases.
- [ ] Age rating questionnaire completed (no objectionable content).
- [ ] Support URL and privacy policy URL are live.
- [ ] **Data safety / App privacy** forms match what the game actually does: it stores only a
      best score and two volume values locally, on the device, and sends nothing.

## Sign-off

| Item | Who | Date |
| --- | --- | --- |
| Code and content | | |
| Device matrix (all critical cases) | | |
| Performance numbers recorded | | |
| Android build installed and tested | | |
| iOS build installed and tested | | |
| Store listing ready | | |
