# Release candidate verification ledger

## Foundation and recovered execution

| Snapshot | Check | Actual result |
|---|---|---|
| `b306a22` | Windows-native Unity version and `scripts/unity.py init` | 6000.3.30f1 matched, init exited 0, generated the scene and project settings. Editor PID 15588. Native log `reports/init.log`. |
| `b306a22` | Windows-native `scripts/unity.py play` | Starter Play Mode **5 passed**, 0 failed. Native XML `reports/playmode.xml` and log `reports/play.log`. |
| `b306a22` | Windows-native Edit Mode filtered to SolverTests | **7 passed**, 0 failed. Native `reports/editmode-solver-diagnostic.xml`. |
| `3b5c163` | Native generation captured to authoritative Git | 43 .meta files, scene, lockfile and settings fast-forwarded into WSL. Excluded local package policy, XML, cache and build output. |
| `16c270a` | Full Edit Mode retry recovered on December 8 | Old Unity PID 15368 had been active since 01:24 EST with unchanged logs and no results by 10:10 EST. Stopped only the confirmed project batch process. Preserved native `reports/editmode-full-stalled-retry.log`. |
| Integrated WSL worktree | `dotnet test scripts/logic-tests/Statue.Logic.Tests.csproj --configuration Release` | **53 passed**, 0 failed, 0 skipped. Covers legacy and separate daily/story saves, idempotent progression, audio synthesis and local framework. |
| Integrated WSL worktree | `python3 -m unittest tools.test_levels tools.test_append_levels` and `python3 tools/levels.py --audit` | **15 passed**, 100 accepted puzzles replayed and original SHA-256 retained. |
| Integrated WSL worktree | `python3 -m unittest discover -s scripts/tests -q` | **15 passed** across argument/configuration checks and real temporary Git transfers. |

| `21b476b` | Native `python3 scripts/unity.py test` | **55 passed**, no failures or skips. Native `reports/editmode.xml`, `reports/test.log` and exit 0. XML start 10:15 EST, suite duration 22.325 s. |
| `21b476b` | Native `python3 scripts/unity.py play` | **14 passed**, no failures or skips. Native `reports/playmode.xml` and `reports/play.log`. Eight layout/geometry and six gameplay cases, suite duration 5.605 s. |
| `79c3d6e` | `scripts/sync-unity.py capture` and `check` | 25 reviewed Unity .meta files captured, then both clean checkouts verified at the same commit before starting the standalone build. |

The approved project uses Unity's built-in uGUI 2.0.0, Test Framework 1.6.0, custom NUnit 2.0.5 and the built-in Unity modules recorded in the lockfile. Serialized analytics submission and Unity Services runtime flags are off. Raw local Unity artifacts remain ignored.

After the stalled full runner, the asynchronous solver cases retain all assertions and use a bounded wait on the pure background worker. The filtered suite alone did not reproduce the hang. The complete subsequent run passed, including seven solver cases. This confirms the current runner result while the original stall mechanism remains undiagnosed.

## Outstanding platform evidence

Windows editor acceptance is independent of Android and iOS. The installed AndroidPlayer directory and tools are absent. The Android module installation command returned 6 for human acceptance of SDK terms. macOS, Xcode and an iPhone remain prerequisites for iOS device evidence. External publishing, paid services, remote analytics, real ads and payments remain outside the current run.

## Windows standalone smoke

| Snapshot | Check | Actual result |
|---|---|---|
| `79c3d6e` | Native `python3 scripts/unity.py windows` | Exit 0. Windows x64 with BuildOptions.None. Unity reports 90,531,224 bytes. The build guard replayed all 100 accepted solutions and found no test assemblies or script debugging flags in the player compilation set. Native `reports/windows.log`. |
| `79c3d6e` | Player assembly and boot configuration inventory | The managed output had 110 DLLs, including only `Statue.Core`, `Statue.UI`, `Statue.WaterSort.Domain` and `Statue.WaterSort.Presentation` from Project Statue. No checked NUnit, test, mock, purchasing, advertisement or Unity Services SDK assembly name and no debug wait/player connection debug flag. |
| `79c3d6e` | Native `python3 scripts/windows-smoke.py` | Player PID 24768 showed a 450×800 client window and exited 0 after close. The captured first board, numeral labels, controls and navigation were visually inspected. |

