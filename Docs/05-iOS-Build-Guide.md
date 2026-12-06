# iOS Build Guide

The Unity project is platform-ready; the build itself needs a Mac. This is the exact path from
this repository to a build on an iPhone and to TestFlight.

## What you need

- A **Mac** with the current **Xcode** (from the Mac App Store).
- **Unity 6 LTS with iOS Build Support** (Unity Hub → Add modules).
- An **Apple ID** enrolled in the **Apple Developer Program** (99 USD/year) for device
  installs beyond the free 7-day provisioning, and for TestFlight / the App Store.
- An iPhone with **Developer Mode** enabled (Settings → Privacy & Security → Developer Mode).

## Build steps

1. On the Mac, open the project in Unity.
2. **File → Build Profiles → iOS → Switch Platform.** Unity reimports the assets for iOS.
3. Player settings the project expects:
   - Bundle identifier: `com.shuraimk.skybound` (change it if the name is taken)
   - Version `1.0.0`, build `1`
   - **Landscape Left / Right**, portrait disabled
   - Target device: iPhone + iPad
   - Scripting backend: **IL2CPP** (the only option on iOS)
   - Target minimum iOS version: 13.0 or newer
   - **Camera usage description:** not needed — the game does not use the camera
4. **Build** → choose an empty folder (for example `Builds/iOS`). Unity produces an Xcode
   project.
5. Open `Unity-iPhone.xcodeproj` in Xcode.
6. **Signing & Capabilities:** select your team, let Xcode manage signing, and pick your
   device as the run destination.
7. **Run** (⌘R). The first launch on a device asks you to trust the developer certificate:
   Settings → General → VPN & Device Management → trust your Apple ID.

## TestFlight and the App Store

1. In Xcode: **Product → Archive**.
2. In the Organizer: **Distribute App → App Store Connect → Upload**.
3. In App Store Connect, fill in the app record:
   - name, subtitle, category (**Games → Action** or **Arcade**),
   - screenshots for 6.7" and 6.5" iPhones (and iPad if you support it),
   - privacy policy URL,
   - **App Privacy**: this game collects nothing — no analytics, no ads, no account. Declare
     "Data Not Collected".
   - age rating questionnaire: no objectionable content.
4. Add the build to a TestFlight group, install it, and run the device matrix on iOS.

## App Store requirements this project already meets

- **Safe area:** every UI element is laid out inside `Screen.safeArea`, so the notch, the
  home indicator and the rounded corners never cover a control.
- **No tracking:** there is no analytics SDK and no advertising identifier, so no App Tracking
  Transparency prompt is needed.
- **No permissions:** the game asks for no camera, microphone, photos or location access.
- **No third-party assets:** all art and audio are generated in code, so there is nothing to
  license or attribute.
- **Landscape and no rotation glitch:** orientation is locked to landscape, so the layout is
  never rebuilt mid-game.

## Notes and common failures

| Symptom | Cause | Fix |
| --- | --- | --- |
| Build fails with a signing error | No team selected | Xcode → Signing & Capabilities → select your team |
| App installs but the screen is black | Wrong scene in the build | Check `Assets/Scenes/Game.unity` exists; **Skybound → Rebuild Game Scene** |
| Touch feels offset from the button | A custom view controller that ignores the safe area | Keep the default Unity view controller; the game already uses `Screen.safeArea` |
| Rejected for "minimum functionality" | A very short game with no content | Ship both levels, the checkpoint and the score; mention the two levels in the review notes |
| Crashes on older iPhones | Minimum iOS version too high | Lower the target in Player Settings and rebuild |
