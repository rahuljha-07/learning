# Windows foundation evidence · 2026-12-08

## Host and tool inventory

| Check | Observed result |
|---|---|
| `Get-CimInstance Win32_OperatingSystem`, `uname -srm`, `findmnt -T .` and `findmnt -T /mnt/c` | Windows 11 Home Single Language, build 26300, 64-bit. Ubuntu 22.04.5 on WSL2, Linux 6.18.58.1 x86_64, project on ext4. Windows C: is accessible through WSL's 9p mount. |
| Windows installed-app registry, `Get-AppxPackage UnityTechnologies.UnityHub`, App Paths, Start apps, conventional Program Files and user install roots, and license-marker existence | No Unity Hub, Editor or activation marker was found before setup. Checks did not read license contents. |
| Android tools, modules, device paths and `Get-PnpDevice -PresentOnly` | No Android Build Support, SDK/NDK, ADB, emulator or Android-named present device was found before setup. Windows had a Temurin 17 runtime without `javac`. Device transport was unverified. |
| `git --version`, `git.exe --version`, `py.exe -0p` | WSL Git 2.34.1 and native Git 2.47.1.windows.2. Python 3.10.12 in WSL. Windows has the Python launcher but no native interpreter. |
| `wslpath -w` and Windows PowerShell `Test-Path` | Windows could read the WSL project at its UNC path. `cmd.exe` warned about UNC working directories and used `C:\Windows` instead. A Windows executable receives POSIX path arguments verbatim, so the WSL project runner translates project, log and XML paths for Windows Unity. |
| Native and WSL Git configuration | Before initialization the source had no `.git`. Both hosts have configured author identity. Windows also has a system credential-helper configuration. Configuration keys were checked without printing identity email values or reading credential stores. |

## Setup executed

- Verified Unity's release API listed `6000.3.30f1`, revision `2fdaaa454674`, as the latest 6.3 LTS patch on December 8. Founder approved D06 and the project pin was changed after the old pin was captured in Git. `6000.3.27f2` was the first 6.3 patch for Unity's eMudhra certificate and Brotli decoder advisories. [Unity release](https://unity.com/releases/editor/whats-new/6000.3.30f1) · [Security advisories](https://discussions.unity.com/t/unity-protection-addressing-the-emudhra-and-brotli-security-vulnerabilities/1740774)
- Downloaded the x64 Hub MSIX from Unity's CDN. Windows `Get-AuthenticodeSignature` returned `Valid` for Unity Technologies. SHA-256 `547dc633c75792f8d11f9051047604e68f17d58f15be2acafb41816cd9e6655f`. `Add-AppxPackage -Path` completed successfully. `Get-AppxPackage UnityTechnologies.UnityHub` reported `4.0.2.65535`, X64, `Ok`. `Start-Process unityhub.exe` launched the Hub. Founder sign-in and license activation are separate steps. [Microsoft package installation path in Unity docs](https://docs.unity.com/en-us/hub/install-hub-win-mac#nothing-happens-when-i-open-the-msix-file-or-windows-asks-which-app-to-use)
- The installed Hub contains an embedded CLI. A direct PowerShell launch of its executable from the protected MSIX directory failed with `Access is denied`. This path did not start an Editor installer.
- Verified the checksum and Windows signature of the vendor's standalone Unity CLI 1.3.0. The native `unity --non-interactive install 6000.3.30f1 -m android --cm` command resolved the Android child modules and returned exit 6 because they require license acceptance. A founder can review and accept those terms in Hub. The command used no EULA acceptance flag.
- Retried with `unity --non-interactive install 6000.3.30f1` to install the approved Editor separately. The CLI started downloading the Windows x64 editor. Completion, activation and import need separate verification.
- The founder reported Unity Personal activation on December 8. The pinned package finished downloading, waited for the separate 6000.6.12f1 installation, then started extraction. PowerShell observed `UnitySetup64-6000.3.30f1` running. The native checkout still specified 6000.3.30f1 and the pinned editor's Android SDK and ADB paths were absent.
- At 01:03 EST the audit confirmed `Install complete`, installer exit 0, and Windows executable product version `6000.3.30f1_2fdaaa454674`. Per the founder's audit-only instruction, the queued WSL launcher was cancelled before opening Unity and returned 143. The Windows installer was allowed to finish. Only Hub and the licensing client remained among the checked Unity processes. The native checkout still had no Unity logs/XML, scene, package lock, `.meta` or mobile artifact. [Audit and review hold](project-status-audit-2026-12-08.md)

## Local Git baseline

Initialized only the WSL repository with `git init -b main`, inspected its staged contents and ran `git diff --cached --check`. The audit read the 117 staged Git blobs and found no matches for common credential signatures, binary payloads, build/caches, private signing files or raw test report formats. Local NUnit TRX and Unity logs are ignored and portable test summaries are tracked. Initial commit `dc9ae5fa7a08` is unsigned, with a project-local placeholder identity for that commit. The founder's configured identities remain in place.

Fetched the baseline into the newly approved native checkout via a local Git bundle and switched it to `main`. There are no Git remotes in either checkout. Windows initially expanded LF to CRLF in 95 text files. A byte check established that line endings accounted for the differences. The native checkout was normalized to the same bytes as the baseline, and the project now declares LF checkout in `.gitattributes`. The level catalog kept SHA-256 `f207f2006fb3090b2b2f50a7abab464e3b6e833f739241f0f01b5bf92856e5ba`.

## Checks executed

| Command or check | Result |
|---|---|
| `python3 tools/levels.py` from a clean `git archive HEAD` extraction of the baseline | Exit 0. All 100 stored solutions replayed. |
| `python3 -m unittest tools.test_levels` from the same extraction | Exit 0. 11 passed. |
| `python3 -m unittest discover -s scripts/tests -v` from the same extraction | Exit 0. Nine passed, including exact pin comparison and Windows path argument construction. These run against a mocked Editor. |
| `dotnet test scripts/logic-tests/Statue.Logic.Tests.csproj --nologo --configuration Release` from the same extraction | Exit 0. 38 passed, 0 failed, 0 skipped. .NET SDK 10.0.404. |
| Browser prototype | 7 Chromium and 6 Windows Edge cases passed. [Prototype evidence and instructions](reef-playtest-wsl-2026-12-08.md) |

Unity import, actual Editor tests, visuals and Android playability each require evidence from the installed and activated Editor. [Windows runbook](../docs/engineering/WINDOWS_FOUNDATION.md) · [Status and gates](../STATUS.md)
