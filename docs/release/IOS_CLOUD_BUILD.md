# Cloud macOS handoff for iOS compilation

Use a founder-approved private macOS host with full Xcode to compile the existing verified Windows export. This path needs the complete Xcode export and the compile script. It keeps the authoritative Unity repository local. The compile uses the private `com.projectstatue.qa.bundlecheck` identity from the export and disables signing. This handoff is prepared locally. A provider, upload, and build run still require founder approval. [Verified iOS export](../../reports/ios-project-verification.md) · [Xcode tools](https://developer.apple.com/documentation/xcode/installing-the-command-line-tools/)

| Path | Fit and prerequisites |
|---|---|
| Private macOS host with shell access | Compile the exported project directly. Approve the host, transfer, retention and cost before use. Check available Xcode and disk space for the input, extracted project and build output. AWS EC2 Mac is one example and uses Dedicated Hosts with a 24-hour minimum allocation. [EC2 Mac considerations](https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/ec2-mac-instances.html#ec2-mac-instances-considerations) |
| GitHub-hosted macOS | Viable later with an approved private repository and a private path for the export. Use a manually dispatched workflow on the default branch and a versioned runner label such as `macos-15`. Select and record the actual Xcode version on the runner. Private compute and artifact storage draw from account allowances and may incur charges. [Runner labels](https://docs.github.com/en/actions/reference/runners/github-hosted-runners) · [Manual dispatch](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/manually-run-a-workflow) · [Billing](https://docs.github.com/en/billing/concepts/product-billing/github-actions) |
| Unity Build Automation | A future source-based CI path. It requires an approved hosted source-control connection, a configured Unity project and matching Unity/Xcode versions. The documented iOS signing workflow uses a certificate and provisioning profile. The organization controls allowance, usage billing and credentials. [Source control](https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system) · [Builder versions](https://docs.unity.com/en-us/build-automation/reference/available-xcode-versions) · [iOS signing](https://docs.unity.com/en-us/build-automation/sign-build-artifacts/sign-an-ios-application) · [Usage](https://docs.unity.com/en-us/build-automation/pricing-and-usage) |

The approved collaboration remote hosts the public source. For this compile, transfer the existing export through an approved private channel to a private macOS host. Select a compatible Xcode with the iPhoneOS SDK and its first-launch setup complete. Prefer Xcode 26 with the iOS 26 SDK for evidence close to the eventual submission environment. Check Apple’s SDK requirements again for a release upload. [Unity iOS build stages](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process) · [Apple submission requirements](https://developer.apple.com/support/upcoming-requirements/)

## Prepare a local handoff

From the authoritative WSL checkout, identify the latest verified export from the [verification report](../../reports/ios-project-verification.md). The checked local handoff for this export already exists under `Builds/iOSCloudHandoff/1-20261209-020431736`. To prepare another, archive the whole parent directory, including `Data`, `Libraries`, `Il2CppOutputProject`, `UnityFramework` and the Xcode project. Keep the archive outside Git.

```bash
(
  set -euo pipefail
  statue_export='/mnt/c/Users/ASUS/source/water-sort/Builds/iOSProjectCheck/1-20261209-020431736'
  statue_handoff=$(mktemp -d "${TMPDIR:-/tmp}/statue-ios-handoff.XXXXXX")
  bash scripts/ios-cloud-compile.sh --check "$statue_export" > "$statue_handoff/export.sha256"
  tar -C "$statue_export" -czf "$statue_handoff/ios-qa-xcode.tar.gz" .
  cp scripts/ios-cloud-compile.sh "$statue_handoff/"
  cd "$statue_handoff"
  shasum -a 256 ios-qa-xcode.tar.gz ios-cloud-compile.sh export.sha256 > handoff.sha256
  printf 'Local handoff: %s\n' "$statue_handoff"
)
```

Record the export source commit from the verification report and the handoff SHA-256. When approved, transfer `ios-qa-xcode.tar.gz`, `ios-cloud-compile.sh`, `export.sha256` and `handoff.sha256` using the host’s private transfer channel. These files contain the generated game and build inputs. Signing assets, account secrets, Unity caches and private logs stay local.

## Compile after approval

From the directory containing the transferred files on the Mac, verify hashes and build. Set `DEVELOPER_DIR` to the approved Xcode’s `Contents/Developer` when several versions are installed. The compile checks the shared scheme and targets a generic physical iOS device. [Xcode command-line checks](https://developer.apple.com/library/archive/technotes/tn2339/_index.html)

```bash
(
  set -euo pipefail
  shasum -a 256 -c handoff.sha256
  mkdir ios-qa-xcode
  tar -xzf ios-qa-xcode.tar.gz -C ios-qa-xcode
  (cd ios-qa-xcode && shasum -a 256 -c ../export.sha256)
  bash ios-cloud-compile.sh ios-qa-xcode ios-compile-evidence
)
```

Keep the job exit code, `ios-compile-evidence/xcodebuild.log`, `Compile.xcresult`, export hashes and path to the resulting `Release-iphoneos` `.app`. The log records the Mac architecture, Xcode, iPhoneOS SDK and scheme and preserves Xcode failure output. A successful build with the `.app` establishes unsigned device compilation for that exact export. A later signed device build, physical QA, archive review and distribution follow the [iOS release runbook](IOS_PUBLISHING.md).
