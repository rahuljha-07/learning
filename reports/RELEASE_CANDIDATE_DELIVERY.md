# Project Statue delivery

Project Statue has an offline game and a local Windows player. Mobile release-candidate status depends on successful Android and iOS builds and physical-device verification. The work uses the approved Unity 6000.3.30f1 with one C# codebase and a WSL-owned local history.

## Game and framework

- Story puzzle progression uses the original 100 accepted level IDs and stored solutions. Complete puzzles using deterministic pour rules, undo, restart and free solver hints. The first puzzle gives contextual prompts.
- Daily play has a persistent UTC archive with independent story and daily saves. The first 89 roster positions use independently replay-tested variants. Earlier dates stay available without streak requirements.
- Three reef zones and nine earned collectibles support deliberate, reversible placement. Coins, ownership, six milestones and one-time rewards persist locally. No ad prompt or real-money control is exposed.
- Original procedural scenery, glass, liquid effects and a synthesized score accompany the game. Players can set audio, haptics, reduced motion, larger text and liquid numerals. Help, credits, privacy and in-session diagnostics are available inside Settings.
- StudioCore supplies pure C# transaction, progress store, scheduling, navigation, localization and service interfaces, plus reusable Unity layout and controls. Water Sort owns its rules, solver, puzzle catalog, audio/reef presentation and progression design. The next-game template describes Ball Sort, Block Puzzle and Screw Puzzle integration. A second game has not been created. [Framework](../docs/architecture/STUDIO_FRAMEWORK.md) · [Configuration template](../docs/architecture/CREATE_NEXT_GAME.md)

## Evidence and local play

The detailed ledger records the exact snapshots, commands, results and saved logs. The first Windows player passed the 100-puzzle build replay and release guard, launched and rendered the first board in a captured 450×800 game window. The artifact folder includes the Unity runtime and data required by the executable. [Verification ledger](release-candidate-verification.md)

On Windows, open `C:\Users\ASUS\source\water-sort\Builds\WindowsSmoke\ProjectStatue.exe`. Use the buttons at the bottom for Levels, Daily and Reef, and tap or click a source tube followed by an empty or matching tube. Earn coins by solving puzzles, then open Reef → Reef shop to unlock a piece and place it on a site. This path uses the local QA save namespace. The equivalent Editor entry point is `Assets/Scenes/WaterSort.unity` in the native checkout. [Unity workflow](../docs/engineering/UNITY_SYNC.md)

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
