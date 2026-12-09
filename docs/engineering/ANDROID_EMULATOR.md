# Android emulator QA

Use a disposable Windows Android Virtual Device for automated app checks. The emulator and Android 36 Google APIs x86_64 image are already installed in `%LOCALAPPDATA%\ProjectStatue\AndroidSdk` on this workstation. SDK Manager recorded the founder's license acceptance there. The emulator's acceleration check passed with Windows Hypervisor Platform. The current WSL user lacks access to `/dev/kvm`. [SDK Manager](https://developer.android.com/tools/sdkmanager) · [Emulator acceleration](https://developer.android.com/studio/run/emulator-acceleration)

## Create an isolated Android guest

Reuse `Statue_API_36` on this workstation if its QA save can be retained or cleared for the planned run. On a new workstation, use Android Studio Device Manager or set up an isolated SDK. From WSL, copy the existing Unity command-line and platform tools into the new SDK root. AVD Manager resolves the SDK from its executable location. The emulator also expects the isolated root to contain `platform-tools`.

```bash
statue_sdk='/mnt/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK'
statue_emulator_sdk='/mnt/c/Users/ASUS/AppData/Local/ProjectStatue/AndroidSdk'
mkdir -p "$statue_emulator_sdk/cmdline-tools/21.0" "$statue_emulator_sdk/platform-tools"
cp -an "$statue_sdk/cmdline-tools/21.0/." "$statue_emulator_sdk/cmdline-tools/21.0/"
cp -an "$statue_sdk/platform-tools/." "$statue_emulator_sdk/platform-tools/"
```

Run the following from Windows PowerShell. The initial SDK Manager command applies only when packages are missing. The founder reviews any new SDK terms.

```powershell
$androidPlayer = Join-Path $env:ProgramFiles 'Unity\Hub\Editor\6000.3.30f1\Editor\Data\PlaybackEngines\AndroidPlayer'
$env:JAVA_HOME = Join-Path $androidPlayer 'OpenJDK'
$env:ANDROID_HOME = Join-Path $env:LOCALAPPDATA 'ProjectStatue\AndroidSdk'
$env:ANDROID_SDK_ROOT = $env:ANDROID_HOME
$env:ANDROID_AVD_HOME = Join-Path $env:ANDROID_HOME 'avd'
$env:Path = (Join-Path $env:ANDROID_HOME 'platform-tools') + ';' + $env:Path
New-Item -ItemType Directory -Force -Path $env:ANDROID_AVD_HOME | Out-Null
$commands = Join-Path $env:ANDROID_HOME 'cmdline-tools\21.0\bin'
$image = 'system-images;android-36;google_apis;x86_64'
$emulator = Join-Path $env:ANDROID_HOME 'emulator\emulator.exe'
if (!(Test-Path $emulator) -or !(Test-Path (Join-Path $env:ANDROID_HOME 'system-images\android-36\google_apis\x86_64\system.img'))) {
    & (Join-Path $commands 'sdkmanager.bat') "--sdk_root=$env:ANDROID_HOME" 'emulator' $image
    if ($LASTEXITCODE -ne 0) { throw 'SDK install failed' }
}
& $emulator -accel-check
if (!(Test-Path (Join-Path $env:ANDROID_AVD_HOME 'Statue_API_36.ini'))) {
    'no' | & (Join-Path $commands 'avdmanager.bat') create avd -n Statue_API_36 -k $image
    if ($LASTEXITCODE -ne 0) { throw 'AVD creation failed' }
}
& $emulator -avd Statue_API_36 -port 5564 -no-window -no-snapshot -gpu software -memory 3072 -no-boot-anim -no-metrics
```

Confirm each command exits successfully before the next command. Use a clean portrait guest without a display cutout simulation or a lock screen. In WSL, use the existing Windows ADB to list the emulator serial and check `adb -s <serial> shell getprop ro.product.cpu.abilist`. The guest must advertise `arm64-v8a` for the current APK. An incompatible guest requires an ARM64-capable image or a separately scoped x86_64 QA build. [AVD creation](https://developer.android.com/tools/avdmanager) · [Emulator startup](https://developer.android.com/studio/run/emulator-commandline) · [ADB](https://developer.android.com/tools/adb)

## Run the automated journey

Use the matching, verified Android artifact from the native checkout. The command below uses the refreshed development APK built at `c098723`. If the build changes, verify it first and use the updated SHA-256. Replace the serial with the online emulator selected by ADB. Choose a new evidence directory per run.

```bash
statue_native='/mnt/c/Users/ASUS/source/water-sort'
statue_sdk='/mnt/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK'
python3 scripts/android_smoke.py \
  --adb "$statue_sdk/platform-tools/adb.exe" --serial emulator-5564 \
  --apk "$statue_native/Builds/Statue-dev.apk" \
  --sha256 dc97e2a3fda176c5bba5e5cbca20777a59b08d227552d4918647924a8f3d62c1 \
  --output "$statue_native/Builds/AndroidEmulatorSmoke"
```

The run requires a booted emulator with no existing Project Statue installation. It verifies the APK fingerprint, installs the QA package, starts the Unity activity and drives the first two story puzzles using ADB taps. It checks an invalid move, a committed move, Home and resume, force-stop recovery, and undo. With the emulator's default network disabled it checks rewards, the virtual shop, inventory, reef placement, the Daily archive and return to the saved story. It exercises navigation at three screen sizes, captures PNGs, records Android activity timings and checks game-process logcat for exceptions and crashes. The runner waits for the rendered board and acknowledges Android's own full-screen tutorial if it blocks the activity. The journal checks read only this QA package's two external app data slots on the disposable Google APIs guest and validate their checksums. The runner stops if storage is inaccessible. It restores display and network settings and leaves the emulator's QA save available for inspection. [APK verification](../release/ANDROID_PUBLISHING.md) · [Unity Android save location](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html)

Successful installation and gameplay count only when the live run passes on a guest. Screen-cutout simulation, emulated controls and physical tap targets are separate. Keep physical-device haptics, battery drain, heating and representative hardware performance in final QA. [Device matrix](../release/DEVICE_TEST_MATRIX.md)
