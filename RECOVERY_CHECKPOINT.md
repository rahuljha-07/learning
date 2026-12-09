# Project Statue recovery checkpoint

Updated December 8, 2026 EST. WSL `/home/rahuljha/project/water-sort` is authoritative. Native Unity uses `C:\Users\ASUS\source\water-sort` via `/mnt/c/Users/ASUS/source/water-sort`. The retained Android baseline artifacts come from `bf61dad`. The current development APK was refreshed at `c098723`.

| Item | State |
|---|---|
| Last completed | Q02 Unity layout and lifecycle verification at `50bb421`. 19 Play Mode cases passed. Q02's automated Android journey is implemented and launcher-verified at `c40a7e3`. F03's unsigned iOS Xcode project export and static verification passed at `c0a680b`. |
| Current | Q02 live Android QA. SDK Manager completed the isolated emulator and API 36 Google APIs x86_64 image install. WHPX passed, and AVD Manager created `Statue_API_36`. The booted API 36 guest advertises ARM64 compatibility. Install and launch worked. The smoke runner now waits for both Unity scene readiness and a rendered board, acknowledges the system full-screen prompt and reads the QA journal through the guest's ADB shell. |
| Next | Finish the [automated journey](docs/engineering/ANDROID_EMULATOR.md) against the refreshed verified APK. Then export and assemble the unsigned QA AAB and refresh the Xcode export. Physical device connection and founder gameplay are deferred to final QA. |
| Files | `Assets/Tests/PlayMode/VisualEvidenceUnityTests.cs`, `scripts/android_smoke.py`, `scripts/tests/test_android_smoke.py`, the emulator runbook, status and verification reports. `67b79a4` added the disabled shared entitlement restore contract. |
| Android artifacts | `Builds/Statue-dev.apk` SHA-256 `dc97e2a3fda176c5bba5e5cbca20777a59b08d227552d4918647924a8f3d62c1`. Private unsigned non-development AAB SHA-256 `0ffb04cb587801f70f7974cef0286591d31bb3e6509c1b1bf3e4909164d6a8be`. Both fingerprints were rechecked. [Package evidence and AAB path](reports/android-release-candidate-audit.md) |
| Tests and evidence | 19 native Play Mode, 68 native Edit Mode at `67b79a4`, 61 prior portable NUnit, 15 prior content and 38 launcher, sync, package and harness tests, and 5 standalone StudioCore consumer checks. The native Unity tour generated eight current screenshots. Actual package install, rendered screens and saved moves confirmed. A run reached undo and exposed a race between input and journal reads. The corrected journey uses bounded state waits and its evidence is being captured. [Exact scope and logs](reports/android-emulator-verification.md) |
| Processes | SDK Manager completed. The AVD boot and ADB startup probes use native logs `reports/Statue_API_36.stdout.log` and `reports/Statue_API_36.stderr.log`. Native APK build and package inspection exited 0. The guest is online as `emulator-5564`. The active journey writes native `reports/android-emulator-candidate-ready.log` and `Builds/AndroidEmulatorSmoke-Candidate-Ready`. |
| Final QA and approval | Physical touch, actual haptics, battery, heating and hardware-specific performance remain final QA. The unsigned Windows iOS export and icon inspection passed. Xcode compilation and iOS device testing need Apple tooling. IP, public branding, signing and distribution require founder review. |

## Exact resume action

1. Verify the local Git and native state with `python3 scripts/sync-unity.py check` in WSL.
2. With the installed packages, launch the disposable API 36 virtual device and verify `adb devices -l` and `ro.product.cpu.abilist`. Use the exact `scripts/android_smoke.py` command in the [emulator runbook](docs/engineering/ANDROID_EMULATOR.md) and a fresh evidence folder.
3. Inspect the actual installed-game results, screenshots, logs and preserved save. Record pass or fail in [STATUS](STATUS.md) and the [emulator verification report](reports/android-emulator-verification.md). Repeat unverified cases only when the environment or code changes.
4. For iOS, use the [verified Xcode project](reports/ios-project-verification.md) and the [iOS runbook](docs/release/IOS_PUBLISHING.md) for the separate macOS compile, signing and installation checks.
