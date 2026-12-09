# Project Statue recovery checkpoint

Updated December 8, 2026 EST. WSL `/home/rahuljha/project/water-sort` is authoritative. The native Windows Unity checkout is `C:\Users\ASUS\source\water-sort`. Both checkouts use `main`. The approved GitHub collaboration repository is `rahuljha-07/learning`. The onboarding snapshot `040aa24` was verified from a fresh GitHub clone with 15 content tests, replay of all 100 stored solutions and a passing hosted content workflow. See [START_HERE.md](START_HERE.md) for installation, or the [GitHub Actions run](https://github.com/rahuljha-07/learning/actions/runs/48211836823) for CI. [Synchronization](docs/engineering/UNITY_SYNC.md)

| Item | State |
|---|---|
| Last completed | Q02 Android emulator install and runtime slice passed against the refreshed Android APK. F04 standalone StudioCore consumer passed. F03 refreshed unsigned AAB, Windows iOS project export and private iOS archive verification passed for their exact artifacts. |
| Current | Independent private candidate implementation and verification are ready for comprehensive founder review. See the detailed [delivery report](reports/RELEASE_CANDIDATE_DELIVERY.md) and [requirements audit](reports/final-requirements-audit.md). |
| Next | F03 approved macOS build and physical platform QA, Q02–Q04 representative device acceptance, R02 moderated play and R03 legal/brand review. P02 production identity, signing and store preparation require founder decisions. |
| Files | `Assets/StudioCore/Runtime/Services.cs`, entitlement tests and Editor-only fixture at `67b79a4`. `scripts/android_smoke.py`, harness tests and emulator runbook at `5a4917a`. `scripts/ios-cloud-compile.sh` and cloud handoff at `4901e59`. Status, decisions, plan, context, audit and verification reports record the candidate evidence. |
| Android artifacts | Verified installed `Builds/Statue-dev.apk` at `c098723`, SHA-256 `dc97e2a3fda176c5bba5e5cbca20777a59b08d227552d4918647924a8f3d62c1`. Verified unsigned `launcher-release.aab` at `5a4917a`, SHA-256 `1873984455c5efff0fa0ee83ccc8546e47be9501ef2d1deb450fe092ce21c122`. [Paths and package checks](reports/android-release-candidate-audit.md) |
| iOS artifacts | Verified unsigned export at `cb7b87b` and archive under `Builds/iOSCloudHandoff/1-20261209-020431736`. Archive SHA-256 `a5677427d60b3d2c923d54181715f17a9c0785b7119d307c537dd2e24ced3290`. Three transport checks and six restored export checks passed. [Export and handoff evidence](reports/ios-project-verification.md) |
| Tests | 68 Unity Edit Mode, 19 Unity Play Mode, 61 prior portable NUnit, 5 standalone StudioCore, 15 Python content, and 42 launcher, sync, package and harness tests passed. The 100 accepted levels retain their original fingerprint. Actual Android touch, lifecycle, offline win and reward, accessibility settings, inventory, reef and three resolutions passed. [Runtime evidence](reports/android-emulator-verification.md) |
| Processes | The API 36 guest `Statue_API_36` shut down with its QA save retained. Unity, Gradle and archive jobs completed. Native logs and evidence remain in ignored `reports/` and `Builds/` paths. |
| Outstanding | Mac/Xcode device compilation and later approved signing, physical Android and iOS QA, hardware touch/audio/vibration, battery, heating, memory and frame timing, legal/privacy/brand clearance, and founder and moderated play. Option C remains in force. |

## Exact resume action

1. From WSL run `python3 scripts/sync-unity.py check`. Use the current hashes and known verification scopes in the [delivery report](reports/RELEASE_CANDIDATE_DELIVERY.md).
2. For founder review, open the recorded Windows player or start the existing Android guest in windowed mode with the [emulator runbook](docs/engineering/ANDROID_EMULATOR.md). Build or rerun only when a source change or targeted regression calls for fresh evidence.
3. Once the founder approves a private macOS host, transfer the four verified files and run the unsigned compile command in the [cloud handoff](docs/release/IOS_CLOUD_BUILD.md). Return the Xcode log and result bundle. Keep distribution and device signing under founder control.
4. After approval for representative devices, follow the [device matrix](docs/release/DEVICE_TEST_MATRIX.md). Record the exact build, OS/device, observed performance, issue reproductions and any approved changes.
