# First Unity play and Android build on Windows

The founder approved resuming after the [December 8 audit](../../reports/project-status-audit-2026-12-08.md). Run Unity against committed snapshots of the authoritative WSL repository.

## Setup

1. Open **Unity Hub** from Windows Start under your usual Windows account. Hub 4.0.2 is installed. Sign in yourself with a Unity ID and check **Settings > Licenses**. Unity Personal activates on sign-in for eligible users. For an organization license, have its administrator assign the seat. [Install Hub on another workstation](https://docs.unity.com/en-us/hub/install-hub-win-mac) · [Unity licensing](https://docs.unity.com/en-us/hub/manage-license)
2. In Hub, find the exact project pin, [Unity 6000.3.30f1 LTS for Windows x64](https://unity.com/releases/editor/whats-new/6000.3.30f1), under **Installs**. Install it if absent. Select **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** for that editor, then review and accept the module terms if you agree. For an existing installation, use **Installs > 6000.3.30f1 > Add modules**. Keep the Unity-managed tools in **Preferences > External Tools**. [Android module installation](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup/install-dependencies)
3. Use the separate checkout at `%USERPROFILE%\source\water-sort` in Unity Hub. The original WSL checkout stays available for portable tests and editing. Use one checkout at a time for scene, settings and metadata changes. A native Windows folder keeps Unity, its asset importer and Android tooling on NTFS. The Windows app can run Codex in PowerShell. The existing WSL Codex session can already invoke Windows commands and inspect the native checkout through `/mnt/c`. [Microsoft filesystem guidance](https://learn.microsoft.com/en-us/windows/dev-environment/wsl-interop) · [Codex on Windows](https://learn.chatgpt.com/docs/windows/windows-app)

## Import and run tests from the existing WSL session

Close any Editor window using this project before running batch commands. Run the following in WSL. Substitute the actual Hub install location if it differs.

```bash
statue_windows_home=$(wslpath -u "$(/mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe -NoProfile -NonInteractive -Command '$env:USERPROFILE' | tr -d '\r')")
cd "$statue_windows_home/source/water-sort"
export UNITY_EDITOR='/mnt/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe'
python3 scripts/unity.py version &&
python3 scripts/unity.py init &&
python3 scripts/unity.py test &&
python3 scripts/unity.py play
```

The launcher passes Windows paths for the project, logs and results when WSL launches `Unity.exe`. You can also run the same launcher from native PowerShell with Python 3.10+ and a Windows `UNITY_EDITOR` path. The Windows Python launcher currently finds no installed interpreters. Using WSL Python avoids that extra installation. [Unity CLI](https://docs.unity.com/en-us/engine/6000.3/manual/unity-editor/command-line-arguments/editor)

Read `reports/init.log` for compilation, licensing and package errors. Capture the exact editor, imported `Packages/packages-lock.json`, new Unity `.meta` files and generated project settings. If the minimal project cannot import, use the same editor to create an empty 2D project in a separate temporary folder. Compare its generated settings and copy only the missing required files into the Windows checkout. Keep the project manifest and existing assets. Edit Mode and Play Mode each require fresh NUnit results with a positive pass count and zero failures. The launcher stores them in `reports/editmode.xml` and `reports/playmode.xml`.

## Open and play the actual scene

Open the Windows checkout in Unity Hub with `6000.3.30f1`. If the scene has yet to be created, use **Statue > Initialize starter scene**. Open `Assets/Scenes/WaterSort.unity` from the Project window and click **Play**. The game creates its canvas at runtime.

- Start at level 1 with fresh local progress. Tap tube 1 and then tube 2 to check that the invalid pour leaves the board intact. Use **Hint**, make a legal pour, then use **Undo**. The level 1 solution is 1→3, 2→3, 1→2.
- If taps fail, check **Edit > Project Settings > Player > Other Settings > Active Input Handling**. The starter uses `StandaloneInputModule` and needs the legacy Input Manager or Both. Restart the Editor if it prompts for the change.
- Confirm the stream, tilt, liquid fill and final board align. Check that taps during a pour do not advance the board again. Toggle reduced motion and sound in Settings.
- Solve once and confirm exactly 10 coins. Close and reopen the game and verify the solved board and reward persist. Inspect clipping and legibility in the portrait Game view. Record the Game view size and any visual defects.

## Build and install the development APK

Close Unity before the batch build. In the same WSL terminal and Windows checkout, run `python3 scripts/unity.py android`. Check the exit code, `reports/android.log` and the new `Builds/Statue-dev.apk`. This is the local development build. The launcher does not create a store release.

On the Android phone, enable Developer options and USB debugging, connect it with a data cable and accept the host trust prompt. In native PowerShell, run:

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
$adb = Join-Path (Split-Path $unity) 'Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
$apk = Join-Path $env:USERPROFILE 'source\water-sort\Builds\Statue-dev.apk'
& $adb devices -l
```

When the intended phone is listed as `device`, run `& $adb -s '<serial from the device list>' install $apk`. For `unauthorized`, unlock the device and accept the prompt. If no device appears, check USB debugging, cable and any required Windows OEM driver. Launch the game and repeat the level 1 flow on the phone. Also verify background and resume, relaunch after force-stop, audio settings and airplane-mode play. Record device model, OS, Unity version, APK hash and any failures in STATUS and the local test report. [Android device setup](https://developer.android.com/studio/run/device)

## Gates after the first APK

| Work | What opens the gate |
|---|---|
| F03 iOS smoke | Use a Mac with the approved editor, iOS Build Support and compatible Xcode. Run the local iOS export, then test on an iPhone using founder-managed device signing. |
| R02 reef preference and G04/G07 | Run the existing moderated A/B protocol and a hands-on retail comparison. Record observed comprehension and preferences before choosing the production reef scope. [Prototype setup](../../reports/reef-playtest-wsl-2026-12-08.md) |
| R03 and P02 | Founders and counsel review ownership, branding, asset provenance and any relevant IP. Founders separately approve platform accounts, signing and submission. |
| Q02/Q03/Q04 | Run the full device and accessibility matrix on the finished flows. Review privacy disclosures, profile representative devices, and verify release artifacts exclude test/debug features. |
| Q05 | The content gate runs locally. A founder-approved private remote and runner are required to gather remote CI evidence. |
| P01/P03/B01 | Privacy, distribution and cohort plans precede external testing. Remote services, acquisition spend and external rollout need separate founder approval. Live monetization remains deferred. |
