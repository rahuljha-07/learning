# Verified Windows iOS project export

On December 8, 2026, the native Unity 6000.3.30f1 Editor had iOS Build Support installed. Captured 19 empty, generated iPhone icon slots at `ebc916c` and checked matching Git commits before the first native launch. The earlier elevation cancellation remains historical. [Pinned Unity modules](https://unity.com/releases/editor/whats-new/6000.3.30f1) · [iOS export and compile stages](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process)

| Snapshot | Actual result |
|---|---|
| `ebc916c` | Native `python3 scripts/unity.py ios-project-check` exited 0. Passed all 100 catalog replays and the Option C release guard. The project had five scaled device icons and lacked the 1024-pixel marketing entry. First log `reports/ios-project-check-first.log`. |
| `3bf877e` | Marketing icon support initially hit C# compiler error CS0104 because the platform namespace also defines a build pipeline. Preserved `reports/ios-project-check-icon-compile.log`. Verified the Editor had exited before moving its abandoned zero-byte lock. Narrowed the import to the iOS icon type. |
| `c0a680b` | Native `python3 scripts/unity.py ios-project-check` exited 0. Unity reported iOS with `BuildOptions.None`, 530,933,177 bytes, and catalog and Option C guards passed. Native `reports/ios-project-check.log`. |

The export at `c0a680b` is `C:\Users\ASUS\source\water-sort\Builds\iOSProjectCheck\1-20261208-210306173\Unity-iPhone.xcodeproj`. Copy the whole parent export for Xcode. [iOS runbook](../docs/release/IOS_PUBLISHING.md)

- Xcode settings select `com.projectstatue.qa.bundlecheck`, version `0.1.0`, build `1`, deployment target iOS 15.0, and arm64/Metal device capabilities. The app has manual provisioning settings with empty team and profile fields. No provisioning or signature files were found. The QA ID is temporary.
- Consolidated `UnityFramework/PrivacyInfo.xcprivacy` has no tracking domains or collected-data entries and declares the Unity UserDefaults reason `CA92.1` along with boot time, timestamp and disk space reasons.
- The IL2CPP v39 image table has 28 records and the four expected Studio assemblies. Checked test, NUnit, purchase, advertising and analytics assemblies are absent.
- The AppIcon catalog has six entries. The 1024×1024 RGB marketing image matches the original private QA art with maximum mean per-channel pixel difference of 0.21. App Store naming, public artwork and signing remain founder decisions. [Apple AppIcon requirements](https://developer.apple.com/documentation/Xcode/configuring-your-app-icon) · [Unity marketing icon slots](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/ios/iosplatformiconkind/marketing)

| Export file | SHA-256 |
|---|---|
| `Unity-iPhone.xcodeproj/project.pbxproj` | `bee714ea95b9d5be73ff84f6a819b011155f6cf10c180ef496c4ddffeadad925` |
| `UnityFramework/PrivacyInfo.xcprivacy` | `cc12b26e737396e847202af5824d415682adecb4e0e2d9571214f5c4089fb86f` |
| `Data/Managed/Metadata/global-metadata.dat` | `7c1950028b8c4d5f9b33ac173fb73f1dcd70ed05dc98316f51453d21b1c8a71d` |
| `Unity-iPhone/Images.xcassets/AppIcon.appiconset/Icon-Store-1024.png` | `b229a2370e0874c55bdefd98e25e5998c3c94c3db689df9195e043ef4151ab86` |

This is an inspected, unsigned Xcode project export. Xcode compile, signing, installation and physical QA are separate acceptance stages.

## Refreshed private export

The synchronized Windows Editor at `cb7b87b` ran `python3 scripts/unity.py ios-project-check` and exited **0**. Passed the catalog and Option C guards with the current shared entitlement boundary. The latest full Xcode project is `Builds/iOSProjectCheck/1-20261209-020431736` in the native checkout. The build log is `reports/ios-project-check.log` and the static inspection is `reports/ios-candidate-static-verification.log`.

- App target settings and the plist still select `com.projectstatue.qa.bundlecheck`, version 0.1.0 (1), minimum iOS 15.0, arm64 and Metal. The generated app target uses manual provisioning with team and profile blank. The export contains no provisioning profiles or code signatures.
- The six AppIcon entries include the 1024×1024 RGB private QA icon. Its SHA-256 stays `b229a2370e0874c55bdefd98e25e5998c3c94c3db689df9195e043ef4151ab86`.
- The consolidated privacy manifest retains the four required-reason API declarations and has no declared tracking or collected-data entries. Its SHA-256 stays `cc12b26e737396e847202af5824d415682adecb4e0e2d9571214f5c4089fb86f`.
- The 28-record IL2CPP image table contains the four expected Studio assemblies with no flagged test, purchase, advertising or analytics images. The new managed metadata SHA-256 is `d7e84f3fe1c747e942153e0ff044a59f314ef3f63a4fa7f35bd2a14f3618191a`. The project file hash stays `bee714ea95b9d5be73ff84f6a819b011155f6cf10c180ef496c4ddffeadad925`.

The [cloud runbook](../docs/release/IOS_CLOUD_BUILD.md) covers later unsigned Xcode compilation on founder-approved macOS. No macOS compile or iOS install was attempted in Windows.

The cloud handoff is under `Builds/iOSCloudHandoff/1-20261209-020431736`. The complete `ios-qa-xcode.tar.gz` is **168,209,011 bytes** with SHA-256 `a5677427d60b3d2c923d54181715f17a9c0785b7119d307c537dd2e24ced3290`. The three transport hashes passed. The archive extracted to a fresh WSL directory and all six required export files matched their source hashes. A second script preflight on the extracted directory produced the same manifest. The four transfer files include the archive, compile script and both checksum manifests. No host was provisioned and the handoff stayed local.
