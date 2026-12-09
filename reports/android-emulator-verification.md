# Android emulator and independent QA

## Preflight environment

The WSL and Windows checkouts started clean and matched at `1b2c9b9`. Used the existing Unity 6000.3.30f1 Android SDK, NDK, OpenJDK and ADB. The current development APK SHA-256 stays `16edc263cfa761a70e703ed55affe1790681c9a56cf17dffebcaca5754a64869`. The unsigned QA AAB stays `0ffb04cb587801f70f7974cef0286591d31bb3e6509c1b1bf3e4909164d6a8be`. Gameplay source and platform artifacts did not change in this slice.

Windows reported HypervisorPlatform enabled. `WinHvPlatform.dll!WHvGetCapability(WHvCapabilityCodeHypervisorPresent)` returned HRESULT `0x00000000`, value `1`. This confirms that Windows exposes the hypervisor. No Android guest boot was tested. The WSL kernel exposes `/dev/kvm`, and the current user gets EACCES when opening it. The existing Windows SDK and the isolated `%LOCALAPPDATA%\ProjectStatue\AndroidSdk` have no emulator executable, system image or SDK license acceptance record. The prior SDK Manager install skipped the emulator when it reached the license prompt. Google's stable API 36 x86_64 emulator and system image packages declare the Android SDK license. [Windows Hypervisor Platform capability](https://learn.microsoft.com/en-us/virtualization/api/hypervisor-platform/funcs/whvgetcapability) · [SDK Manager](https://developer.android.com/tools/sdkmanager) · [Android Emulator acceleration](https://developer.android.com/studio/run/emulator-acceleration)

## Tests executed

| Snapshot or command | Actual result |
|---|---|
| `50bb421`, native Windows `python3 scripts/unity.py play` | **19 passed, 0 failed, 0 skipped**. The XML started at 15:54:35 EST. Raw files `reports/playmode.xml` and `reports/play.log`. |
| `PortraitScreensFollowTheOfflinePlayerJourney` | Passed. Projected actual Unity control bounds into compact, asymmetric cutout and tablet safe-area geometry. Tested containment and overlap across puzzle, completion, collection, reef, full Daily archive and larger-text settings. The test also generated the eight game PNGs under `Builds/VisualEvidence`. |
| `RecreatingGameDuringWinningPourRestoresCompletedBoardAndReward` | Passed. Destroyed the Unity game while the final committed pour was still visibly locked. Recreated the controller on the same journal. Verified solved state and a single 10-coin reward. |
| `c40a7e3`, `python3 -m unittest discover -s scripts/tests -v` | **38 passed**, including 12 new smoke runner tests. The new tests control ADB responses and verify emulator scope, refusal to replace existing progress, coordinate mapping, journal integrity and cleanup after failures. |
| Real native ADB preflight via `scripts/android_smoke.py` | Exited **1** because `emulator-5554` was absent from online targets. The runner stopped before APK install and created no evidence folder. Raw log `reports/android-emulator-preflight.log`. |

## Preflight scope

The automated journey is ready to run after SDK terms are recorded and the guest advertises ARM64 compatibility. It will exercise real installation, touch, navigation, an offline story and Daily flow, shop and inventory, home/resume, force-stop recovery and scoped crash logs. The recorded evidence above covers Unity and the tool boundary. Physical interaction, native haptics, battery, heating, representative frame times and memory remain final QA. The compact layout simulation checks containment and separation and does not establish actual Android dp hit-target size. iOS compile and on-device testing remain separate. [Emulator runbook](../docs/engineering/ANDROID_EMULATOR.md) · [Device QA matrix](../docs/release/DEVICE_TEST_MATRIX.md)

## Executed API 36 candidate journey

On December 8, 2026 EST, SDK Manager exited 0 after installing Emulator 37.3.10.0 build 16970787 and the Google APIs Android 36 x86_64 system image into `%LOCALAPPDATA%\ProjectStatue\AndroidSdk`. The existing Unity command-line and platform tools were reused. The Windows Hypervisor Platform check exited 0. The disposable guest `Statue_API_36`, serial `emulator-5564`, completed boot and advertised `x86_64,arm64-v8a`. The guest used SwiftShader and reported a 4096-byte page size. [Local setup and rerun](../docs/engineering/ANDROID_EMULATOR.md)

