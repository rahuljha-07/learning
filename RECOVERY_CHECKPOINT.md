# Project Statue recovery checkpoint

Updated December 8, 2026 EST. The WSL repository at `/home/rahuljha/project/water-sort` is authoritative. The native Unity checkout is `C:\Users\ASUS\source\water-sort` at `/mnt/c/Users/ASUS/source/water-sort`. Both have local `main` at `bf61dad`. The native source was clean before launch.

| Item | State |
|---|---|
| Last completed | Q01/Q02 editor acceptance for the hardened game. Native Edit Mode XML records 63 passed, and Play Mode XML records 18 passed including the pointer raycast and portrait tour. Both suites have zero failures or skips. All eight new PNGs were inspected. |
| Current | F03/Q04 Android packaging of the hardened game. A native `android` build and a standalone Gradle retry are active. |
| Next | Verify the hardened APK and the unsigned QA AAB with the installed SDK and pinned bundletool. Reconcile Unity-generated settings. |
| Files | `3103e9f` holds save recovery and portable regressions. `f897fb9` holds the UI and pointer changes. `c5f11dc` adds build and artifact tooling and QA art. `bf61dad` captures Unity's art import metadata. Pending WSL edits are handoff, decisions, notices, provenance and release docs. |
| Existing artifacts | `Builds/verification-baseline/Statue-dev-b2825cb.apk` is the verified first ARM64 APK. `Builds/VisualEvidence` contains the eight improved Unity portrait captures. `Builds/AndroidBundleCheck/1-20261208-161850065` contains the completed non-development Unity export. |
| Test results | Latest native results are `reports/editmode.xml` and `reports/playmode.xml`. Portable verification passed 61 NUnit, 15 Python content and 25 launcher, sync and artifact verifier tests. All original 100 levels replayed. |
| Processes | Unity `python3 scripts/unity.py android` logs to native `reports/android.log`. Gradle `:launcher:bundleRelease` is retrying with repository access at `reports/android-bundle-gradle-online.log`. The earlier offline command exited because `com.android.tools.lint:lint-gradle:32.1.1` was missing from the cache. |
| Blockers | Android ADB lists no device. The separate emulator SDK root has no accepted license record. iOS needs macOS, Unity iOS Build Support and Xcode. Physical-device metrics and founder IP, brand, distribution and research reviews remain pending. |

## Exact next action

1. Inspect the two named logs and check for active Unity and Gradle processes before relaunching either. The retained `android-bundle-gradle.log` records the offline failure. Resume Gradle from the existing export folder with the Unity-managed OpenJDK and Gradle 9.3.1.
2. Verify `Builds/Statue-dev.apk` as `com.projectstatue.qa.watersort`. Verify the release bundle under the export's `launcher/build/outputs/bundle/release` as `com.projectstatue.qa.bundlecheck`. Both use version `0.1.0`, code `1`, and ARM64. For the AAB require unsigned, non-debuggable, 16 KB aligned and without internet, billing or advertising-ID permissions. Use the [Android runbook](docs/release/ANDROID_PUBLISHING.md) and preserve artifact hashes in the [verification report](reports/android-release-candidate-audit.md).
3. Review native `git status` before synchronizing. Unity can serialize its provisional fallback app ID and reorder empty icon slots. Compare against HEAD and retain any independent founder changes. Finish the documentation and local checkpoints, then verify the two checkouts agree.
