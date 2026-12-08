# Project Statue recovery checkpoint

Updated December 8, 2026 EST. WSL `/home/rahuljha/project/water-sort` is authoritative. Native Unity uses `C:\Users\ASUS\source\water-sort` via `/mnt/c/Users/ASUS/source/water-sort`. The last Android source snapshot was `bf61dad`. The iOS export launcher and Editor entry points are at `fc86e89`.

| Item | State |
|---|---|
| Last completed | F03/Q04 Android packaging. The hardened ARM64 development APK and unsigned, non-development QA AAB were built and independently verified. |
| Current | F03 iOS project export. The signed Windows iOS Build Support installer requested elevation. Windows returned “The operation was canceled by the user,” and the module remains absent. |
| Next | When `Editor/Data/PlaybackEngines/iOSSupport` exists, run the native `ios-project-check` and inspect the resulting Xcode project. To unblock it, add **iOS Build Support** to Unity 6000.3.30f1 in Windows Hub. |
| Modified files | The main game and save hardening are `3103e9f` and `f897fb9`. Android packaging and artwork are `c5f11dc` and `bf61dad`. iOS Windows export preparation is `fc86e89`. This checkpoint, status, delivery, device matrix and package verification reports contain the recovery instructions and evidence. |
| Android artifacts | `Builds/Statue-dev.apk` has SHA-256 `16edc263cfa761a70e703ed55affe1790681c9a56cf17dffebcaca5754a64869`. `Builds/AndroidBundleCheck/1-20261208-161850065/launcher/build/outputs/bundle/release/launcher-release.aab` has SHA-256 `0ffb04cb587801f70f7974cef0286591d31bb3e6509c1b1bf3e4909164d6a8be`. Both are API 25 minimum, API 36 target and ARM64. The AAB is unsigned, non-debuggable and excludes internet, billing and advertising-ID permissions. |
| Editor and portable tests | Native 63 Edit Mode and 18 Play Mode, portable 61 NUnit, 15 Python content and 26 launcher/sync/package cases passed. All 100 original story solutions replayed. Inspected all eight improved portrait captures under native `Builds/VisualEvidence`. |
| Running processes | Android Unity and Gradle jobs exited 0. SDK ADB started its idle server and listed no device. The iOS install request exited 1 after UAC cancellation. No Unity, Gradle or installer process remains active. |
| Blockers | Windows Hub iOS module installation with elevation, macOS/Xcode for compilation, authorized physical devices or an approved Android emulator for runtime QA, founder IP and brand clearance and release approval. |

## Exact next action

1. Use **Unity Hub → Installs → 6000.3.30f1 → Add modules → iOS Build Support**. The staged signed installer is under native `Builds/Tooling`. Confirm the module folder exists before starting Unity.
2. Run `python3 scripts/sync-unity.py check` in WSL. In the native checkout, set `UNITY_EDITOR` to `/mnt/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe` and run `python3 scripts/unity.py ios-project-check`. Check native `reports/ios-project-check.log`, the catalog and release guards, and `Builds/iOSProjectCheck` for the new project. Use the [iOS runbook](docs/release/IOS_PUBLISHING.md) for Info.plist, privacy manifest and unsigned project settings checks, then reconcile generated Unity settings.
3. Run [device QA](docs/release/DEVICE_TEST_MATRIX.md) when an authorized Android device or emulator is available. Use macOS/Xcode for iOS compilation and founder-managed signing. Platform acceptance and representative performance measurements remain separate from the verified binary checks.

The [mobile verification report](reports/android-release-candidate-audit.md) preserves commands, build results and limitations. [STATUS](STATUS.md) remains the authoritative task tracker.