The executable covers a local QA save namespace. File SHA-256 was `281a43f39d6083eaa0f2c2cb496ee53b62b62123dd20c1f52d7a4591cf615ae1`. Local directory `C:\Users\ASUS\source\water-sort\Builds\WindowsSmoke` contains `ProjectStatue.exe` and all adjacent files needed to launch. The first capture there is `smoke-20261208-101850-19192.png`; its matching log uses the same stem. Raw build, screenshot and logs remain outside Git.

## Integrated hardening

| Snapshot | Check | Actual result |
|---|---|---|
| `97230a1` | First `play` run with the portrait evidence test | Native C# compilation failed because the test's PNG conversion module was missing. Saved `reports/play-visual-missing-image-module.log`. The editor exited and left a zero-byte lock. Its process absence was verified before the lock was moved into ignored Temp. |
| `4f3359f` | Play Mode with built-in ImageConversion | **17 passed**, 0 failures or skips. Captured eight 450×800 frames. The active pour capture exposed a missing visible stream. The generated lockfile addition was reviewed and captured at `be3cb81`. |
| `17e93cd` | `python3 scripts/unity.py play` | **17 passed**, 0 failures or skips. XML start 10:28:34 EST, duration 7.473 s. The new render probe compares the active stream to the same frame with the graphic disabled and passed its pixel-difference assertion. |
| `17e93cd` | `python3 scripts/unity.py test` | **55 passed**, 0 failures or skips. XML start 10:28:56 EST, duration 20.864 s. |
| `97230a1` | Portable and Python reruns | **53** NUnit, **15** Python content and **18** launcher/sync cases passed. All 100 catalog solutions replayed. No failures. |
| `22ef824` | Provenance and tracked-file audit | All 9 current procedural fingerprints matched. 253 tracked paths passed the local signing file, secret environment file, cache and build artifact filename checks. The original catalog SHA-256 remains unchanged. |

The portrait tour drives the production controller in Unity Play Mode with an isolated save and renders a test camera to 450×800. Captures `01-puzzle.png` through `08-privacy-large.png` are in the Windows checkout at `Builds/VisualEvidence`. They show the first-puzzle guidance, in-flight pour, completion, collection, saved reef placement, Daily archive, larger-text settings and larger-text privacy. All eight frames were visually inspected across the two runs, with the changed pour and completion frames verified again after the fix. Local window capture separately verified the standalone executable. Windows declined foreground access for automated mouse input from this WSL session, and its background mouse attempts left the standalone frame unchanged. The UI tour is Play Mode evidence. Native mobile interaction and visual acceptance remain pending.

## Final Windows artifact

- Source snapshot `17e93cd897a68789ec49824304675934d1e8d7db` was clean and matched in both checkouts before launch. The subsequent handoff commits change documentation and provenance records only.
- `python3 scripts/unity.py windows` exited 0. Native `reports/windows.log` reports 90,532,792 bytes, Windows x64, and `BuildOptions.None`. The catalog and Option C guards passed.
- `python3 scripts/windows-smoke.py` exited 0. Player PID 5292 opened without screen-size overrides. The game window appeared after 2,971 ms. Captured and inspected a 450×800 client frame. The working set was 201,818,112 bytes and private memory was 311,226,368 bytes at capture. This is one desktop smoke launch, with no frame-time, mobile cold-start or device memory inference.
- The final boot flags and 110 managed DLLs passed the same release inventory check. The player log had no matched crash or unhandled-exception marker. `ProjectStatue_Data/Managed/Statue.WaterSort.Presentation.dll` SHA-256 is `0c335e5d34d9507d0cab0dc0cd8d7d7dc1479c3d377d73bc919e8423778ea59c`. The Unity executable stub retains the previously recorded SHA-256.
- Final startup image and log are `Builds/WindowsSmoke/smoke-20261208-102956-5428.png` and `.log`. Windows reports zero running Unity editors or Project Statue players after completion. AndroidPlayer, its SDK/NDK/OpenJDK, and iOSSupport directories are absent under the pinned Windows editor.
