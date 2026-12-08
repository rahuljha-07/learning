# Decision register
| ID | Decision | State / rationale |
|---|---|---|
| D01 | Water Sort first | Founder-selected category |
| D02 | Android + iOS, one primary language | Founder requirement; Unity/C# provisional implementation choice |
| D03 | Option C | Founder-approved: virtual currency and test mock, no live ads/payment |
| D04 | Reef restoration | Candidate USP; must validate, working title not cleared |
| D05 | Offline-first | Recommended; no unnecessary backend |
| D06 | Unity 6000.3.30f1 LTS | Approved on 2026-12-08 after preserving the 6000.3.0f1 baseline. The 6.3 patch line first fixed the eMudhra and Brotli advisories in 6000.3.27f2. Windows installation verified. Founder reported Personal activation December 8. Native import, test and Windows player build were executed successfully. [Unity release](https://unity.com/releases/editor/whats-new/6000.3.30f1) |
| D07 | No public code license | Founder ownership/legal decision pending; prior report's MIT suggestion not adopted |
| D08 | Starter 100 puzzles, 3 reef items | Historical starter slice. The 100 accepted puzzles retain their IDs and fingerprint. The integrated reef uses nine coin-earned collectibles. |
| D09 | Single root task tracker STATUS.md | Founder requirement; no parallel task source of truth |
| D10 | Analytics no-op/local first | Research recommendation; privacy-reviewed real measurement needed before cohort soft launch |
| D11 | Progress v2 uses two checksummed slots | Read legacy v1 progress at the same per-app path. New commits publish board history, rewards, coins and ownership together. Keep stable level and SKU IDs. [Save design](docs/architecture/SAVE_SYSTEM.md) |
| D12 | Mock transactions are Editor test fixtures | Game code uses disabled ad and purchase adapters. The fixture exercises pending, terminal retries and restore inside its Editor test assembly. |
| D13 | Compare deliberate placement and persistence | Rifumi already markets color sorting and reef restoration. The moderated study measures whether earned choice in a persistent reef affects comprehension and preference after development per D17. [Audit and study protocol](docs/research/COMPETITOR_ANALYSIS.md) |
| D14 | Native Windows checkout for Unity | Founder approved a separate local checkout under the Windows user folder on 2026-12-08. Keep the WSL checkout for portable work. Use one checkout at a time for Unity scene, metadata, and settings edits. No remote approved. |
| D15 | Founder review hold | On 2026-12-08 the founder limited work to audit, safe verification and documentation. The queued project import was cancelled before launch. Resume implementation after founder review. [Audit](reports/project-status-audit-2026-12-08.md) |
| D16 | Full-game development resumed | Founder approved continuing through the complete Option C release candidate using the WSL repository as the authoritative history. Windows Unity runs in the synchronized native checkout. Intermediate founder review and device play are postponed. |
| D17 | Provisional reef direction | Implement earned placement and persistent progression with reversible configuration. Moderated concept testing follows the completed game. R02 remains unverified and does not gate implementation. |
| D18 | Offline daily identity | Pin the UTC launch cohort to December 7, 2026, with a frozen source-puzzle roster, deterministic transforms and per-day resume. An appended story catalog must preserve existing daily boards and accepted story IDs. |
| D19 | Local QA build identity | Windows uses a dedicated company save namespace and opens windowed at 450×800. Android development uses the QA-only `com.projectstatue.qa.watersort` ID and the SDK debug key. Permanent identifiers and release signing remain founder decisions. |
| D20 | Corrupted save headers | A torn or malformed current header falls back to the valid companion slot. A numeric marker for an unsupported future format still refuses to load or write. Schema and accepted puzzle IDs are unchanged. |
| D21 | Private mobile packaging validation | Use `com.projectstatue.qa.watersort` for the Android development APK and iOS QA project, and `com.projectstatue.qa.bundlecheck` for the unsigned AAB exercise. The original glass-and-coral icon is private QA artwork. Founder-cleared public IDs, icons, signing and distribution stay separate. |
| D22 | iOS export and Xcode stages | The pinned Unity Windows module can generate the unsigned Xcode project. The local release-check export uses a temporary QA ID. Compilation, archive, signing and device installation remain separate and require Apple tooling. |
| D23 | Emulator-first Android QA | The founder deferred physical Android connection and manual gameplay at this stage. Automate on a licensed disposable Android emulator when available. Keep physical haptics, battery, heating, hardware performance, and comprehensive founder gameplay in final QA. |
