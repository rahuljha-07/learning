# Project Statue private review candidate

The offline Water Sort game is ready for comprehensive founder review on Android emulator and Windows. The Android development APK passed automated runtime QA. The Android bundle and iOS export follow separate unsigned packaging checks. Production distribution still requires physical-device acceptance, public identity and licensing clearance, and founder-controlled signing. The project uses Unity 6000.3.30f1 and one C# game codebase. [Requirements-to-evidence audit](final-requirements-audit.md) · [Status](../STATUS.md)

## Game and framework

- Story progression uses the 100 original accepted level IDs and stored solutions. The game has guided opening play, deterministic pours, level selection, free solver hints, undo and confirmed restart.
- Daily play uses a persistent UTC archive and independent story and Daily saves. The first 89 schedule entries use replay-tested variants. Stories and Daily completions grant coins once.
- Three reef zones and nine earnable collectibles support reversible placement. Coins, ownership, six milestones and recorded placements persist locally.
- Original procedural art, liquid animation, synthesized cues and music accompany play. Settings include audio, haptics, reduced motion, larger text and liquid numerals. Help, privacy, credits and bounded in-session diagnostics are available offline.
- StudioCore supplies the transactional journal, virtual economy, Daily rotation, navigation, localization, platform adapter contracts and reusable Unity layout and motion. Its C# .NET Standard 2.1 library compiled with only a `netstandard` reference and passed a separate console consumer on native Windows. Purchases and the separate entitlement restore capability report unavailable in production. [StudioCore consumer](studiocore-consumer-verification.md) · [Framework and reuse](../docs/architecture/STUDIO_FRAMEWORK.md)

## Verified runtime and automation

| Check | Executed evidence |
|---|---|
| Android emulator | The refreshed ARM64 APK installed and passed the API 36 Google APIs x86_64 guest. Actual ADB taps covered invalid and valid moves, undo, Home/background and force-stop recovery, progression, virtual purchase, saved reef placement, Daily and return to story. Settings input and captures passed at 720×1280, 720×1600 and 960×1280. The game-process logs passed the exception and fatal-pattern checks. |
| Supplemental Android QA | A second automated run completed a 13-move Daily offline, verified its single 12-coin grant and both independent save sessions, and verified larger text and reduced motion after force-stop. |
| Unity | Native Edit Mode **68 passed**, native Play Mode **19 passed** on their recorded snapshots. Play Mode covered pointer routing, visible liquid stream, compact, cutout and tablet geometry, and interruption during a winning pour. |
| Portable and content | **61** prior portable NUnit, **5** current standalone StudioCore, **15** Python content and **42** launcher, sync, packaging and emulator-harness cases passed. The 100 stored solutions previously passed independent Python and C# replay and the content blob is unchanged. |
| Earlier desktop smoke | Built and opened Windows x64 at 450×800. The native checkout retains the actual player and eight in-engine screenshots. |

Raw Android evidence is in the Windows checkout under `Builds\AndroidEmulatorSmoke-Candidate-Ready` and includes 13 PNGs, activity timings and scoped logs. The reviewed eight Unity captures are in `Builds\VisualEvidence`, including the animated pour, win, collection, reef, Daily, enlarged settings and privacy. Android emulator timing and memory were recorded for this specific ARM translation and software rendering configuration. [Android evidence and screenshot names](android-emulator-verification.md) · [Earlier Windows and Unity evidence](release-candidate-verification.md)

## Local artifacts

All paths are relative to the native checkout at `C:\Users\ASUS\source\water-sort`.

| Artifact | Path and acceptance |
|---|---|
| Android development APK | `Builds\Statue-dev.apk`. `com.projectstatue.qa.watersort`, version 0.1.0 (1), ARM64, Android API 25 minimum, API 36 target, SDK debug signature and 16 KB ZIP and ELF checks. Verified at runtime on the disposable guest. |
| Android unsigned AAB | `Builds\AndroidBundleCheck\1-20261209-015757185\launcher\build\outputs\bundle\release\launcher-release.aab`. Bundletool verified its ARM64 layout, API 25/36 metadata, permissions, signing state and 16 KB settings. [Package hashes and evidence](android-release-candidate-audit.md) |
| iOS unsigned project | `Builds\iOSProjectCheck\1-20261209-020431736\Unity-iPhone.xcodeproj`. Windows Unity exported it and verified the QA identity, privacy manifest, AppIcon and IL2CPP output. All nine archive-and-restore checks passed for `Builds\iOSCloudHandoff\1-20261209-020431736`. [Export and handoff evidence](ios-project-verification.md) |
| Windows desktop player | `Builds\WindowsSmoke\ProjectStatue.exe`, the earlier verified desktop smoke. |

## Open the game for review

1. On this Windows workstation, open `Builds\WindowsSmoke\ProjectStatue.exe` for the desktop player, or open `Assets\Scenes\WaterSort.unity` in the pinned Editor from the native checkout.
2. For the Android build, start `Statue_API_36` with the [emulator runbook](../docs/engineering/ANDROID_EMULATOR.md). Omit `-no-window` to see and play the guest. The AVD retains the verified QA package and save. For a clean first-play state, create a second disposable AVD from the same installed API 36 image and use the [verified APK](android-release-candidate-audit.md) there.
3. Tap or click a source tube and then an empty tube or a tube with a matching top color. Complete two story boards to earn 20 coins. Open **Reef → Reef shop**, unlock Branch Coral and place it at a reef site. **Daily** opens the separate archive and **Settings** exposes accessibility and audio.

## Founder and platform acceptance

- Comprehensive play and the moderated comparison will assess onboarding, difficulty, presentation and whether players value restoring the reef. The existing automated evidence cannot establish those outcomes. [Comparison protocol](../docs/research/COMPETITOR_ANALYSIS.md)
- Representative physical Android and iOS QA covers touch ergonomics, screen cutouts, accessibility services, audio listening, vibration, battery, heating, frame timing and memory, and update recovery. [Device matrix](../docs/release/DEVICE_TEST_MATRIX.md)
- Transfer the checked iOS handoff to a founder-approved macOS host for the real unsigned Xcode compile. Device installation and store workflows require founder-controlled identities, credentials and signing. [iOS cloud handoff](../docs/release/IOS_CLOUD_BUILD.md)
- Clear the public name, art, attribution, IP and ownership, platform disclosures including backup behavior, support details, and accounts before external distribution. The provisional identities and art are private QA assets. Option C remains in force. [Release checklist](../docs/release/RELEASE_CHECKLIST.md) · [IP evidence](../docs/compliance/IP_COMPLIANCE.md)
