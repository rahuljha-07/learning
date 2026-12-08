# Android emulator QA

Use a disposable Windows Android Virtual Device for automated app checks. The verified ARM64 APK and the Unity SDK, NDK, JDK and ADB stay in place. This setup adds the emulator and a system image under the current Windows user's Project Statue tools directory. It needs an Android SDK license acceptance recorded by SDK Manager. The last unattended install reached that prompt and skipped the packages. Both SDK roots were checked and have no acceptance record. Windows Hypervisor Platform reported an active hypervisor. The current WSL user lacks access to `/dev/kvm`. [SDK Manager](https://developer.android.com/tools/sdkmanager) · [Emulator acceleration](https://developer.android.com/studio/run/emulator-acceleration)

## Create an isolated Android guest

Use the existing Android Studio Device Manager if it already has a suitable guest. For the command-line route, start native PowerShell and let the authorized founder review any SDK terms. The script then reuses the installed Unity tools and keeps AVD state separate.

```powershell
$androidPlayer = Join-Path $env:ProgramFiles 'Unity\Hub\Editor\6000.3.30f1\Editor\Data\PlaybackEngines\AndroidPlayer'
$unitySdk = Join-Path $androidPlayer 'SDK'
$env:JAVA_HOME = Join-Path $androidPlayer 'OpenJDK'
$env:ANDROID_HOME = Join-Path $env:LOCALAPPDATA 'ProjectStatue\AndroidSdk'
$env:ANDROID_AVD_HOME = Join-Path $env:ANDROID_HOME 'avd'
$env:Path = (Join-Path $unitySdk 'platform-tools') + ';' + $env:Path
New-Item -ItemType Directory -Force -Path $env:ANDROID_AVD_HOME | Out-Null
$commands = Join-Path $unitySdk 'cmdline-tools\21.0\bin'
$image = 'system-images;android-36;google_apis;x86_64'
& (Join-Path $commands 'sdkmanager.bat') "--sdk_root=$env:ANDROID_HOME" 'emulator' $image
$emulator = Join-Path $env:ANDROID_HOME 'emulator\emulator.exe'
& $emulator -accel-check
& (Join-Path $commands 'avdmanager.bat') create avd -n Statue_API_36 -k $image
& $emulator -avd Statue_API_36 -no-snapshot
```

Confirm each command exits successfully before the next command. Use a clean portrait guest without a display cutout simulation or a lock screen. In WSL, use the existing Windows ADB to list the emulator serial and check `adb -s <serial> shell getprop ro.product.cpu.abilist`. The guest must advertise `arm64-v8a` for the current APK. An incompatible guest requires an ARM64-capable image or a separately scoped x86_64 QA build. [AVD creation](https://developer.android.com/tools/avdmanager) · [Emulator startup](https://developer.android.com/studio/run/emulator-commandline) · [ADB](https://developer.android.com/tools/adb)

## Run the automated journey

Use the matching, verified Android artifact from the native checkout. The command below uses the retained hardened APK from `bf61dad`. If the build changes, verify it first and use the updated SHA-256. Replace the serial with the online emulator selected by ADB. Choose a new evidence directory per run.

```bash
statue_native='/mnt/c/Users/ASUS/source/water-sort'
statue_sdk='/mnt/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK'
python3 scripts/android_smoke.py \
  --adb "$statue_sdk/platform-tools/adb.exe" --serial emulator-5554 \
  --apk "$statue_native/Builds/Statue-dev.apk" \
  --sha256 16edc263cfa761a70e703ed55affe1790681c9a56cf17dffebcaca5754a64869 \
  --output "$statue_native/Builds/AndroidEmulatorSmoke"
```

The run requires a booted emulator with no existing Project Statue installation. It verifies the APK fingerprint, installs the QA package, starts the Unity activity and drives the first two story puzzles using ADB taps. It checks an invalid move, a committed move, Home and resume, force-stop recovery, and undo. With the emulator's default network disabled it checks rewards, the virtual shop, inventory, reef placement, the Daily archive and return to the saved story. It exercises navigation at three screen sizes, captures PNGs, records Android activity timings and checks game-process logcat for exceptions and crashes. The journal checks use the debug APK's own save slots through `run-as`. It restores display and network settings and leaves the emulator's QA save available for inspection. [APK verification](../release/ANDROID_PUBLISHING.md) · [Unity Android save location](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html)

Successful installation and gameplay count only when the live run passes on a guest. Screen-cutout simulation, emulated controls and physical tap targets are separate. Keep physical-device haptics, battery drain, heating and representative hardware performance in final QA. [Device matrix](../release/DEVICE_TEST_MATRIX.md)
