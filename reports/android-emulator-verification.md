# Android emulator and independent QA

## Environment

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

## Remaining runtime checks

The automated journey is ready to run after SDK terms are recorded and the guest advertises ARM64 compatibility. It will exercise real installation, touch, navigation, an offline story and Daily flow, shop and inventory, home/resume, force-stop recovery and scoped crash logs. The recorded evidence above covers Unity and the tool boundary. Physical interaction, native haptics, battery, heating, representative frame times and memory remain final QA. The compact layout simulation checks containment and separation and does not establish actual Android dp hit-target size. iOS compile and on-device testing remain separate. [Emulator runbook](../docs/engineering/ANDROID_EMULATOR.md) · [Device QA matrix](../docs/release/DEVICE_TEST_MATRIX.md)
