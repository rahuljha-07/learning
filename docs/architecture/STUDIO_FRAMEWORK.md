# StudioCore

| Need | Reusable code |
|---|---|
| Offline progress and recovery | `IProgressStore`, `FileProgressStore` and Unity `LocalProgress` |
| Virtual currency and ownership | `ProgressData`, `Economy` and `EarnableCatalog` |
| Daily date rotation | `DailySchedule` |
| Navigation, user preferences and locale fallback | `Navigation<T>`, `IGamePreferences`, `UnityGamePreferences` and `LocalText` |
| Layout and animation | `PortraitStage`, `UiElements` and `UiMotion` |
| Platform haptics and diagnostics | `IHaptics`, `MobileHaptics`, `IAnalytics` and `LocalEventHistory` |
| Option C service boundaries | `IAds`, `IPurchases`, `IEntitlementRestore` and disabled production providers |
| Repeatable checks and build execution | Portable NUnit project, Unity test assemblies, launcher and checkout synchronization scripts |

The application controller owns initialization and pause/resume orchestration. The Water Sort module supplies scene composition, gameplay input, catalog semantics, audio synthesis and playback, puzzles, achievement conditions, reef art and progression. The journal carries game session and progression payloads as opaque strings. Keep game-specific behavior in its module until a second title demonstrates a shared contract.

Use a distinct save location, preferences prefix and versioned content for each app. Reuse the existing assemblies directly. Record where extraction or adapter changes become necessary. Cloud sync, cross-game identity, multiplayer and a general rendering framework remain deferred. [Set up the next game](CREATE_NEXT_GAME.md)
