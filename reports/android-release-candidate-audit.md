# Mobile release-candidate audit

Source baseline `b2825cb` was clean and identical in WSL and Windows. The plan was traced through the current requirements, presentation, domain and StudioCore source, verification ledger and release checklist.

| Plan area and IDs | Implementation and current hardening |
|---|---|
| Research and IP R01–R03 | Archive and original comparator work are recorded. Source and art provenance can be reviewed independently. Moderated comparison, trademark, ownership and founder/legal decisions remain human gates. |
| Foundation F01–F04 | The pinned Editor, generated settings, package lock and shared code are in the synchronized repo. Android toolchain is newly verified. APK and non-development Gradle/AAB checks are in progress. Native iOS export and testing require a Mac. Option C adapters and mocks are covered by tests and build inventory. |
| Rules and content G01–G03/G06 | 100 accepted original layouts and stored solutions are preserved. Determinism, undo, restart, hint and idempotent wins have actual portable and Unity coverage. Device responsiveness and observed difficulty remain separate. |
| UI and feedback G04/G05/Q03 | The eight prior screenshots showed a working stream, readable larger text, and opportunities for prompt proximity, disabled/control hierarchy, touch targets and reef discovery. The updated visual exercise checks those conditions with real Unity rendering. Device cutout, native touch, vibration, listening and accessibility assistive technologies remain separate. |
| Progression and economy G07/E01/E02 | Played story, Daily, reef acquisition and placement in Unity. Added independent end-to-end story earnings for all nine collectibles and sites, Daily rotation and date-specific reward coverage. Human economy and retention hypotheses remain open. |
| Save S01/S02 | Isolated atomic slots and legacy migration are verified. A torn current slot header could hide its valid companion. Portable red/green regression recorded. Device lifecycle, background, force-stop and update recovery remain acceptance items. |
| Testing and release safety Q01–Q05 | Automated portable/Unity and desktop build evidence exists. Current hardening adds a raycast pointer exercise, portrait regression and Android package inspection. Remote content CI still has no authorized repo. Device-grade performance and app permissions are verified on their exact artifacts only. |
| Distribution and business P01–P03/B01–B03 | The private Option C plan is documented. Permanent IDs, signing, accounts, store media and submission depend on founder clearance. Paid marketing, external telemetry, monetization and second game remain approval or business outcome gates. |

## Android foundation

The pinned Windows Unity 6000.3.30f1 version check passed. Native `AndroidPlayer` contains the SDK, NDK `27.2.12479018` (r27c), and Temurin OpenJDK `17.0.21+9`. ADB `37.0.1`, Build Tools `36.0.0` and cmdline tools `21.0` are installed. The SDK exposes Android platforms 34, 35, 36 and 37.0. The APK manifest will provide the actual target, rather than inference from those installations.

The first build command is `python3 scripts/unity.py android` from the synchronized native checkout with the pinned executable. It checks the accepted 100-puzzle catalog and uses development IL2CPP ARM64 output. `adb.exe devices -l` listed no device. In a separate user-level SDK root the Android emulator install was skipped because SDK Manager requested a license acceptance it had no record of. The installed Unity toolchain and optional emulator are separate.

## Baseline APK result

The initial Windows Unity ARM64 IL2CPP development build at `b2825cb` exited 0. The packaged APK is 20,525,575 bytes. AAPT2 identified `com.projectstatue.qa.watersort` 0.1.0 (1), minimum API 25, target and compile API 36, and the Unity GameActivity launcher. APK signature scheme v2 verified against the SDK's Android Debug certificate. The SDK 16 KB ZIP check and a direct check of all six native ELF load alignments passed. The manifest is debuggable and declares internet permission for this development build, vibration and its private dynamic receiver permission. The checked billing and advertising-ID permissions are absent. SHA-256 `35c43be90c1e437513121d32365aaa7d130d7195a35a8b471edcfcd15390754c`.

Preserved native evidence under `Builds/verification-baseline/Statue-dev-b2825cb.apk` and `reports/android-b2825cb.log`. `0a01400` captures the Unity-generated IL2CPP project defaults and empty Android icon slots. The temporary saved application ID override was removed before capture. Raw build output and Unity Android scratch remain ignored.
