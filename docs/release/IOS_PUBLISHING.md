# iOS export and release preparation

On a Mac, install the approved Unity Editor with iOS Build Support and a compatible Xcode. Open the project from the authoritative snapshot. The launcher expects an absolute `UNITY_EDITOR` path and uses the same scene and code as the Android build. [Unity iOS setup](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/getting-started/ios-environment-setup)

```sh
export UNITY_EDITOR='/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity'
python3 scripts/unity.py version && python3 scripts/unity.py ios
```

The launcher produces a development Xcode project in a fresh subfolder under `Builds/iOS/` using `com.projectstatue.qa.watersort`, version `0.1.0` and build `1`. Check the exit status and use `reports/ios.log` to find the subfolder. Confirm that `Unity-iPhone.xcodeproj/project.pbxproj` exists. Record the Xcode version and run `xcodebuild -list -project "$statue_ios_xcodeproj"` on that `.xcodeproj` to inspect its targets and schemes. Xcode compilation, signing and installation are separate checks. [Unity Xcode project structure](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-introducing/structure-of-xcode-project) · [Xcode command-line checks](https://developer.apple.com/library/archive/technotes/tn2339/_index.html)

After the founders approve the permanent bundle identifier and version, `ios-export` creates a separate non-development Xcode project under `Builds/iOSRelease/`. The command expects a three-part numeric marketing version and a positive numeric build number of up to three parts. Inspect `reports/ios-export.log` and the generated Info.plist and Xcode settings for the intended identity and version. The export runs without configured automatic signing, a signing team or a provisioning profile. [Apple marketing version](https://developer.apple.com/documentation/bundleresources/information-property-list/cfbundleshortversionstring) · [Apple build number](https://developer.apple.com/documentation/bundleresources/information-property-list/cfbundleversion)

```sh
python3 scripts/unity.py version && python3 scripts/unity.py ios-export \
  --application-id "$statue_ios_release_id" \
  --version-name "$statue_ios_version_name" \
  --version-code "$statue_ios_build_number"
```

The founders select a cleared permanent bundle identifier, build number, team, provisioning and capabilities. Validate an Xcode build and an iPhone smoke session with founder-managed device signing. Record the Xcode and SDK versions, device model, OS and checks performed. Leave the archive and App Store Connect upload for the separately approved release workflow. [Apple build requirements](https://developer.apple.com/news/upcoming-requirements/) · [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)

During export review, inspect `UnityFramework/PrivacyInfo.xcprivacy` and the privacy report from the actual archive. Unity 6000.3 supplies the required-reason declaration for its PlayerPrefs adapter. Review the generated consolidated manifest, platform backups and disclosures against Option C before distribution. Review age rating, IP clearance and actual device media. Use TestFlight with approved testers after those gates. The local workflow requires macOS with Xcode. A successful Windows build provides Windows evidence only. [Unity privacy manifest behavior](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/apple-privacy-manifest-policy) · [Release checklist](RELEASE_CHECKLIST.md)
