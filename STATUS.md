# Authoritative project status — 2026-12-08
**Release candidate development resumed.** The founder approved full Option C implementation, with moderated research and founder device play following the completed game. The integrated game passed the final Unity suites and Windows x64 smoke. The next build needs the Android SDK terms and modules. VERIFIED applies only to the evidence listed. [Audit snapshot](reports/project-status-audit-2026-12-08.md) · [Decisions](DECISIONS.md)

| ID | Priority | Task | Depends | Owner | Status | Acceptance / evidence |
|---|---|---|---|---|---|---|
| R01 | P0 | Archive accessible research/context | — | Both | VERIFIED | Four exact uploaded prompts present; earlier completed reports unavailable |
| R02 | P0 | Validate reef USP and alternative | R01 | Both | BLOCKED | [Nine-title desk audit and protocol](docs/research/COMPETITOR_ANALYSIS.md). Rifumi markets color sorting and reef restoration. Offline A/B passed seven Chromium and six Windows Edge cases. Moderated sessions and direct comparator play pending. [Browser setup](reports/reef-playtest-wsl-2026-12-08.md) |
| R03 | P0 | Founder IP/legal/brand clearance | R01 | Both | BLOCKED | Human/legal review required; no clearance claimed |
| F01 | P0 | Unity import + package lock/meta | R01 | B | VERIFIED | Pinned Windows editor version probe and actual init exited 0. Scene, 43 meta files, portable settings and package lock captured back to WSL at `3b5c163`. [Evidence](reports/release-candidate-verification.md) |
| F02 | P0 | Bootstrap scene + editor play | F01 | B | VERIFIED | Starter scene created and starter Play Mode ran 5/5 in the native checkout. Integrated visual/player smoke is separate. |
| F03 | P0 | Both-platform dev smoke test | F02 | B | BLOCKED | Android QA APK and unsigned release Gradle export are prepared in source. Native Android module install returned exit 6 for SDK terms. APK and device checks pending. iOS export and smoke additionally require macOS/Xcode/iOS Build Support and a device. [Windows runbook](docs/engineering/WINDOWS_FOUNDATION.md) |
| F04 | P1 | Shared interfaces + disabled ads/purchases | F01 | B | IMPLEMENTED — NOT VERIFIED | Unity Edit Mode and portable tests passed for disabled providers and Editor-only mock state. Windows standalone compilation guard and DLL inspection passed. Equivalent mobile build checks remain. |
| G01 | P0 | Immutable puzzle domain and BFS | F01 | A | VERIFIED | Unity Edit Mode rules, solver and catalog replay passed. Independent Python/C# parity confirmed all 100 accepted puzzles. |
| G02 | P0 | Original 100-level catalog + independent replay | — | A | VERIFIED | `python3 tools/levels.py` passed 100 stored solution replays with the original SHA-256. [Replay output](reports/content-validation.txt). |
| G03 | P1 | Runtime basic UI, undo/restart/hint/shop | F02,G01 | A | VERIFIED | Integrated Unity Play Mode passed scene controls, restart, undo, hint, reward settlement, and currency/inventory cases. Device input remains Q02. |
| G04 | P1 | Responsive safe-area polished UI | G03 | A | IMPLEMENTED — NOT VERIFIED | Eight Unity layout/geometry tests passed. Eight Unity-rendered portrait frames captured and inspected. Safe areas, input and accessibility on physical devices remain. |
| G05 | P1 | Animated liquid, audio/haptic | G03 | A | IMPLEMENTED — NOT VERIFIED | Unity passed eight synthesis tests and liquid geometry checks. Fixed the missing stream and verified visible output with an active-pour pixel probe and screenshot. Listening and haptic checks on devices remain. |
| G06 | P1 | Hint worker and difficulty calibration | G01,G02 | A | IMPLEMENTED — NOT VERIFIED | Seven Unity solver cases and machine difficulty calibration passed. Representative-device responsiveness and observed player difficulty pending. |
| G07 | P1 | Tutorial, daily archive, reef progression | G03 | A | IMPLEMENTED — NOT VERIFIED | Unity passed separate daily/story resume and reef acquisition/placement. The guided first state, shop, placement and Daily archive were exercised in the portrait tour. Human/release device QA pending. |
| E01 | P1 | Earnable coins and shop ownership | F04 | B | VERIFIED | Unity Edit Mode economy cases and Play Mode earned coin deduction, inventory and reef placement passed. Balance study remains E02. |
| E02 | P1 | Economy balance, restore/failure mock tests | E01 | Both | IMPLEMENTED — NOT VERIFIED | Mock transactions passed portable and Unity Edit Mode. Windows release guard/assembly audit passed. Mobile artifact inspection and human balance remain. |
| S01 | P1 | Basic progress storage | F01 | B | VERIFIED | Unity JSON save adapter, legacy progress and portable file persistence tests passed. |
| S02 | P1 | Atomic/recoverable session saves + migration | S01,G01 | B | IMPLEMENTED — NOT VERIFIED | Unity checksummed save and interruption recovery tests plus Play Mode resume passed. OS kill/background and device persistence remain. |
| Q01 | P0 | Unity Edit Mode test execution | F01 | Both | VERIFIED | Integrated native Unity Edit Mode 55/55, no failures or skips. XML and command recorded in the verification ledger. |
| Q02 | P1 | Play Mode and device QA | G04,G05,G07,S02,E02 | Both | BLOCKED | Native Play Mode 17/17 at `17e93cd`, including UI retention, render pixels and the offline portrait tour. Android and iOS device tests are blocked on platform tooling. |
| Q03 | P1 | Accessibility/localization/privacy | G04 | Both | BLOCKED | Text scale, high contrast numerals, settings, safe-area checks, English fallback and in-game privacy shipped in source. Device accessibility, translation review and privacy approval pending. |
| Q04 | P1 | Performance and build safety | Q02 | B | BLOCKED | Final Windows non-development build, default portrait launch, release inventory and visible rendering passed. Representative-device profiling and mobile release artifact inspection await platform builds and devices. |
| Q05 | P1 | Content CI | G02 | B | IMPLEMENTED — NOT VERIFIED | 15 content tests and all 100 stored replays passed locally. Remote CI awaits an approved repository. |
| P01 | P2 | Real analytics/crash setup consent | Q03 | B | BLOCKED | Founder approval and privacy review required before remote telemetry. |
| P02 | P2 | Store assets/signing/accounts | R03,Q04 | Both | BLOCKED | Founder accounts, release builds and current policy checks |
| P03 | P2 | External test and soft launch | P01,P02 | Both | BLOCKED | Privacy, release distribution, cohort and human approvals pending. |
| B01 | P2 | Marketing and validation spend | P03 | Both | BLOCKED | External test evidence and budget approval pending. |
| B02 | P3 | Live ads/IAP | P03 | Both | DEFERRED | New explicit approval, separate adapter and compliance project |
| B03 | P3 | Profitability and second game | B02 | Both | DEFERRED | Mature LTV/CPI, measure reuse with second title |

