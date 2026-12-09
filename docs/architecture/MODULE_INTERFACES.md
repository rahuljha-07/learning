# Module interfaces

| Contract | Current use |
|---|---|
| `IProgressStore`, `FileProgressStore`, `LocalProgress` | Versioned local writes. The game serializes its own session and progression payloads. |
| `Economy`, `EarnableCatalog` | One-time ledger grants and virtual purchases using stable keys and configured coin costs. |
| `DailySchedule` | UTC dates and deterministic rotation of a fixed ordered roster, epoch and seed. Water Sort chooses and transforms its boards. |
| `Navigation<T>` | In-game screen stack and return to the puzzle. Each game chooses pages and transitions. |
| `IGamePreferences`, `UnityGamePreferences`, `LocalText` | Namespaced toggles and fallback for localized strings. |
| `IHaptics`, `MobileHaptics` | Completion vibration on supported mobile players. |
| `IAnalytics`, `LocalEventHistory`, `NoAnalytics` | Bounded in-memory diagnostics and no-op adapter. |
| `IAds`, `IPurchases`, `IEntitlementRestore` | Disabled production adapters and separate capabilities for purchases and entitlement restoration. Editor tests exercise pending, cancellation, failure, idempotency and restore. |

The Water Sort domain owns `Puzzle`, `Move`, `Solver`, `PuzzleSession`, `WaterSortProgression` and `DailyChallenge`. Reef configuration defines stable zones, sites, items and achievements. Shared rendering provides `PortraitStage`, `UiElements` and `UiMotion`. Tube geometry, stream rendering, reef illustrations and the ambient score remain game-specific. Future billing requires separately approved receipt, lifecycle and consent design.
