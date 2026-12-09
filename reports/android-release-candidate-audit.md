# Mobile release-candidate audit

Source baseline `b2825cb` was clean and identical in WSL and Windows. The plan was traced through the current requirements, presentation, domain and StudioCore source, verification ledger and release checklist.

| Plan area and IDs | Implementation and current hardening |
|---|---|
| Research and IP R01–R03 | Archive and original comparator work are recorded. Source and art provenance can be reviewed independently. Moderated comparison, trademark, ownership and founder/legal decisions remain human gates. |
| Foundation F01–F04 | The pinned Editor, generated settings, package lock and shared code are in the synchronized repo. Android toolchain is newly verified. APK and the private non-development AAB both passed. Windows Xcode project export uses iOS Build Support. Xcode compilation and iOS device testing require a Mac. Option C adapters and mocks are covered by tests and build inventory. |
| Rules and content G01–G03/G06 | 100 accepted original layouts and stored solutions are preserved. Determinism, undo, restart, hint and idempotent wins have actual portable and Unity coverage. Device responsiveness and observed difficulty remain separate. |
| UI and feedback G04/G05/Q03 | The eight prior screenshots showed a working stream, readable larger text, and opportunities for prompt proximity, disabled/control hierarchy, touch targets and reef discovery. The updated visual exercise checks those conditions with real Unity rendering. Device cutout, native touch, vibration, listening and accessibility assistive technologies remain separate. |
| Progression and economy G07/E01/E02 | Played story, Daily, reef acquisition and placement in Unity. Added independent end-to-end story earnings for all nine collectibles and sites, Daily rotation and date-specific reward coverage. Human economy and retention hypotheses remain open. |
| Save S01/S02 | Isolated atomic slots and legacy migration are verified. A torn current slot header could hide its valid companion. Portable red/green regression recorded. Device lifecycle, background, force-stop and update recovery remain acceptance items. |
| Testing and release safety Q01–Q05 | Automated portable/Unity and desktop build evidence exists. Current hardening adds a raycast pointer exercise, portrait regression and Android package inspection. Remote content CI still has no authorized repo. Device-grade performance and app permissions are verified on their exact artifacts only. |
| Distribution and business P01–P03/B01–B03 | The private Option C plan is documented. Permanent IDs, signing, accounts, store media and submission depend on founder clearance. Paid marketing, external telemetry, monetization and second game remain approval or business outcome gates. |

## Android foundation

The pinned Windows Unity 6000.3.30f1 version check passed. Native `AndroidPlayer` contains the SDK, NDK `27.2.12479018` (r27c), and Temurin OpenJDK `17.0.21+9`. ADB `37.0.1`, Build Tools `36.0.0` and cmdline tools `21.0` are installed. The SDK exposes Android platforms 34, 35, 36 and 37.0. The actual APK manifest reported minimum API 25 and target API 36.

The first build command is `python3 scripts/unity.py android` from the synchronized native checkout with the pinned executable. It checks the accepted 100-puzzle catalog and uses development IL2CPP ARM64 output. `adb.exe devices -l` listed no device. In a separate user-level SDK root the Android emulator install was skipped because SDK Manager requested a license acceptance it had no record of. The installed Unity toolchain and optional emulator are separate.

## Baseline APK result

The initial Windows Unity ARM64 IL2CPP development build at `b2825cb` exited 0. The packaged APK is 20,525,575 bytes. AAPT2 identified `com.projectstatue.qa.watersort` 0.1.0 (1), minimum API 25, target and compile API 36, and the Unity GameActivity launcher. APK signature scheme v2 verified against the SDK's Android Debug certificate. The SDK 16 KB ZIP check and a direct check of all six native ELF load alignments passed. The manifest is debuggable and declares internet permission for this development build, vibration and its private dynamic receiver permission. The checked billing and advertising-ID permissions are absent. SHA-256 `35c43be90c1e437513121d32365aaa7d130d7195a35a8b471edcfcd15390754c`.

Preserved native evidence under `Builds/verification-baseline/Statue-dev-b2825cb.apk` and `reports/android-b2825cb.log`. `0a01400` captures the Unity-generated IL2CPP project defaults and empty Android icon slots. The temporary saved application ID override was removed before capture. Raw build output and Unity Android scratch remain ignored.


