# Architecture

The project pins Unity 6000.3.30f1 LTS and uses C# for both mobile targets. The tracked Water Sort scene starts a runtime Canvas and game controller. Editor tools bootstrap the scene, replay the level catalog and check release build flags. Project settings, package lock and metadata live in the authoritative WSL repository. Editor and build execution uses the synchronized native Windows checkout. [Unity workflow](../engineering/UNITY_SYNC.md)

| Assembly | Responsibility | References |
|---|---|---|
| `Statue.Core` | Local journal, economy, daily date rotation, navigation state, text lookup, preferences, diagnostics and disabled service adapters | Unity APIs in `LocalProgress` and `LocalAnalytics` adapters |
| `Statue.UI` | Portrait safe-area stage, uGUI controls, animation helpers, PlayerPrefs adapter and mobile haptics | Core and Unity UI |
| `Statue.WaterSort.Domain` | Immutable puzzle, legal moves, bounded solver, story progression, daily transformations and reef rules | Core, with portable C# logic |
| `Statue.WaterSort.Presentation` | Screen composition, input, pour animation, original visuals and audio, and game-specific service bindings | Domain, Core, UI and Unity UI |

`WaterSortGame` composes services and dispatches moves through `PuzzleSession`. The journal commits the board, wallet and mode-specific progress together. Animation consumes the committed transition and temporarily hides interactive controls. A pause cancels hints and snaps a pour to the committed board. The bounded hint search runs on a worker. The controller checks the request and board before applying the result.

The app plays offline. Build tools, signing and distribution remain platform-specific. Test reports distinguish .NET execution, Unity import, Unity tests, builds and physical devices. A shared UPM package follows demonstrated reuse by another game. [Shared framework](STUDIO_FRAMEWORK.md) · [Save design](SAVE_SYSTEM.md)