The first retained-APK run installed and launched the game. It stopped at Settings because its early screenshot contained the startup surface. System UI also showed its first-run full-screen lesson. A subsequent install lost its host ADB connection as Unity stopped using the server, although the guest package log recorded installation. A candidate attempt reached undo but read progress before Android finished the tap. The final runner recognized the first game scene and rendered background, handled the focused system lesson, distinguished inaccessible save storage from missing saves, and waited for committed journal revisions. The earlier failed runs and logs remain in the native `Builds/AndroidEmulatorSmoke-Baseline*` and `Builds/AndroidEmulatorSmoke-Candidate` locations.

The [runbook command](../docs/engineering/ANDROID_EMULATOR.md#run-the-automated-journey) exited **0** against APK SHA-256 `dc97e2a3fda176c5bba5e5cbca20777a59b08d227552d4918647924a8f3d62c1`. Build source and runner checkpoints were `c098723` and `5a4917a`, respectively. The Windows checkout retains `reports/android-emulator-candidate-ready.log` and `Builds/AndroidEmulatorSmoke-Candidate-Ready` with the passing report's raw evidence.

| Verified on the guest | Result |
|---|---|
| Install and startup | Windows ADB installed the verified APK. Android launched the Unity GameActivity. The rendered board was ready in 11.34 host seconds on the first run, while Android reported 2225 ms for its activity startup milestone. |
| Tap rules and recovery | Invalid pour wrote no progress. A valid pour committed the expected tube pair. Home and resume preserved it, force-stop and reopen preserved it again, and Undo saved the initial board. |
| Offline progression and inventory | Airplane mode, Wi-Fi and mobile data settings produced no active default Android network. The script solved two story boards, checked one 10-coin reward per board, earned and spent 20 coins on Branch Coral, placed the owned item and checked its 5-coin placement milestone. |
| Daily and story independence | Opened the Daily archive offline, saved and recovered a Daily attempt, then returned to the same story session and owned item. |
| Responsive navigation | Actual screenshots and Settings navigation passed at 720×1280, 720×1600 and 960×1280. Ten captures retained. Original display and network states restored. |
| Logs and memory | No exception or fatal pattern matched any of the three scoped game process logs for the passing journey. Android `dumpsys meminfo` sampled 298,167 KiB PSS and 449,264 KiB RSS after the journey. These setup-specific emulator data are not physical-device budgets. |
| Harness regression | `python3 -m unittest discover -s scripts/tests` passed 42 cases, including guest prompt handling, boot and render readiness, journal read errors, viewport mapping and restoration after failure. |

The live results cover Android emulator operation with the development APK and a translated ARM64 player. Physical touch, cutout ergonomics, accessibility services, listening, vibration, battery, heat and representative frame timing/memory remain final QA. The shipping 16 KB package alignment check is separate from live execution on a 16 KB physical or virtual configuration.

## Supplemental game and accessibility QA

A follow-on script ran against the same installed APK and automated save. It exercised the enlarged text and reduced-motion Settings toggles, verified both Android PlayerPrefs values, force-stopped the process, and saw both settings retained. With no active default network, it opened the December 9 UTC Daily board (`v1-0088`), independently solved the transformed board with the Python BFS and used real Android taps for all 13 moves. The save recorded a single 12-coin grant, moving the wallet from 5 to 17, and kept the owned reef piece and story session. Another force-stop and launch preserved the solved Daily. The script returned to the story and verified the same board, wallet and inventory. Scoped error checks passed. The supplement exited **0** after reconnecting ADB when the native Unity export finished. The native evidence folder now contains 13 Android screenshots, including the Daily win and persisted larger-text settings. It retains the one-off `supplemental-qa.py` fixture, captured startup logs, `meminfo.txt`, and `restored-settings.txt`. The raw command result is in native `reports/android-emulator-supplemental-retry.log`. The disposable guest was shut down cleanly and retains its QA save.
