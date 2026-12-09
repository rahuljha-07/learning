# Master plan — implementation through studio operations
All effort ranges are preliminary founder-hours, not quotes. Two developers parallelize only independent work. Status IDs are authoritative in STATUS.md. Phase gates cannot be bypassed by code generation.

The founder reviewed the [audit and execution plan](reports/project-status-audit-2026-12-08.md) and authorized development through a complete Option C release candidate. Build the provisional reef, onboarding, daily and progression systems in parallel with native Unity verification. Moderated research, founder play and physical-device acceptance follow implementation. The audit estimates about 150–340 active development and QA hours for Phases 1–4, with external waits and approvals tracked separately.

| Phase | Tasks and deliverables | Owner | Effort assumption | Gate |
|---|---|---|---|---|
| 0 Concept/IP | Validate reef hook, competitor preference, name/patent/asset review, founder agreement | Both | 20–40 h | Players understand hook; human legal/work authorization review |
| 1 Foundation | Import Unity, fix packages, establish CI, both-device smoke test | B | 16–32 h | Reproducible import/tests and dev builds |
| 2 Vertical slice | Finish deterministic rules and async solver, animate pours, tutorial, session save | A + B | 40–80 h | Real players complete slice unaided; no state errors |
| 3 Complete game | Reef art/progression, original content, economy, accessibility, daily archive, sound, UX, settings | A + B | 100–220 h | Feature acceptance and player preference test |
| 4 Hardening | Reliability, performance, privacy, licensing, platform QA, release guards | Both | 40–100 h | No unresolved release blockers |
| 5 Distribution | Developer accounts, signing, ASO, internal/closed testing, store disclosures | B + both | 20–50 h + external time | Human-approved submission |
| 6 Soft launch | Cohort measurement, feedback, creative and difficulty tests | Both | 4–8 weeks observation, overlapping fixes | Mature retention and qualitative evidence |
| 7 Monetization (deferred) | Separate approval; ads/billing adapters, consent and entitlement QA | B | 40–100 h estimate | Net LTV measured; no live services until approved |
| 8 Scale | Creative iteration, channel/geography tests, cash flow/support | Both | ongoing | Mature marginal CPI below contribution LTV |
| 9 Next game | Reuse framework, build Ball Sort slice, measure reuse and extract only useful APIs | A + B | 7–14 day target for simple development | Independent app quality and measured time savings |

First 7 days: environment + both-platform smoke + concept mock/qualitative test. Days 8–30: vertical slice and playtest, complete core content pipeline. Days 31–60: full feature set, art, tests, store preparation. Days 61–90: external testing and possible soft launch subject to approval; D30 cohorts require 30 days after installs. These dates are planning assumptions, not commitments. Do not spend on substantial UA without a measurement plan. Founder A owns puzzle/content/art interaction; founder B owns shared services/platform/test/release; both review UX, security, IP and business.

The synchronized Windows checkout imported the project with Unity 6000.3.30f1 LTS. The integrated game passed 68 Edit Mode and 19 Play Mode cases. The Windows x64 smoke build passed the catalog and release guards, and the actual startup view and eight in-engine portrait states were captured. The installed Android tools produced and verified the hardened ARM64 IL2CPP APK and unsigned non-development QA AAB. The portrait and save regressions passed. Windows Unity exported and validated the private unsigned iOS Xcode project, including the original marketing-size QA icon. Compile it on macOS/Xcode. The next acceptance gates are both-platform device QA and moderated concept testing. [Windows runbook](docs/engineering/WINDOWS_FOUNDATION.md) · [Verification ledger](reports/release-candidate-verification.md) · [Authoritative status](STATUS.md)

After the game is built: real devices -> legal review -> internal testing -> controlled external cohort -> refine -> monetization approval -> separate monetization test -> measure profitability -> scale or stop -> second game. See docs/business and docs/release.

The [automated Android emulator journey](reports/android-emulator-verification.md) passed on API 36. Native Unity and a [standalone portable consumer](reports/studiocore-consumer-verification.md) verified the shared framework. The refreshed unsigned Android AAB passed package inspection, and all nine checks for the [private iOS handoff](docs/release/IOS_CLOUD_BUILD.md) passed. The private candidate is ready for comprehensive founder review. D23 reserves physical-device gameplay and hardware measurements for final QA.