### 2026-12-07 milestones

- Content gate passed locally with Python 3.10.12 using `python3 -m unittest -v tools.test_levels`, `python3 -O -m unittest tools.test_levels`, and `python3 tools/levels.py`. Catalog SHA-256 remains `f207f2006fb3090b2b2f50a7abab464e3b6e833f739241f0f01b5bf92856e5ba`.
- The supplied directory has no Git metadata. `git status --short --branch` exited 128. No commits or remote workflow runs were made.
- The licensed editor preflight and seven launcher regression tests are recorded in [foundation preflight](reports/foundation-preflight.md) and [launcher tests](reports/unity-launcher-tests.txt). The fake-subprocess launcher tests checked result handling only.
- The complete portable suite on SDK 10.0.404 passed 38 of 38 NUnit tests. The portable production sources also compiled against .NET Standard 2.1 with zero warnings or errors. [Commands and scope](reports/implementation-verification.md) · [NUnit results](reports/portable-logic.txt) · [Profile build](reports/portable-profile-build.txt).
- Scene bootstrap, transactional runtime controls and original pour feedback are in source. Five Play Mode tests and two additional Unity JSON tests await execution. Final `init`, `test`, `play` and `android` each exited 1 because there was no editor. `ios` exited 1 for the macOS requirement. [Foundation evidence](reports/foundation-preflight.md).

