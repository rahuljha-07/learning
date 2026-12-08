# Project Statue delivery

Project Statue has an offline game and a local Windows player. Mobile release-candidate status depends on successful Android and iOS builds and physical-device verification. The work uses the approved Unity 6000.3.30f1 with one C# codebase and a WSL-owned local history.

## Game and framework

- Story puzzle progression uses the original 100 accepted level IDs and stored solutions. Complete puzzles using deterministic pour rules, undo, restart and free solver hints. The first puzzle gives contextual prompts.
- Daily play has a persistent UTC archive with independent story and daily saves. The first 89 roster positions use independently replay-tested variants. Earlier dates stay available without streak requirements.
- Three reef zones and nine earned collectibles support deliberate, reversible placement. Coins, ownership, six milestones and one-time rewards persist locally. No ad prompt or real-money control is exposed.
- Original procedural scenery, glass, liquid effects and a synthesized score accompany the game. Players can set audio, haptics, reduced motion, larger text and liquid numerals. Help, credits, privacy and in-session diagnostics are available inside Settings.
- StudioCore supplies pure C# transaction, progress store, scheduling, navigation, localization and service interfaces, plus reusable Unity layout and controls. Water Sort owns its rules, solver, puzzle catalog, audio/reef presentation and progression design. The next-game template describes Ball Sort, Block Puzzle and Screw Puzzle integration. A second game has not been created. [Framework](../docs/architecture/STUDIO_FRAMEWORK.md) · [Configuration template](../docs/architecture/CREATE_NEXT_GAME.md)

## Evidence and local play

| Verified check | Result |
|---|---|
| Unity Edit and Play Mode | 63 Edit Mode and 19 Play Mode cases passed with no failures or skips. Covered save recovery, hint, Daily rotation, progression, Unity pointer routing, pour rendering and responsive portrait layouts. |
| Portable and content | 61 NUnit, 15 Python content and 38 launcher, sync, package verifier and emulator harness cases passed. All 100 accepted catalog solutions replayed. |
| Hardened Android APK | `Builds/Statue-dev.apk`. ARM64, minimum API 25, target API 36, APK v2 debug signature, 16 KB ZIP alignment and all six native libraries verified. |
| Unsigned Android AAB | `Builds/AndroidBundleCheck/1-20261208-161850065/launcher/build/outputs/bundle/release/launcher-release.aab`. Bundletool validated the ARM64 artifact, API 25/36 manifest, unsigned and non-debuggable state, and 16 KB config. Only vibration and a private receiver permission are present. |
| Windows standalone | The earlier desktop milestone built and opened at 450×800. Catalog and release guard passed. |
| Artwork and dependencies | The updated Unity render tour produced eight portrait PNGs. Reviewed original QA launcher art and resolved Unity notices. Founder similarity and IP rights review remain open. |

The updated captures are in the native checkout under `Builds/VisualEvidence`. They show the grouped puzzle, visible stream, completion action spacing, named reef sites, larger touch targets and text, collection and archive. Unity pointer dispatch is exercised in Play Mode. Android and iOS hardware input and presentation remain separate evidence. [Android build and hardening ledger](android-release-candidate-audit.md) · [Desktop verification ledger](release-candidate-verification.md)

On Windows, open `C:\Users\ASUS\source\water-sort\Builds\WindowsSmoke\ProjectStatue.exe`. Use the buttons at the bottom for Levels, Daily and Reef, and tap or click a source tube followed by an empty or matching tube. Earn coins by solving puzzles, then open Reef → Reef shop to unlock a piece and place it on a site. This path uses the local QA save namespace. The equivalent Editor entry point is `Assets/Scenes/WaterSort.unity` in the native checkout. [Unity workflow](../docs/engineering/UNITY_SYNC.md)

## Known defects and verification limits

The missing visible water stream found during portrait review was corrected and the render regression now passes. No unresolved defect was reproduced in the final automated suites. Native mobile touch, audio, haptics, lifecycle, accessibility and performance have yet to be exercised. Text is available in English with a localization fallback architecture. Human translation, brand, legal and product review remain required for the corresponding release decisions.

## Mobile and pre-release work

| Area | State | Exact next action |
|---|---|---|
| Android development APK | Hardened APK verified with the actual SDK and NDK output. | Run the scripted journey when a licensed Android emulator is available. Keep physical-device acceptance in final QA. [Device matrix](../docs/release/DEVICE_TEST_MATRIX.md) |
| Android AAB | The non-development private bundle assembled and passed bundletool inspection. | Use a separately cleared identity and founder-controlled signing for distribution. [Android runbook](../docs/release/ANDROID_PUBLISHING.md) |
| iOS | Windows-capable Xcode export commands prepared. The signed pinned Windows module installer requested elevation, and Windows reported cancellation. | Complete module installation, generate and inspect the project. Use macOS/Xcode to compile it, then use founder-managed signing for iPhone installation. [iOS runbook](../docs/release/IOS_PUBLISHING.md) |
| Visual, gameplay and release QA | Native automated evidence applies to Windows and Unity tests. Physical touch, haptics, accessibility, audio, performance and upgrade/end-to-end device behavior remain open. | Test the exact mobile artifacts on the specified device tiers. Collect model, OS/build, performance, screenshots or recordings and reproducible defects. [Device matrix](../docs/release/DEVICE_TEST_MATRIX.md) |
| IP, audience and measures | Project art and score are procedural work. Unity notices and hashes are recorded. Reef placement is an unvalidated product hypothesis. | Complete founder/legal ownership, attribution, trademark and visual similarity review. Moderate the comparison study on the completed game. Approve any remote measurements separately. [Compliance](../docs/compliance/IP_COMPLIANCE.md) · [Study](../docs/research/COMPETITOR_ANALYSIS.md) |
| Distribution and business | No signing, publishing, marketing spend, real purchase or live ad integration performed. | Finish the pre-release checklist. The business plan sets the founder, study, release, soft launch, spending and commercialization gates. [Checklist](../docs/release/RELEASE_CHECKLIST.md) · [Business plan](../docs/business/POST_LAUNCH_PLAN.md) |

The verified private Android builds precede physical smoke and profiling. Windows can generate the iOS Xcode project after the module install. The Xcode compile and archive require macOS. Comprehensive founder play should use verified target-device artifacts.

The [emulator and independent QA report](android-emulator-verification.md) records the automated journey, the live ADB preflight, and the latest Unity layout and recovery checks.