## Hardened source, UI and toolchain

- `3103e9f` fixes recovery from a malformed or torn save journal header. The new regression reproduced the invalid-slot failure before the fix and passed afterward. Recognized future versions still prevent writes. Daily rotation, date-specific rewards and the full nine-item story-only economy have portable coverage.
- `f897fb9` groups the board with its tutorial, improves action spacing and main touch sizes, labels reef sites and uses readable settings state indicators. Native Play Mode passed **18/18** at `c5f11dc`. The run exercised Unity raycast dispatch, a locked pour, undo, save behavior and the portrait flow. Checked all eight new 450×800 Unity-rendered captures in `Builds/VisualEvidence`. The earlier capture set is retained under `Builds/verification-baseline/visual-b2825cb`.
- Native Edit Mode passed **63/63** at `bf61dad`. Both Unity suites had no failures or skips. Verification logs are `reports/play.log`, `reports/playmode.xml`, `reports/test.log` and `reports/editmode.xml` in the native checkout. The latest portable result was **61/61**. Python passed **15** content and **25** launcher, sync and package checks. All 100 story puzzles replayed and the catalog fingerprint is unchanged.
- On recovery, the installed OpenJDK runtime, NDK clang and SDK AAPT2 all executed their version checks. The SDK's native ADB showed zero attached devices. Independently verified the retained first APK with the current verifier, including all six ELF libraries and 16 KB ZIP alignment.
- Unity built the private non-development Gradle export at `bf61dad` in `Builds/AndroidBundleCheck/1-20261208-161850065`. The log confirms the catalog and Option C release guards. The export launcher has the temporary package ID and version and had no remaining signing reference. The first Gradle run reached release compilation and packaging, then stopped at release annotation extraction because offline mode lacked `com.android.tools.lint:lint-gradle:32.1.1`. The later retry uses normal dependency resolution on the same export. Two generated merged release manifests requested vibration and a private receiver permission only.


## Verified hardened Android binaries

All artifacts below were built from synchronized `bf61dad` before iOS-only changes. Results are stored in the native checkout. Retrying with normal dependency resolution recovered `:launcher:bundleRelease` from the missing lint dependency. This retained the same Gradle export, completed the release lint tasks and exited 0 in 1m 57s. Full logs are `reports/android-bundle-gradle-online.log`, `reports/android-apk-verification.log`, and `reports/android-aab-verification.log`.

| Check | Development APK | Non-development QA AAB |
|---|---|---|
| Path | `Builds/Statue-dev.apk` | `Builds/AndroidBundleCheck/1-20261208-161850065/launcher/build/outputs/bundle/release/launcher-release.aab` |
| Identity, version and ABI | `com.projectstatue.qa.watersort`, 0.1.0 (1), ARM64 | `com.projectstatue.qa.bundlecheck`, 0.1.0 (1), ARM64 |
| Actual size | 21,280,396 bytes | 14,655,028 bytes |
| SHA-256 | `16edc263cfa761a70e703ed55affe1790681c9a56cf17dffebcaca5754a64869` | `0ffb04cb587801f70f7974cef0286591d31bb3e6509c1b1bf3e4909164d6a8be` |
| Manifest and signing | API 25 minimum, API 36 target, debuggable. SDK Android Debug certificate verified by apksigner v2. Development tooling requests internet permission. | API 25 minimum, API 36 target, non-debuggable and unsigned. Bundletool 1.18.3 validated the archive and manifest. Permissions are vibration and a package-private receiver only. |
| 16 KB alignment | ZIP alignment passed and all six ARM64 ELF binaries checked. | Bundle config requests 16 KB ZIP alignment for generated APKs and all six ARM64 ELF binaries checked. |
| Compiled content | Parsed IL2CPP metadata v39's image table. 27 managed images, with the four expected Statue assemblies. Checked test, monetization and analytics assemblies are absent. | Same 27-image check. Unity release and catalog guards passed at export. |
| Launcher art | 12 adaptive PNG layers across Android densities, with opaque background and transparent foreground. | Same icon check from the packaged AAB. |

