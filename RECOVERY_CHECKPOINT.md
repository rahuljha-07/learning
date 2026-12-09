# Project Statue recovery checkpoint

Updated December 8, 2026 EST. WSL `/home/rahuljha/project/water-sort` is authoritative. Native Unity uses `C:\Users\ASUS\source\water-sort` via `/mnt/c/Users/ASUS/source/water-sort`. The unchanged Android artifacts come from `bf61dad`.

| Item | State |
|---|---|
| Last completed | Q02 Unity layout and lifecycle verification at `50bb421`. 19 Play Mode cases passed. Q02's automated Android journey is implemented and launcher-verified at `c40a7e3`. F03's unsigned iOS Xcode project export and static verification passed at `c0a680b`. |
| Current | Q02 live Android QA. SDK Manager completed the isolated emulator and API 36 Google APIs x86_64 image install. WHPX passed, and AVD Manager created `Statue_API_36`. The first boot rejected an isolated SDK without platform-tools. The existing Unity platform-tools are being reused for the retry. |
| Next | Boot the existing disposable guest, check its supported ABIs and run the [automated journey](docs/engineering/ANDROID_EMULATOR.md) against the existing verified APK. Physical device connection and founder gameplay are deferred to final QA. |
| Files | `Assets/Tests/PlayMode/VisualEvidenceUnityTests.cs`, `scripts/android_smoke.py`, `scripts/tests/test_android_smoke.py`, the emulator runbook, status and verification reports. `67b79a4` added the disabled shared entitlement restore contract. |
| Android artifacts | `Builds/Statue-dev.apk` SHA-256 `16edc263cfa761a70e703ed55affe1790681c9a56cf17dffebcaca5754a64869`. Private unsigned non-development AAB SHA-256 `0ffb04cb587801f70f7974cef0286591d31bb3e6509c1b1bf3e4909164d6a8be`. Both fingerprints were rechecked. [Package evidence and AAB path](reports/android-release-candidate-audit.md) |
| Tests and evidence | 19 native Play Mode, 68 native Edit Mode at `67b79a4`, 61 prior portable NUnit, 15 prior content and 38 launcher, sync, package and harness tests, and 5 standalone StudioCore consumer checks. The native Unity tour generated eight current screenshots. The real ADB preflight exited 1 and stopped before install because no emulator was online. [Exact scope and logs](reports/android-emulator-verification.md) |
| Processes | SDK Manager completed. The AVD boot and ADB startup probes use native logs `reports/Statue_API_36.stdout.log` and `reports/Statue_API_36.stderr.log`. The synchronized native checkout at `c098723` is building the updated development APK. The retained `bf61dad` APK sits under `Builds/AndroidEmulatorInputs/bf61dad` for the first emulator run. |
| Final QA and approval | Physical touch, actual haptics, battery, heating and hardware-specific performance remain final QA. The unsigned Windows iOS export and icon inspection passed. Xcode compilation and iOS device testing need Apple tooling. IP, public branding, signing and distribution require founder review. |

## Exact resume action

1. Verify the local Git and native state with `python3 scripts/sync-unity.py check` in WSL.
2. With the installed packages, launch the disposable API 36 virtual device and verify `adb devices -l` and `ro.product.cpu.abilist`. Use the exact `scripts/android_smoke.py` command in the [emulator runbook](docs/engineering/ANDROID_EMULATOR.md) and a fresh evidence folder.
3. Inspect the actual installed-game results, screenshots, logs and preserved save. Record pass or fail in [STATUS](STATUS.md) and the [emulator verification report](reports/android-emulator-verification.md). Repeat unverified cases only when the environment or code changes.
4. For iOS, use the [verified Xcode project](reports/ios-project-verification.md) and the [iOS runbook](docs/release/IOS_PUBLISHING.md) for the separate macOS compile, signing and installation checks.
