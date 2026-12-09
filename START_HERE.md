# Start here

Project Statue is a Unity 6.3 LTS project. The first goal for a new collaborator is to open the actual game scene and play it locally.

## 1. Get the project

On Windows, open PowerShell in the native folder where you keep projects. On macOS, use a terminal. Run:

```sh
git clone https://github.com/rahuljha-07/learning.git water-sort
cd water-sort
```

If you received the source ZIP, extract it and open the folder containing `Assets`, `Packages` and `ProjectSettings`. Git and Unity should open that same project root. The repo contains the scene, asset metadata and package lock. Unity generates its local caches during import. Build outputs and machine-specific tooling are generated on the machine running the build.

## 2. Install the pinned Editor and play

1. Install [Unity Hub](https://unity.com/download), sign in with your own Unity account, and activate the appropriate Editor license in Hub. Install the exact project pin, **Unity 6000.3.30f1 LTS**. The pin is tracked in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). [Pinned Editor download](https://unity.com/releases/editor/whats-new/6000.3.30f1)
2. In Unity Hub, choose **Projects → Add → Add project from disk** and select the project root. Open it with the pinned Editor and let the first import finish.
3. In the Unity Project window, open `Assets/Scenes/WaterSort.unity` and press **Play**. In the Game view, use a portrait aspect. Tap or click a source tube and then an empty tube or a tube with the same top color. Use **Levels**, **Daily** and **Reef** to explore the game.

Android modules are needed for an Android build. Installs in Hub can add **Android Build Support**, **Android SDK & NDK Tools** and **OpenJDK** to the pinned Editor. **iOS Build Support** is needed to export the Xcode project. An actual iOS compile requires macOS and Xcode. [Windows and Android setup](docs/engineering/WINDOWS_FOUNDATION.md) · [iOS build instructions](docs/release/IOS_PUBLISHING.md)

## 3. Open the checkout in Codex

Open this checkout as the workspace. You can start with the following prompt.

> Read AGENTS.md, START_HERE.md, STATUS.md, RECOVERY_CHECKPOINT.md, PROJECT_CONTEXT.md, DECISIONS.md and MASTER_PLAN.md. Read the latest delivery and verification reports under reports/. Use my current checkout and tools. Help me install the required Unity version, open Assets/Scenes/WaterSort.unity, and verify the game runs. Follow the existing project decisions and preserve the original puzzle IDs. Record only the checks you actually run.

The founding workstation uses an authoritative WSL checkout and a synchronized native Windows Unity checkout. Its absolute paths in the reports describe the machines that produced the evidence. A new collaborator can use one native Windows checkout for Unity and Codex. If you use WSL with Windows Unity, put the Unity checkout on the native Windows filesystem and use the [synchronization workflow](docs/engineering/UNITY_SYNC.md) with your own paths. Keep your Unity scene, metadata and settings changes coordinated with the other contributor.

For the standing development brief, see [MASTER_PROMPT.md](MASTER_PROMPT.md) and the [agent strategy](docs/engineering/AI_AGENT_STRATEGY.md). The [delivery report](reports/RELEASE_CANDIDATE_DELIVERY.md) and [requirements audit](reports/final-requirements-audit.md) describe existing evidence and acceptance limits. The original developer's local APK, AAB, emulator and Unity logs are referenced there. Build and test on your machine to generate your own evidence.

## 4. Run checks or build

For checks without Unity, install Python 3.10 or newer and run these commands from the project root. In WSL or macOS, use `python3` if that is your executable name.

```sh
python -m unittest tools.test_levels tools.test_append_levels
python tools/levels.py
```

For native Windows Unity batch checks, close the interactive Editor and use PowerShell from the native project root. Point `UNITY_EDITOR` to the actual Unity executable if Hub uses a custom installation directory.

```powershell
$env:UNITY_EDITOR = 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
python scripts/unity.py version
python scripts/unity.py test
python scripts/unity.py play
# Optional, after adding the Android modules
python scripts/unity.py android
```

The Android command creates `Builds/Statue-dev.apk` for local development. Native logs and NUnit results go to `reports/`. On Windows you can also run `python scripts/unity.py windows` for the desktop smoke build. Portable C# logic tests use the .NET 10 SDK and `dotnet test scripts/logic-tests/Statue.Logic.Tests.csproj`. A cloud checkout without an installed, licensed Unity Editor can run the portable checks. Unity and emulator verification use the environment equipped to run them. [Android build runbook](docs/release/ANDROID_PUBLISHING.md) · [Emulator runbook](docs/engineering/ANDROID_EMULATOR.md)
