# Device QA matrix

| Device class | Check |
|---|---|
| Low-end Android with 2–4 GB RAM | Touch targets, startup, memory, and frame time during a long session. |
| Mid-range Android | Install, lifecycle, offline play, and 30-minute performance and thermal session. |
| Modern Android with 16 KB pages | Install and run the verified ARM64 APK. Check page size and exercise loading plus gameplay. |
| Small and notched iPhones | Safe areas, portrait layout, text size, navigation, audio and haptics. |
| Supported tablet | Centering, readable controls, pointer or touch interaction, and navigation in portrait. |

Before Android install, use the Unity SDK's `adb devices -l` and confirm the authorized test device. The Windows runbook records how to install the verified APK. In native PowerShell use the selected serial privately to query CPU ABI, platform version, page size and installed app. [Windows runbook](../engineering/WINDOWS_FOUNDATION.md) · [ADB](https://developer.android.com/tools/adb) · [16 KB device verification](https://developer.android.com/guide/practices/page-sizes)

```powershell
& $adb -s $statueTestSerial shell getprop ro.product.cpu.abilist
& $adb -s $statueTestSerial shell getprop ro.build.version.release
& $adb -s $statueTestSerial shell getconf PAGE_SIZE
& $adb -s $statueTestSerial shell pm path com.projectstatue.qa.watersort
```

For each device, record the model, OS, viewport, commit, app version, artifact hash and whether each check passed. Verify first launch and onboarding, legal and invalid pours, undo, hint, win and reward, daily content, reef placement and shop. Check background and resume, relaunch after force-stop, offline play, save recovery, audio and haptics settings, reduced motion, text size and safe areas. During representative profiling, record launch and frame timings, memory and thermal behavior. Capture the game area and app-specific diagnostic records. Keep device serials and unrelated device logs out of reports.

On iOS, keep the Xcode export, Xcode compile and signed iPhone install evidence distinct. Use the cleared test signing configuration and record the installed build and device check. [iOS export guide](IOS_PUBLISHING.md)
