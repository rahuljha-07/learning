# Android builds and release preparation

## Development APK

Install Android Build Support, Android SDK & NDK Tools, and OpenJDK for the pinned Unity Editor. The SDK terms are a separate founder action. Run the development build from the synchronized native checkout with `UNITY_EDITOR` set to the pinned executable. [Windows setup and device instructions](../engineering/WINDOWS_FOUNDATION.md)

```sh
python3 scripts/unity.py version && python3 scripts/unity.py android
```

The build uses application ID `com.projectstatue.qa.watersort`, version name `0.1.0` and version code `1`. Unity uses the SDK debug key for local installation. This ID reserves a distinct local save namespace for QA. Check `reports/android.log`, the file `Builds/Statue-dev.apk`, its SHA-256, and the APK manifest metadata before installing it on the intended ARM64 test device. Record the phone model, Android version and smoke results. [Unity Android debug signing](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/playersettings/android/usecustomkeystore) · [Android APK Analyzer](https://developer.android.com/tools/apkanalyzer)

From WSL, run the verifier against the native build or pass the APK's mounted Windows path. The example uses the pinned editor's installed SDK tools. [AAPT2](https://developer.android.com/tools/aapt2) · [APK signature verification](https://developer.android.com/tools/apksigner) · [Android 16 KB guidance](https://developer.android.com/guide/practices/page-sizes)

```sh
statue_android_player="$(dirname "$UNITY_EDITOR")/Data/PlaybackEngines/AndroidPlayer"
python3 scripts/android-verify.py Builds/Statue-dev.apk \
  --java "$statue_android_player/OpenJDK/bin/java.exe" \
  --build-tools "$statue_android_player/SDK/build-tools/36.0.0" \
  --application-id com.projectstatue.qa.watersort --version-name 0.1.0 --version-code 1 \
  --require-library libil2cpp.so --require-library libunity.so \
  --forbid-permission com.android.vending.BILLING \
  --forbid-permission com.google.android.gms.permission.AD_ID
```

This reports the manifest identity, API levels and permissions, verifies the APK signature, and checks the ZIP alignment of uncompressed shared libraries for 16 KB pages. Check the shared libraries' ELF program headers and use a 16 KB device for full page-size compatibility testing. [Android 16 KB verification steps](https://developer.android.com/guide/practices/page-sizes)

## Private bundle packaging check

`python3 scripts/unity.py android-bundle-check` exports a non-development Gradle project under `Builds/AndroidBundleCheck/` using `com.projectstatue.qa.bundlecheck`, version name `0.1.0` and version code `1`. Review `reports/android-bundle-check.log`, the `launcher` release signing configuration and the same Option C checks as the release export. This lets us exercise unsigned bundle packaging with a temporary ID before a permanent ID is cleared.

## Prepare an unsigned release bundle

Once the founders clear the permanent Android application ID and select the version, run the release Gradle export. Use a version code greater than any previous upload for that ID. The shell variables below refer to founder-selected values. [Android application IDs](https://developer.android.com/build/configure-app-module#set-application-id) · [Android versioning](https://developer.android.com/studio/publish/versioning)

```sh
python3 scripts/unity.py version && python3 scripts/unity.py android-export \
  --application-id "$statue_android_release_id" \
  --version-name "$statue_android_version_name" \
  --version-code "$statue_android_version_code"
```

The QA build and Gradle export both use ARM64 with IL2CPP. The export applies Unity’s Export Project and Export for App Bundle settings, non-development build options and the Option C release checks. It creates a fresh Gradle project under `Builds/AndroidRelease/` and records the path in `reports/android-export.log`. Export stops at the Gradle project and restores the prior Unity Android settings. [Unity Android player settings](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/class-player-settings) · [Unity Android build options](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/building-and-delivering/build-settings)

Inspect the exported `launcher` module for the approved ID, version and release build type. Verify its release variant has no signing configuration before running the Gradle `:launcher:bundleRelease` task. The resulting unsigned bundle belongs under `launcher/build/outputs/bundle/release/`. Check the merged manifest, test assembly exclusion and signature state before archiving the build for review. [Android release builds](https://developer.android.com/build/build-for-release) · [Command-line bundle builds](https://developer.android.com/build/building-cmdline)

Run the same verifier against the unsigned `.aab` with `--java` for the JDK and `--bundletool` for the official standalone JAR. Pass the expected identity for the selected export and the library and permission checks above. The AAB check verifies the base manifest, non-debuggable flag, standard JAR signature entries and 16 KB ZIP alignment request. Record the result and artifact hash separately from any signed build. [Bundletool](https://developer.android.com/tools/bundletool) · [AAB alignment](https://developer.android.com/guide/practices/page-sizes)

Upload signing, Play App Signing, Play Console account setup and submission are founder-controlled steps. Review current target SDK, testing track requirements, data safety, content rating, audience and listing policy before preparing a signed candidate. Store screenshots must show actual gameplay. [Play Console requirements](https://support.google.com/googleplay/android-developer/) · [Release checklist](RELEASE_CHECKLIST.md)

The current hardened APK and unsigned QA AAB paths, reproducible checks and hashes are in the [verified private Android binaries](../../reports/android-release-candidate-audit.md#verified-hardened-android-binaries).