The artifacts have approved internal identities. Device installation, touch, offline play, audio, haptics, process interruptions, cold startup, memory and thermal behavior still require runtime tests on an available Android target. The provisional public store workflow requires an approved identity and founder-controlled release signing.


## iOS preparation on Windows

Unity's pinned Windows release manifest lists the iOS Build Support module. The downloaded Windows installer matched the published size and integrity value, and Windows Authenticode verified Unity Technologies SF. PowerShell `Start-Process` exited 1 with “The operation was canceled by the user” after the elevation prompt. The `iOSSupport` folder is still absent. No installer or editor job remains active.

The synchronized `fc86e89` source permits Windows and macOS Xcode project export, including a non-development private project check with a separate QA bundle identifier. The launcher regression exercised WSL path translation and iOS target dispatch. The final Python suite passed **26** launcher, sync and package verifier checks. No Xcode project or native iOS binary was produced. Windows export needs the module. Compilation, signing and installation need macOS/Xcode and the appropriate device. [Pinned Unity module listing](https://unity.com/releases/editor/whats-new/6000.3.30f1) · [Unity iOS build workflow](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process)

## Refreshed Android review artifacts

Built December 8, 2026 EST. Both paths are relative to the clean native checkout used for the snapshot. The earlier `bf61dad` APK is retained under `Builds/AndroidEmulatorInputs/bf61dad/Statue-dev.apk`, and its unsigned bundle remains in its original export directory.

| Artifact | Development APK | Unsigned release-check AAB |
|---|---|---|
| Source | `c098723` | `5a4917a` |
| Path | `Builds/Statue-dev.apk` | `Builds/AndroidBundleCheck/1-20261209-015757185/launcher/build/outputs/bundle/release/launcher-release.aab` |
| Size | 24,920,869 bytes | 14,656,515 bytes |
| SHA-256 | `dc97e2a3fda176c5bba5e5cbca20777a59b08d227552d4918647924a8f3d62c1` | `1873984455c5efff0fa0ee83ccc8546e47be9501ef2d1deb450fe092ce21c122` |
| Manifest | `com.projectstatue.qa.watersort`, development, version 0.1.0 (1), API 25 minimum and 36 target. Android SDK debug signature v2. | `com.projectstatue.qa.bundlecheck`, non-debuggable, unsigned, version 0.1.0 (1), API 25 minimum and 36 target. |
| Permissions | Internet for Unity development tooling, vibration and the package's nonexported receiver permission. | Vibration and the package's nonexported receiver permission. |
| Native and content checks | ZIP 16 KB alignment, six 16 KB-compatible ARM64 ELF files, 27 IL2CPP images, four expected game/shared assemblies, 12 adaptive icon PNGs. | Bundletool 16 KB request, six 16 KB-compatible ARM64 ELF files, 27 IL2CPP images, four expected game/shared assemblies, 12 adaptive icon PNGs. |
| Runtime status | Installed and passed the API 36 emulator journey and supplemental offline Daily and accessibility checks. | Validated by pinned bundletool 1.18.3. Physical release runtime acceptance follows authorized signing. |

Native Unity `python3 scripts/unity.py android` and `python3 scripts/unity.py android-bundle-check` exited 0. The generated project assembled with Gradle 9.3.1 `--offline --no-daemon --console=plain --max-workers=3 :launcher:bundleRelease`. The command exited 0 in **4m 47s** with 88 tasks executed, including release lint. Gradle warned about deprecated options and rewriting SDK metadata under Program Files. Bundletool verified output contents and confirmed it has no signature entries. Both package inspections excluded billing and advertising-ID permissions. The release bundle also excludes internet. Parsed IL2CPP image tables exclude checked test and monetization or analytics assemblies.

Raw evidence is in native `reports/android-candidate-launcher.log`, `reports/android-candidate-apk-verification.log`, `reports/android-candidate-bundle-launcher.log`, `reports/android-candidate-aab-gradle.log`, `reports/android-candidate-aab-verification.log` and `reports/android-candidate-compiled-content.log`. [Emulator evidence](android-emulator-verification.md)
