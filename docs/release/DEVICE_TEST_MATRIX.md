# Device QA matrix

| Device class | Check |
|---|---|
| Low-end Android with 2–4 GB RAM | Touch targets, startup, memory, and frame time during a long session. |
| Mid-range Android | Install, lifecycle, offline play, and 30-minute performance and thermal session. |
| Modern Android with 16 KB pages | Install and run the verified ARM64 APK. Check page size and exercise loading plus gameplay. |
| Small and notched iPhones | Safe areas, portrait layout, text size, navigation, audio and haptics. |
| Supported tablet | Centering, readable controls, pointer or touch interaction, and navigation in portrait. |

## Automated Android emulator

For independent runtime QA, use the [isolated Android emulator runbook](../engineering/ANDROID_EMULATOR.md). Live APK install, gameplay, navigation, offline play, recovery and crash checks require a successfully booted guest. Stage viewport simulation and ADB harness unit tests provide separate evidence. The founder deferred physical connection and manual gameplay. Actual haptics, battery, heating and hardware-specific performance remain final QA.

## Physical Android smoke

Verify the APK and record its SHA-256 before installation. Follow the Windows runbook to set `$adb`, select the authorized device with `adb devices -l`, and install the APK. Keep the selected serial in `$statueTestSerial` locally. Run these commands in native PowerShell to confirm the installed package and launch its main activity from a stopped process. [Android artifact verification](ANDROID_PUBLISHING.md) · [Windows runbook](../engineering/WINDOWS_FOUNDATION.md) · [ADB](https://developer.android.com/tools/adb)

```powershell
$statueQaPackage = 'com.projectstatue.qa.watersort'
& $adb -s $statueTestSerial shell getprop ro.product.model
& $adb -s $statueTestSerial shell getprop ro.product.cpu.abilist
& $adb -s $statueTestSerial shell getprop ro.build.version.release
& $adb -s $statueTestSerial shell getprop ro.build.version.sdk
& $adb -s $statueTestSerial shell getconf PAGE_SIZE
& $adb -s $statueTestSerial shell pm path $statueQaPackage
& $adb -s $statueTestSerial shell am start -W -S -a android.intent.action.MAIN `
    -c android.intent.category.LAUNCHER -p $statueQaPackage
```

Record the activity launch result and timings. Check that the first game screen draws and responds. For the 16 KB row, record `getconf PAGE_SIZE` returning `16384` and play through a board on that device. The activity timings measure Android startup. Measure time to a usable game screen separately. [16 KB device verification](https://developer.android.com/guide/practices/page-sizes)

Capture an app-scoped log and memory sample while the game is running. If the process has already exited, record the launch failure and use the app’s own diagnostic evidence where available.

```powershell
$statueQaProcessId = (& $adb -s $statueTestSerial shell pidof -s $statueQaPackage | Out-String).Trim()
if ($statueQaProcessId -match '^\d+$') {
    & $adb -s $statueTestSerial logcat -d --pid=$statueQaProcessId
    & $adb -s $statueTestSerial shell dumpsys meminfo $statueQaPackage
}
```

For upgrade coverage, start with a disposable save from an earlier APK with the same package and signer. Install the new verified APK with `install -r` and check the saved session, inventory and currency before playing it.

## Gameplay and acceptance evidence

For each device, record the model, OS, viewport, commit, app version, artifact hash and check results. Verify first launch and onboarding, legal and invalid pours, undo, hint, win and reward, daily content, reef placement and shop. Check background and resume, relaunch after force-stop, offline play, save recovery, audio and haptics settings, reduced motion, text size and safe areas. During representative profiling, record launch and frame timings, memory and thermal behavior. Capture the game area and app-specific diagnostic records. Keep device serials and unrelated device logs out of reports.

Keep Android artifact inspection separate from device results. The APK verifier checks the APK signature, manifest, and 16 KB ZIP and native ELF alignment. The unsigned AAB verifier checks the release manifest, bundle alignment request, native ELF alignment, and absence of JAR signature entries. Record the temporary QA bundle and any permanent-ID release bundle as separate artifacts. [Android release preparation](ANDROID_PUBLISHING.md)

On iOS, keep the Xcode export, Xcode compile and signed iPhone install evidence distinct. Use the cleared test signing configuration and record the installed build and device check. [iOS export guide](IOS_PUBLISHING.md)
