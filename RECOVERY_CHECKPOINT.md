# Project Statue recovery checkpoint

Updated December 8, 2026 EST. WSL `/home/rahuljha/project/water-sort` is authoritative. Native Unity uses `C:\Users\ASUS\source\water-sort` via `/mnt/c/Users/ASUS/source/water-sort`. The unchanged Android artifacts come from `bf61dad`.

| Item | State |
|---|---|
| Last completed | Q02 Unity layout and lifecycle verification at `50bb421`. 19 Play Mode cases passed. Q02's automated Android journey is implemented and launcher-verified at `c40a7e3`. F03's unsigned iOS Xcode project export and static verification passed at `c0a680b`. |
| Current | The Android emulator journey awaits SDK terms and an ARM64-capable guest. The 1024-pixel QA icon fix was verified in the refreshed iOS Xcode export. |
| Next | Follow the [Android emulator runbook](docs/engineering/ANDROID_EMULATOR.md) to complete the official SDK setup and run the journey against the existing verified APK. Physical device connection and founder gameplay are deferred to final QA. |
| Files | `Assets/Tests/PlayMode/VisualEvidenceUnityTests.cs`, `scripts/android_smoke.py`, `scripts/tests/test_android_smoke.py`, the emulator runbook, status and verification reports. No runtime source or asset change. |
| Android artifacts | `Builds/Statue-dev.apk` SHA-256 `16edc263cfa761a70e703ed55affe1790681c9a56cf17dffebcaca5754a64869`. Private unsigned non-development AAB SHA-256 `0ffb04cb587801f70f7974cef0286591d31bb3e6509c1b1bf3e4909164d6a8be`. Both fingerprints were rechecked. [Package evidence and AAB path](reports/android-release-candidate-audit.md) |
| Tests and evidence | 19 native Play Mode, 63 prior native Edit Mode, 61 prior portable NUnit, 15 prior content and 38 current launcher, sync, package and harness tests. The native Unity tour generated eight current screenshots. The real ADB preflight exited 1 and stopped before install because no emulator was online. [Exact scope and logs](reports/android-emulator-verification.md) |
| Processes | Windows Unity Play Mode and iOS export exited 0. ADB lists no target. No editor, emulator or Gradle process is active. |
| Final QA and approval | Physical touch, actual haptics, battery, heating and hardware-specific performance remain final QA. The unsigned Windows iOS export and icon inspection passed. Xcode compilation and iOS device testing need Apple tooling. IP, public branding, signing and distribution require founder review. |

## Exact resume action

1. Verify the local Git and native state with `python3 scripts/sync-unity.py check` in WSL.
2. After the Android SDK terms are recorded, launch the disposable API 36 virtual device and verify `adb devices -l` and `ro.product.cpu.abilist`. Use the exact `scripts/android_smoke.py` command in the [emulator runbook](docs/engineering/ANDROID_EMULATOR.md) and a fresh evidence folder.
3. Inspect the actual installed-game results, screenshots, logs and preserved save. Record pass or fail in [STATUS](STATUS.md) and the [emulator verification report](reports/android-emulator-verification.md). Repeat unverified cases only when the environment or code changes.
4. For iOS, use the [verified Xcode project](reports/ios-project-verification.md) and the [iOS runbook](docs/release/IOS_PUBLISHING.md) for the separate macOS compile, signing and installation checks.
