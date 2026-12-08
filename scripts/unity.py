"""Launch the Unity editor for tests, builds and unsigned project exports."""

import argparse
import os
from pathlib import Path
import re
import subprocess
import sys
import xml.etree.ElementTree as ET


PROJECT_ROOT = Path(__file__).resolve().parents[1]
TEST_PLATFORMS = {"test": "EditMode", "play": "PlayMode"}
EDITOR_METHODS = {
    "init": "Initialize",
    "android": "Android",
    "android-bundle-check": "AndroidBundleCheck",
    "android-export": "AndroidExport",
    "ios": "IOS",
    "ios-export": "IOSExport",
    "ios-project-check": "IOSProjectCheck",
    "windows": "WindowsSmoke",
}
BUILD_TARGETS = {
    "android": "Android",
    "android-bundle-check": "Android",
    "android-export": "Android",
    "ios": "iOS",
    "ios-export": "iOS",
    "ios-project-check": "iOS",
    "windows": "win64",
}
RELEASE_EXPORTS = ("android-export", "ios-export")
EDITOR_VERSION = re.compile(r"\b\d{4}\.\d+\.\d+[abfp]\d+\b")


def check_editor_version(editor):
    version_file = PROJECT_ROOT / "ProjectSettings" / "ProjectVersion.txt"
    expected = re.search(r"^m_EditorVersion:\s*(\S+)", version_file.read_text(encoding="utf-8"), re.MULTILINE)
    if expected is None:
        raise SystemExit(f"No pinned Unity Editor version in {version_file}.")
    try:
        process = subprocess.run([str(editor), "-version"], capture_output=True, text=True, timeout=15)
    except (OSError, subprocess.TimeoutExpired):
        raise SystemExit("Could not read Unity's version from the selected executable.") from None

    versions = set(EDITOR_VERSION.findall(process.stdout + "\n" + process.stderr))
    if process.returncode or len(versions) != 1:
        raise SystemExit("Unity did not report a single Editor version. Check the executable in Unity Hub.")
    reported = versions.pop()
    if reported != expected[1]:
        raise SystemExit(f"Editor {reported} differs from the project pin {expected[1]}.")
    print(f"Unity {reported} matches the project pin.")


def windows_path(path):
    try:
        return subprocess.check_output(["wslpath", "-w", str(path)], text=True).strip()
    except (OSError, subprocess.CalledProcessError):
        raise SystemExit("Could not translate the project path for the Windows editor using wslpath.") from None


def check_test_result(result):
    try:
        report = ET.parse(result).getroot()
        total = int(report.attrib["total"])
        passed = int(report.attrib["passed"])
        failed = int(report.attrib["failed"])
    except FileNotFoundError:
        raise SystemExit(f"Unity did not produce {result}.") from None
    except (ET.ParseError, KeyError, ValueError):
        raise SystemExit(f"Invalid NUnit test results in {result}.") from None

    if (
        report.tag != "test-run"
        or report.get("result") != "Passed"
        or not 0 < passed <= total
        or failed != 0
    ):
        raise SystemExit(f"Tests did not pass. See {result}.")

    print(f"{passed} passed out of {total}, {failed} failed. Results saved to {result}.")


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("version", *EDITOR_METHODS, *TEST_PLATFORMS))
    parser.add_argument("--application-id", help="Founder-cleared application identifier for a release export.")
    parser.add_argument("--version-name", help="User-visible version for a release export.")
    parser.add_argument("--version-code", help="Android version code or iOS build number for a release export.")
    arguments = parser.parse_args(argv)
    action = arguments.action
    release_values = (arguments.application_id, arguments.version_name, arguments.version_code)
    if action in RELEASE_EXPORTS and not all(release_values):
        parser.error(f"{action} needs --application-id, --version-name and --version-code")
    if action not in RELEASE_EXPORTS and any(value is not None for value in release_values):
        parser.error("Release settings are only accepted for android-export or ios-export")

    editor = Path(os.environ.get("UNITY_EDITOR", ""))
    windows_from_wsl = sys.platform == "linux" and editor.suffix.lower() == ".exe"
    if BUILD_TARGETS.get(action) == "iOS" and sys.platform not in ("darwin", "win32") and not windows_from_wsl:
        raise SystemExit("Use a Windows or macOS Unity Editor with iOS Build Support for Xcode project export.")

    if not editor.is_absolute() or not editor.is_file() or not os.access(editor, os.X_OK):
        raise SystemExit("Set UNITY_EDITOR to the absolute path to the installed Unity executable.")

    if action == "version":
        check_editor_version(editor)
        return 0

    editor_path = windows_path if windows_from_wsl else str
    reports = PROJECT_ROOT / "reports"
    reports.mkdir(exist_ok=True)
    log = reports / f"{action}.log"
    args = [str(editor), "-batchmode", "-projectPath", editor_path(PROJECT_ROOT), "-logFile", editor_path(log)]
    platform = TEST_PLATFORMS.get(action)
    if platform:
        result = reports / f"{platform.lower()}.xml"
        result.unlink(missing_ok=True)
        args.extend(["-runTests", "-testPlatform", platform, "-testResults", editor_path(result)])
    else:
        if target := BUILD_TARGETS.get(action):
            args.extend(["-buildTarget", target])
        args.extend(["-executeMethod", f"StatueBuild.{EDITOR_METHODS[action]}", "-quit"])
        if action in RELEASE_EXPORTS:
            args.extend([
                "-statueApplicationId", arguments.application_id,
                "-statueVersionName", arguments.version_name,
                "-statueVersionCode", arguments.version_code,
            ])

    try:
        process = subprocess.run(args, cwd=PROJECT_ROOT)
    except OSError as error:
        raise SystemExit(f"Could not launch Unity: {error}") from None

    if process.returncode:
        print(f"Unity exited with code {process.returncode}. See {log}.", file=sys.stderr)
        return process.returncode

    if platform:
        check_test_result(result)
    else:
        print(f"Unity exited successfully. Review {log} and the produced artifacts.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
