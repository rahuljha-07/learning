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
| Native Unity 6000.3.30f1 Edit Mode | 55 passed, 0 failed or skipped. Includes deterministic rules and catalog replay, solver, purchases disabled, mock transactions and save migration/recovery. |
| Native Unity Play Mode | 17 passed, 0 failed or skipped. Includes retained puzzle widgets, lock during animated pours, pause/resume, guidance, shop/reef, separate Daily/story saves and visible stream rendering. |
| Portable and content | 53 NUnit tests, 15 Python content cases and 18 launcher/sync cases passed. All 100 accepted catalog solutions replayed. |
| Windows standalone | Build and smoke exited 0 at `17e93cd`. The project opened at its default 450×800. The catalog guard and release inventory passed. |
| Artwork/dependencies | Nine current procedural source fingerprints and the resolved Unity package notices reviewed. Founder similarity and IP rights review remains. |

The Windows player log and captured first board are under `Builds/WindowsSmoke`, with capture stem `smoke-20261208-102956-5428`. The eight Play Mode frames in `Builds/VisualEvidence` cover the active pour, completion, inventory, restored reef, Daily, settings and privacy. These are actual Unity-rendered PNGs. The tour used the isolated test save and button handlers. Standalone OS pointer interaction, a gameplay recording and physical-device visuals remain pending. [Verification ledger](release-candidate-verification.md)

On Windows, open `C:\Users\ASUS\source\water-sort\Builds\WindowsSmoke\ProjectStatue.exe`. Use the buttons at the bottom for Levels, Daily and Reef, and tap or click a source tube followed by an empty or matching tube. Earn coins by solving puzzles, then open Reef → Reef shop to unlock a piece and place it on a site. This path uses the local QA save namespace. The equivalent Editor entry point is `Assets/Scenes/WaterSort.unity` in the native checkout. [Unity workflow](../docs/engineering/UNITY_SYNC.md)

## Known defects and verification limits

The missing visible water stream found during portrait review was corrected and the render regression now passes. No unresolved defect was reproduced in the final automated suites. Native mobile touch, audio, haptics, lifecycle, accessibility and performance have yet to be exercised. Text is available in English with a localization fallback architecture. Human translation, brand, legal and product review remain required for the corresponding release decisions.

## Mobile and pre-release work

| Area | State | Exact next action |
|---|---|---|
| Android development APK | No artifact. The native Unity installation lists Windows Standalone Support only. The Android module install exited 6 at SDK terms. | In Unity Hub choose **Installs → 6000.3.30f1 → Add modules**. Review the SDK terms and accept them if you agree. Select **Android Build Support**, **Android SDK & NDK Tools** and **OpenJDK**. Run the pinned build from the synchronized native checkout. Expected location `Builds/Statue-dev.apk`. [Android runbook](../docs/release/ANDROID_PUBLISHING.md) |
| Android AAB | Prepared Gradle export and unsigned bundle workflow. Permanent identifier and release signing are pending. | After mobile tooling and founder identifier approval, export the production Gradle project, verify its manifest/release variant and assemble and inspect the unsigned bundle. [Android runbook](../docs/release/ANDROID_PUBLISHING.md) |
| iOS | Export command and settings guidance prepared. No export or compiled iOS artifact. | On a Mac with the pinned Unity Editor, iOS Build Support and a compatible Xcode, run the documented export and compile it. Founder-managed signing and an iPhone are needed for device installation. [iOS runbook](../docs/release/IOS_PUBLISHING.md) |
| Visual, gameplay and release QA | Native automated evidence applies to Windows and Unity tests. Physical touch, haptics, accessibility, audio, performance and upgrade/end-to-end device behavior remain open. | Test the exact mobile artifacts on the specified device tiers. Collect model, OS/build, performance, screenshots or recordings and reproducible defects. [Device matrix](../docs/release/DEVICE_TEST_MATRIX.md) |
| IP, audience and measures | Project art and score are procedural work. Unity notices and hashes are recorded. Reef placement is an unvalidated product hypothesis. | Complete founder/legal ownership, attribution, trademark and visual similarity review. Moderate the comparison study on the completed game. Approve any remote measurements separately. [Compliance](../docs/compliance/IP_COMPLIANCE.md) · [Study](../docs/research/COMPETITOR_ANALYSIS.md) |
| Distribution and business | No signing, publishing, marketing spend, real purchase or live ad integration performed. | Finish the pre-release checklist. The business plan sets the founder, study, release, soft launch, spending and commercialization gates. [Checklist](../docs/release/RELEASE_CHECKLIST.md) · [Business plan](../docs/business/POST_LAUNCH_PLAN.md) |

The next independent execution after the Android module resolves is to produce and inspect the APK. Simultaneously secure an eligible macOS host for iOS. Comprehensive founder play should use these verified target-device artifacts.
