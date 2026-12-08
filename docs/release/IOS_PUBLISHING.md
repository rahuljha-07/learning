# iOS export and release preparation

On a Mac, install the approved Unity Editor with iOS Build Support and a compatible Xcode. Open the project from the authoritative snapshot. The launcher expects an absolute `UNITY_EDITOR` path and uses the same scene and code as the Android build. [Unity iOS setup](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/getting-started/ios-environment-setup)

```sh
export UNITY_EDITOR='/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity'
python3 scripts/unity.py version && python3 scripts/unity.py ios
```

The launcher produces a development Xcode project under `Builds/iOS/`. Check the exit status, `reports/ios.log` and `Builds/iOS/Unity-iPhone.xcodeproj/project.pbxproj` before recording an export. Xcode compilation, signing and installation are separate checks. [Unity Xcode project structure](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-introducing/structure-of-xcode-project)

The founders select a cleared permanent bundle identifier, build number, team, provisioning and capabilities. Validate an Xcode build and an iPhone smoke session with founder-managed device signing. Record the Xcode and SDK versions, device model, OS and checks performed. Leave the archive and App Store Connect upload for the separately approved release workflow. [Apple build requirements](https://developer.apple.com/news/upcoming-requirements/) · [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)

Before distribution, review privacy manifests and labels, age rating, IP clearance and actual device media. Use TestFlight with approved testers after those gates. The local workflow requires macOS with Xcode. A successful Windows build provides Windows evidence only. [Release checklist](RELEASE_CHECKLIST.md)