### 2026-12-08 foundation

- Staged and audited 117 files for the local baseline `dc9ae5fa7a08`. Git found no staged whitespace errors. The content audit found no matches for the checked credential signatures and excluded private signing files, caches, build output and raw test reports.
- With founder approval, created a separate checkout at `%USERPROFILE%\source\water-sort` and updated the project pin to `6000.3.30f1` after the baseline. Both checkouts use local Git with no configured remote. Verified the original catalog fingerprint in each checkout.
- Verified the signed Unity Hub 4.0.2 x64 package, installed it for the Windows user and launched Hub. The initial native tool audit found no Editor or Android components. [Environment and installation evidence](reports/windows-foundation-2026-12-08.md)
- Founder confirmed Unity Personal activation on December 8. The pinned Windows Editor installer resumed after the separate 6.6 installation released the queue. The Android modules still require SDK terms acceptance.
- A clean baseline extraction passed 38 portable C# tests, 11 Python content tests, 9 Python launcher tests and all 100 stored puzzle replays. The launcher can compare the Editor version to the pin and translate paths for native Unity from WSL. [Verification scope](reports/windows-foundation-2026-12-08.md)

### 2026-12-08 audit checkpoint

- Audit entry found only three existing uncommitted documentation edits in WSL and a clean Windows checkout at the same commit. The queued import wrapper was cancelled before it opened Unity. The native Editor installer completed independently. No project compile, scene generation, Unity test run, APK, Xcode export or device test occurred during the audit.
- The content and four procedural provenance fingerprints were rechecked. Both Git checkouts retain local commit `401ab5e` and zero remotes. The audit documentation is uncommitted in WSL for founder review.

### Release candidate authorization

- Founder reviewed the audit and lifted the hold. First complete F01 on the synchronized Windows snapshot, then apply the same evidence process to the complete game. R02 remains pending until the implemented experience can be tested by participants. R03 remains a founder/legal gate.

### Recovery checkpoint

- **Last completed:** Q01 and desktop Q02/Q04 acceptance at `17e93cd`. All 55 Edit Mode and 17 Play Mode cases passed. The final Windows build and portrait startup passed. The visible stream regression passed and eight native Unity portrait frames were inspected.
- **Current:** F03 mobile builds and Q02/Q04 physical-device acceptance. The Android QA APK and release Gradle export are prepared. No mobile artifacts exist.
- **Next:** After the founder reviews Android SDK terms and installs Android Build Support, SDK & NDK Tools and OpenJDK in Hub for 6000.3.30f1, run `python3 scripts/sync-unity.py check` in WSL. In the native checkout set `UNITY_EDITOR` to the pinned Windows executable and run `python3 scripts/unity.py android`. Verify the resulting `Builds/Statue-dev.apk`, then do the recorded ARM64 device smoke. Use the separate macOS Xcode export instructions for iOS.
- **Files:** Gameplay, UI and tests are captured at `17e93cd`. Handoff updates include the release ledger, QA matrix links, delivery report, project plan, decisions, context and changelog. Git tracks exact changes.
- **Executed:** 55 Unity Edit Mode, 17 Unity Play Mode, 53 portable NUnit, 15 content and 18 launcher/sync cases. All 100 original story solutions replayed and 89 initial daily variants proved. Windows non-development build, launch and artifact checks passed.
- **Processes:** No native Unity editor or Project Statue player remains active. No Android install or mobile build is running. Raw artifacts remain in the native checkout under `reports` and `Builds`.
- **Blockers:** Android SDK terms and missing module, macOS/Xcode and a physical iPhone, mobile visual/performance/interaction checks, human product/IP review and store authorization. [Delivery report](reports/RELEASE_CANDIDATE_DELIVERY.md)
