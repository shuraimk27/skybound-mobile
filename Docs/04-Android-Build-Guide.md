# Android Build Guide

## What you need

- **Unity 6 LTS** with **Android Build Support**, plus its **Android SDK & NDK Tools** and
  **OpenJDK** sub-modules (Unity Hub → Installs → gear icon → Add modules).
- A phone with **Developer options → USB debugging** on, or an emulator with API 23+.
- `adb` on the machine (it ships inside the Unity Android SDK folder).

## Build from the editor (the short path)

1. Open the project. The scene is created and added to the build settings automatically.
2. Confirm the Player settings the build script applies:
   - Product name `Skybound`, company `Shuraim Khan`
   - Package name `com.shuraimk.skybound`
   - Version `1.0.0` (code `1`)
   - **Landscape** only
   - Scripting backend **IL2CPP**, target architecture **ARM64**
   - Minimum API level **23** (Android 6.0), target API level automatic
3. Menu: **Skybound → Build Android APK (test device)**.
   Output: `Builds/Android/Skybound.apk`.
4. For the store: **Skybound → Build Android App Bundle (store)** →
   `Builds/Android/Skybound.aab`.

The APK is signed with Unity's **debug keystore**, so it installs on a test phone but cannot be
uploaded to Play. The AAB for upload needs your own upload key (below).

## Install and run on a phone

```bash
adb devices                         # the phone must be listed as "device"
adb install -r Builds/Android/Skybound.apk
adb shell monkey -p com.shuraimk.skybound -c android.intent.category.LAUNCHER 1
```

Watch the log while it runs:

```bash
adb logcat -s Unity
```

## First launch checklist on the device

- The title screen appears in landscape, inside the safe area.
- The thumb-stick appears under the thumb, the jump button is reachable with the right thumb.
- Music plays; the pause button opens the pause menu; the sliders move the volume.
- Force a death and confirm the checkpoint respawns you at the flag, not the level start.

## Signing for the Play Store

1. Create an upload keystore once and keep it out of the repository:

   ```bash
   keytool -genkeypair -v -keystore skybound-upload.keystore -alias skybound \
     -keyalg RSA -keysize 2048 -validity 10000
   ```

2. In Unity: **Edit → Project Settings → Player → Publishing Settings**, enable
   **Custom Keystore**, pick the file, enter the alias and passwords.
3. Build the AAB again and upload it in the Play Console.
4. **Never commit the keystore or its passwords.** `.gitignore` already excludes `*.keystore`
   and the `Builds/` folder.

## Common failures

| Symptom | Cause | Fix |
| --- | --- | --- |
| `Android SDK not found` | SDK module not installed | Unity Hub → Add modules → Android SDK & NDK |
| `Gradle build failed` | Corrupt Gradle cache or missing JDK | Delete `Library/`, reinstall the OpenJDK module, rebuild |
| `IL2CPP` build fails | IL2CPP module missing | Add the **Android Build Support** module with IL2CPP |
| App installs but is black | Camera missing in the scene | **Skybound → Rebuild Game Scene**, rebuild |
| Install fails with `INSTALL_FAILED_UPDATE_INCOMPATIBLE` | Different signing key from an earlier build | `adb uninstall com.shuraimk.skybound`, install again |
| Touch does nothing | An overlay or another app is capturing touches | Close it; test on the device, not in the Editor |

## Build size expectations

A release AAB with this project is a few tens of MB — the art and audio are generated at
runtime, so there are no asset bundles. The biggest contributor is the Unity runtime itself.
If size matters, turn on **Player Settings → Publishing Settings → Split Application Binary**
for the AAB and strip the engine code you do not use (Managed Stripping Level: Medium).
