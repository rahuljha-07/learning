# Authoritative project status — 2026-12-08
**Release candidate development resumed.** The founder approved full Option C implementation, with moderated research and founder device play following the completed game. F01 and the modular game production slices are underway. VERIFIED applies only to the evidence listed. [Audit snapshot](reports/project-status-audit-2026-12-08.md) · [Decisions](DECISIONS.md)

| ID | Priority | Task | Depends | Owner | Status | Acceptance / evidence |
|---|---|---|---|---|---|---|
| R01 | P0 | Archive accessible research/context | — | Both | VERIFIED | Four exact uploaded prompts present; earlier completed reports unavailable |
| R02 | P0 | Validate reef USP and alternative | R01 | Both | BLOCKED | [Nine-title desk audit and protocol](docs/research/COMPETITOR_ANALYSIS.md). Rifumi markets color sorting and reef restoration. Offline A/B passed seven Chromium and six Windows Edge cases. Moderated sessions and direct comparator play pending. [Browser setup](reports/reef-playtest-wsl-2026-12-08.md) |
| R03 | P0 | Founder IP/legal/brand clearance | R01 | Both | BLOCKED | Human/legal review required; no clearance claimed |
| F01 | P0 | Unity import + package lock/meta | R01 | B | VERIFIED | Pinned Windows editor version probe and actual init exited 0. Scene, 43 meta files, portable settings and package lock captured back to WSL at `3b5c163`. [Evidence](reports/release-candidate-verification.md) |
| F02 | P0 | Bootstrap scene + editor play | F01 | B | VERIFIED | Starter scene created and starter Play Mode ran 5/5 in the native checkout. Integrated visual/player smoke is separate. |
| F03 | P0 | Both-platform dev smoke test | F02 | B | BLOCKED | Native Android module install returned exit 6 for SDK license acceptance. APK and device checks pending. iOS export and smoke additionally require macOS/Xcode/iOS Build Support and a device. [Windows runbook](docs/engineering/WINDOWS_FOUNDATION.md) |
| F04 | P1 | Shared interfaces + disabled ads/purchases | F01 | B | IMPLEMENTED — NOT VERIFIED | Portable tests passed for disabled adapters. Mock source belongs to an Editor test assembly. Unity player exclusion still needs build inspection. |
| G01 | P0 | Immutable puzzle domain and BFS | F01 | A | IMPLEMENTED — NOT VERIFIED | Portable NUnit passed puzzle rules, undo, solver replay and parity with all 100 Python paths and minimum pours. Unity import and editor execution tracked under F01/Q01. [Results](reports/portable-logic.txt). |
| G02 | P0 | Original 100-level catalog + independent replay | — | A | VERIFIED | `python3 tools/levels.py` passed 100 stored solution replays with the original SHA-256. [Replay output](reports/content-validation.txt). |
| G03 | P1 | Runtime basic UI, undo/restart/hint/shop | F02,G01 | A | IMPLEMENTED — NOT VERIFIED | Starter controls wired to transactional save, restart confirmation and async hint. Unity Play Mode and device runs pending. |
| G04 | P1 | Responsive safe-area polished UI | G03 | A | IMPLEMENTED — NOT VERIFIED | Scaled safe-area stage, themed components, screen navigation and larger text available in source. Integrated layout tests and visual review pending. |
| G05 | P1 | Animated liquid, audio/haptic | G03 | A | IMPLEMENTED — NOT VERIFIED | Procedural travel, tilt and transfer, input lock and pause snap, synthesized audio, optional vibration and reduced-motion preferences. Six portable audio tests passed. Unity playback, visual review and device haptics pending. [Audio evidence](reports/reef-feedback.md). |
| G06 | P1 | Hint worker and difficulty calibration | G01,G02 | A | IMPLEMENTED — NOT VERIFIED | Portable cancellation/budget tests and [machine calibration](reports/difficulty-calibration.md) passed. Unity responsiveness and observed player difficulty pending. |
| G07 | P1 | Tutorial, daily archive, reef progression | G03 | A | IMPLEMENTED — NOT VERIFIED | Story selection, guided first puzzle, separate daily/archive resume, three reef zones and placement, achievements and nine coin items wired. Portable progression tests passed. Integrated Play Mode and real-device QA pending. |
| E01 | P1 | Earnable coins and shop ownership | F04 | B | IMPLEMENTED — NOT VERIFIED | Portable tests passed for catalog purchase price, insufficient funds, invalid SKUs and idempotent earning. Unity shop flow pending. |
| E02 | P1 | Economy balance, restore/failure mock tests | E01 | Both | IMPLEMENTED — NOT VERIFIED | Portable mock tests passed for pending, failure, cancel, replay, SKU mismatch and in-memory restore. Release prebuild guard added. Unity guard execution, player assembly inspection and human balance pending. |
| S01 | P1 | Basic progress storage | F01 | B | IMPLEMENTED — NOT VERIFIED | Portable file persistence and legacy data tests passed. Unity JSON adapter tests added and await Editor. |
| S02 | P1 | Atomic/recoverable session saves + migration | S01,G01 | B | IMPLEMENTED — NOT VERIFIED | Portable tests passed for move replay/undo, checksum recovery, partial write, stale writer, future-version preservation and reward transaction. Unity/device interruption remains pending. |
| Q01 | P0 | Unity Edit Mode test execution | F01 | Both | IN PROGRESS | Filtered native solver run passed 7/7. Full baseline runner twice stopped producing output before XML. Updated tests still exercise the worker with a bounded wait. Full integrated run is next. |
| Q02 | P1 | Play Mode and device QA | G04,G05,G07,S02,E02 | Both | BLOCKED | Five starter Unity Play Mode cases exist. No Unity Play Mode XML or device evidence. Full-suite coverage also needs the gated features. |
| Q03 | P1 | Accessibility/localization/privacy | G04 | Both | BLOCKED | Local data map updated. Text scaling, safe areas, target-device accessibility and disclosures require UI/device work and review. |
| Q04 | P1 | Performance and build safety | Q02 | B | BLOCKED | Static release guard and source audit recorded. Representative device profiling and release player inspection pending. |
| Q05 | P1 | Content CI | G02 | B | IMPLEMENTED — NOT VERIFIED | Workflow commands passed locally. Eleven validator tests, eleven under Python -O, 100 solution replays. [Unit test log](reports/content-unit-tests.txt). Remote workflow unrun. |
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

- **Last completed:** F01/F02, with Unity-generated source captured and starter Play Mode passing 5/5.
- **Current:** Integrated G03–G07, E01/E02, S02 and Q03 source staged for Unity verification. Q01 resumes after an expired Edit Mode process was stopped.
- **Next:** From matching WSL/Windows commits, run `python3 scripts/unity.py test` then `play` and `windows` in the native checkout. Inspect the resulting XML and Windows player capture before recording acceptance.
- **Files:** Water Sort game screens, progression and art, reusable StudioCore UI and local services, Unity regression tests, append-only level tooling, local build and capture scripts, and recovery evidence. Exact paths are in Git.
- **Executed:** 53 portable NUnit, 15 content, 15 launcher/sync cases, 100 accepted catalog replays and 89 daily variant proofs. Native baseline evidence above.
- **Processes:** The earlier full Edit Mode test PID 15368 was stopped after recovery. Preserve `reports/editmode-full-stalled-retry.log` in the Windows checkout. No older import, install or Unity player was active.
- **Blockers:** Android SDK terms and missing AndroidPlayer module, macOS/Xcode for iOS, founder research and IP gates, and store authorization. Continue Windows and portable verification independently.
