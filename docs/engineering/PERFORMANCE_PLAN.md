# Performance verification

The game uses bounded solver work on a background thread, caches procedural sprites, synthesizes ambient audio off the main thread and caps local diagnostic history. Ordinary pours, hints and undo reuse the active puzzle widgets. The board snapshots a committed move before animating and temporarily disables input until the animation settles. New pages, completion and recovery rebuild their layouts.

| Scenario | Evidence and target |
|---|---|
| Startup | Collect at least three cold starts per test device with the app process stopped, from app launch to the first responsive puzzle. The provisional mid-range target is under 4 seconds. |
| Typical and dense boards | Profile taps, sustained pours, undo, hints and transitions on a low-end Android, a mid-range Android and a supported iPhone. Record frame-time percentiles, managed allocations, memory and renderer batches. Target 60 fps mid-range and a 30 fps low-end floor. |
| Hint responsiveness | Use the densest original puzzles and an exhausted search budget. Confirm taps, navigation and cancellation stay responsive. Investigate a main-thread stall over 100 ms. |
| Lifecycle and memory | Repeat puzzle, shop, reef and archive navigation and background/resume for 30 minutes. Check for sustained memory growth, audio duplication, high thermals and abnormal battery usage. |
| Distributable size and build safety | Record actual installed/download sizes, platform ABIs, the signed artifact inventory and Unity build guard results. Inspect permissions and excluded test and SDK assemblies. |

Use development profiling builds to gather traces and repeat install/start checks on non-development candidates. Record model, OS, Unity version, snapshot, options, conditions, measurements and limitations. Windows startup/build evidence and Play Mode widget-retention tests are recorded separately from the representative-device measurements. [Verification ledger](../../reports/release-candidate-verification.md) · [Device matrix](../release/DEVICE_TEST_MATRIX.md)
