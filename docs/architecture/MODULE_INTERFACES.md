# Interfaces
Water Sort exposes immutable `Puzzle`, `Move`, synchronous and cancellable asynchronous `Solver` entry points, and `PuzzleSession` for undo and ordered replay. Its session payload stays within the game module. StudioCore provides `IProgressStore`, a portable file journal and a Unity JSON adapter, plus `ProgressData`, `Economy` and `EarnableCatalog`.

`IAnalytics`, `IAds` and `IPurchases` define local diagnostics and unavailable live services. An Editor test fixture exercises mock transaction outcomes. Future billing requires separate async receipt, lifecycle and consent design. Daily scheduling, theme, catalog, navigation and platform feedback contracts can be extracted when another game needs them.
