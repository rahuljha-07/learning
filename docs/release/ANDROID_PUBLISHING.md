# Android builds and release preparation

## Development APK

Install Android Build Support, Android SDK & NDK Tools, and OpenJDK for the pinned Unity Editor. The SDK terms are a separate founder action. Run the development build from the synchronized native checkout with `UNITY_EDITOR` set to the pinned executable. [Windows setup and device instructions](../engineering/WINDOWS_FOUNDATION.md)

```sh
python3 scripts/unity.py version && python3 scripts/unity.py android
```

The build uses application ID `com.projectstatue.qa.watersort`, version name `0.1.0` and version code `1`. Unity uses the SDK debug key for local installation. This ID reserves a distinct local save namespace for QA. Check `reports/android.log`, the file `Builds/Statue-dev.apk`, its SHA-256, and the APK manifest metadata before installing it on the intended ARM64 test device. Record the phone model, Android version and smoke results. [Unity Android debug signing](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/playersettings/android/usecustomkeystore) · [Android APK Analyzer](https://developer.android.com/tools/apkanalyzer)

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

Upload signing, Play App Signing, Play Console account setup and submission are founder-controlled steps. Review current target SDK, testing track requirements, data safety, content rating, audience and listing policy before preparing a signed candidate. Store screenshots must show actual gameplay. [Play Console requirements](https://support.google.com/googleplay/android-developer/) · [Release checklist](RELEASE_CHECKLIST.md)
