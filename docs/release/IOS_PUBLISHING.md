# iOS export and release preparation

## Export the Xcode project

Install iOS Build Support for the pinned Unity 6000.3.30f1 Editor. Unity publishes the module for Windows x64 and macOS. Either Editor can export the Xcode project. A compatible Xcode installation on macOS compiles the iOS application. [Unity 6000.3.30f1 component installers](https://unity.com/releases/editor/whats-new/6000.3.30f1) · [Unity iOS build process](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process)

On Windows, close any Editor using the project and synchronize the native checkout first. Run this from the authoritative WSL repository. WSL Python launches the native Windows Editor against the NTFS checkout. [Unity sync workflow](../engineering/UNITY_SYNC.md)

```sh
export UNITY_EDITOR='/mnt/c/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe'
python3 scripts/sync-unity.py check &&
  cd /mnt/c/Users/ASUS/source/water-sort &&
  python3 scripts/unity.py version &&
  python3 scripts/unity.py ios
```

On macOS, use the authoritative source snapshot and set `UNITY_EDITOR` to the corresponding macOS executable.

```sh
export UNITY_EDITOR='/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity'
python3 scripts/unity.py version && python3 scripts/unity.py ios
```

The `ios` command produces a development project in a fresh subfolder under `Builds/iOS/` using `com.projectstatue.qa.watersort`, version `0.1.0` and build `1`. Use `ios-project-check` in the same checkout to exercise a non-development export under `Builds/iOSProjectCheck/` with the temporary `com.projectstatue.qa.bundlecheck` identifier, version `0.1.0` and build `1`. The logs are `reports/ios.log` and `reports/ios-project-check.log`.

After the founders approve the permanent bundle identifier and version, `ios-export` creates a separate non-development project under `Builds/iOSRelease/`. The command expects a three-part numeric marketing version and a positive numeric build number of up to three parts. The log is `reports/ios-export.log`. The export clears configured automatic signing, team and provisioning profile for the generated project. [Apple marketing version](https://developer.apple.com/documentation/bundleresources/information-property-list/cfbundleshortversionstring) · [Apple build number](https://developer.apple.com/documentation/bundleresources/information-property-list/cfbundleversion)

```sh
python3 scripts/unity.py version && python3 scripts/unity.py ios-export \
  --application-id "$statue_ios_release_id" \
  --version-name "$statue_ios_version_name" \
  --version-code "$statue_ios_build_number"
```

## Inspect the generated project

Record the source commit and export exit status. Find the fresh output directory in the matching Unity log. Check that `Unity-iPhone.xcodeproj/project.pbxproj` is present and inspect the `Unity-iPhone` target and its `Info.plist`. Check the bundle identifier, marketing version, build number, deployment target and signing settings. Resolve any `$(...)` plist values against their Xcode build settings. For non-development exports, also check the Unity log for the Option C release guard and inspect `UnityFramework/PrivacyInfo.xcprivacy` for the consolidated privacy declarations, including Unity’s required-reason declaration for PlayerPrefs. [Unity Xcode project structure](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-introducing/structure-of-xcode-project) · [Unity privacy manifest behavior](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/apple-privacy-manifest-policy)

## Compile and test on macOS

Open or transfer the complete exported directory to a Mac. Record `xcodebuild -version` and run `xcodebuild -list -project "$statue_ios_xcodeproj"` with the exported `.xcodeproj` path. Track Xcode compilation, signing and iPhone installation separately from export inspection. The founders select the signing team, provisioning and capabilities. Use founder-managed device signing for the iPhone smoke and record the Xcode and SDK versions, device model, OS and checks performed. [Xcode command-line checks](https://developer.apple.com/library/archive/technotes/tn2339/_index.html) · [Device QA matrix](DEVICE_TEST_MATRIX.md)

Review the archive’s privacy report, platform backups, disclosures, age rating, IP clearance and actual device media before distribution. Archive, App Store Connect upload and TestFlight distribution follow the separately approved release workflow. [Apple build requirements](https://developer.apple.com/news/upcoming-requirements/) · [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/) · [Release checklist](RELEASE_CHECKLIST.md)

## Latest local project

The [iOS verification report](../../reports/ios-project-verification.md) records the inspected unsigned Windows export and its local path. On macOS, an unsigned compilation can be checked before provisioning:

```bash
xcodebuild -project "$statue_ios_xcodeproj" -scheme Unity-iPhone   -configuration Release -destination 'generic/platform=iOS'   CODE_SIGNING_ALLOWED=NO build
```

For a private macOS host, use the checked transfer archive and compile script in the [cloud handoff runbook](IOS_CLOUD_BUILD.md). The actual macOS compile, approved signing and installation remain separate device acceptance stages.
