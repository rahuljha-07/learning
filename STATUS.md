# Authoritative project status — 2026-12-07
Current milestone: local content, reef research prototype, and portable C# logic checks passed. Unity acceptance and moderated research remain gated. VERIFIED applies only to the evidence listed. Status values: NOT STARTED / IN PROGRESS / IMPLEMENTED — NOT VERIFIED / VERIFIED / BLOCKED / DEFERRED. A=gameplay founder; B=framework/platform founder; Both=shared.

| ID | Priority | Task | Depends | Owner | Status | Acceptance / evidence |
|---|---|---|---|---|---|---|
| R01 | P0 | Archive accessible research/context | — | Both | VERIFIED | Four exact uploaded prompts present; earlier completed reports unavailable |
| R02 | P0 | Validate reef USP and alternative | R01 | Both | BLOCKED | [Nine-title desk audit and protocol](docs/research/COMPETITOR_ANALYSIS.md). Rifumi markets color sorting and reef restoration. The [offline A/B prototype passed seven browser cases](reports/reef-playtest-smoke.txt). Moderated sessions and direct comparator play pending. |
| R03 | P0 | Founder IP/legal/brand clearance | R01 | Both | BLOCKED | Human/legal review required; no clearance claimed |
| F01 | P0 | Unity import + package lock/meta | R01 | B | BLOCKED | `python3 scripts/unity.py init` exited 1 before Unity launch. Editor and activation unavailable. Patch decision pending. |
| F02 | P0 | Bootstrap scene + editor play | F01 | B | BLOCKED | Bootstrap source retained and uGUI assembly reference corrected against upstream. Editor import, generated scene and Play Mode startup still pending. |
| F03 | P0 | Both-platform dev smoke test | F02 | B | BLOCKED | Licensed Unity, Android tools/device and macOS/Xcode/iOS device unavailable. |
| F04 | P1 | Shared interfaces + disabled ads/purchases | F01 | B | IMPLEMENTED — NOT VERIFIED | Portable tests passed for disabled adapters. Mock source belongs to an Editor test assembly. Unity player exclusion still needs build inspection. |
| G01 | P0 | Immutable puzzle domain and BFS | F01 | A | IMPLEMENTED — NOT VERIFIED | Portable NUnit passed puzzle rules, undo, solver replay and parity with all 100 Python paths and minimum pours. Unity import and editor execution tracked under F01/Q01. [Results](reports/portable-logic.txt). |
| G02 | P0 | Original 100-level catalog + independent replay | — | A | VERIFIED | `python3 tools/levels.py` passed 100 stored solution replays with the original SHA-256. [Replay output](reports/content-validation.txt). |
| G03 | P1 | Runtime basic UI, undo/restart/hint/shop | F02,G01 | A | IMPLEMENTED — NOT VERIFIED | Starter controls wired to transactional save, restart confirmation and async hint. Unity Play Mode and device runs pending. |
| G04 | P1 | Responsive safe-area polished UI | G03,R02 | A | BLOCKED | Comparative research and playable Unity baseline pending. |
| G05 | P1 | Animated liquid, audio/haptic | G03 | A | IMPLEMENTED — NOT VERIFIED | Procedural travel, tilt and transfer, input lock and pause snap, synthesized audio, optional vibration and reduced-motion preferences. Six portable audio tests passed. Unity playback, visual review and device haptics pending. [Audio evidence](reports/reef-feedback.md). |
| G06 | P1 | Hint worker and difficulty calibration | G01,G02 | A | IMPLEMENTED — NOT VERIFIED | Portable cancellation/budget tests and [machine calibration](reports/difficulty-calibration.md) passed. Unity responsiveness and observed player difficulty pending. |
| G07 | P1 | Tutorial, daily archive, reef progression | G03,R02 | A | BLOCKED | Comparative research and playable Unity baseline pending. |
| E01 | P1 | Earnable coins and shop ownership | F04 | B | IMPLEMENTED — NOT VERIFIED | Portable tests passed for catalog purchase price, insufficient funds, invalid SKUs and idempotent earning. Unity shop flow pending. |
| E02 | P1 | Economy balance, restore/failure mock tests | E01 | Both | IMPLEMENTED — NOT VERIFIED | Portable mock tests passed for pending, failure, cancel, replay, SKU mismatch and in-memory restore. Release prebuild guard added. Unity guard execution, player assembly inspection and human balance pending. |
| S01 | P1 | Basic progress storage | F01 | B | IMPLEMENTED — NOT VERIFIED | Portable file persistence and legacy data tests passed. Unity JSON adapter tests added and await Editor. |
| S02 | P1 | Atomic/recoverable session saves + migration | S01,G01 | B | IMPLEMENTED — NOT VERIFIED | Portable tests passed for move replay/undo, checksum recovery, partial write, stale writer, future-version preservation and reward transaction. Unity/device interruption remains pending. |
| Q01 | P0 | Unity Edit Mode test execution | F01 | Both | BLOCKED | No licensed editor; no Unity Edit Mode XML. Portable C# tests run separately. |
| Q02 | P1 | Play Mode and device QA | G04,G05,G07,S02,E02 | Both | BLOCKED | Five Unity Play Mode cases added. Editor launcher exited before launch. Device evidence and gated features pending. |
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

The next gate is F01 on an activated Unity 6.3 setup after the founders review D06. Follow it with F02, Q01 and F03, then run Play Mode and device checks. R02 can proceed independently once moderated participants and an iPhone comparison session are available. R03 remains a separate founder/legal gate.
