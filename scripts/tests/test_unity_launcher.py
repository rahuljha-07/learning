from contextlib import ExitStack, redirect_stderr, redirect_stdout
import io
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch

from scripts import unity


PASSING_XML = '<test-run result="Passed" total="1" passed="1" failed="0" />'


class UnityLauncherTests(unittest.TestCase):
    def setUp(self):
        contexts = ExitStack()
        self.addCleanup(contexts.close)
        self.root = Path(contexts.enter_context(tempfile.TemporaryDirectory())).resolve()
        self.reports = self.root / "reports"
        self.reports.mkdir()
        self.editor = str(Path(sys.executable).resolve())
        self.stdout = contexts.enter_context(redirect_stdout(io.StringIO()))
        self.stderr = contexts.enter_context(redirect_stderr(io.StringIO()))
        contexts.enter_context(patch.object(unity, "PROJECT_ROOT", self.root))
        contexts.enter_context(patch.dict(unity.os.environ, {"UNITY_EDITOR": self.editor}))
        self.run_editor = contexts.enter_context(patch.object(unity.subprocess, "run"))
        self.run_editor.return_value = subprocess.CompletedProcess([], 0)

    def test_test_actions_use_separate_reports_and_unity_test_flags(self):
        def write_results(args, cwd):
            Path(args[args.index("-testResults") + 1]).write_text(PASSING_XML, encoding="utf-8")
            return subprocess.CompletedProcess(args, 0)

        self.run_editor.side_effect = write_results
        for action, platform in (("test", "EditMode"), ("play", "PlayMode")):
            with self.subTest(action=action):
                result = self.reports / f"{platform.lower()}.xml"
                self.assertEqual(unity.main([action]), 0)
                self.run_editor.assert_called_with(
                    [
                        self.editor,
                        "-batchmode",
                        "-projectPath", str(self.root),
                        "-logFile", str(self.reports / f"{action}.log"),
                        "-runTests",
                        "-testPlatform", platform,
                        "-testResults", str(result),
                    ],
                    cwd=self.root,
                )
                self.assertIn("1 passed out of 1, 0 failed", self.stdout.getvalue())

    def test_stale_xml_cannot_pass_a_run_without_results(self):
        result = self.reports / "playmode.xml"
        result.write_text(PASSING_XML, encoding="utf-8")

        with self.assertRaisesRegex(SystemExit, "did not produce"):
            unity.main(["play"])

        self.assertFalse(result.exists())

    def test_empty_failed_and_malformed_xml_are_rejected(self):
        invalid_reports = (
            ('<test-run result="Passed" total="0" passed="0" failed="0" />', "did not pass"),
            ('<test-run result="Passed" total="1" passed="0" failed="0" />', "did not pass"),
            ('<test-run result="Failed" total="1" passed="0" failed="1" />', "did not pass"),
            ('<test-run result="Passed" total="2" passed="1" failed="1" />', "did not pass"),
            ('<test-run result="Passed" total="1" failed="0" />', "Invalid NUnit"),
            ("<test-run", "Invalid NUnit"),
        )
        result = self.reports / "editmode.xml"
        def write_results(args, cwd):
            result.write_text(xml, encoding="utf-8")
            return subprocess.CompletedProcess(args, 0)

        self.run_editor.side_effect = write_results
        for xml, error in invalid_reports:
            with self.subTest(xml=xml), self.assertRaisesRegex(SystemExit, error):
                unity.main(["test"])

    def test_unity_exit_code_is_preserved(self):
        self.run_editor.return_value = subprocess.CompletedProcess([], 42)
        self.assertEqual(unity.main(["test"]), 42)
        self.assertIn("Unity exited with code 42", self.stderr.getvalue())

    def test_existing_init_and_build_actions_keep_their_editor_methods(self):
        actions = (
            ("init", [], "Initialize"),
            ("android", ["-buildTarget", "Android"], "Android"),
            ("android-bundle-check", ["-buildTarget", "Android"], "AndroidBundleCheck"),
            ("ios", ["-buildTarget", "iOS"], "IOS"),
            ("ios-project-check", ["-buildTarget", "iOS"], "IOSProjectCheck"),
            ("windows", ["-buildTarget", "win64"], "WindowsSmoke"),
        )
        for action, target_args, method in actions:
            with self.subTest(action=action), patch.object(unity.sys, "platform", "darwin"):
                self.assertEqual(unity.main([action]), 0)
                args = self.run_editor.call_args.args[0]
                self.assertEqual(args[6:], [*target_args, "-executeMethod", f"StatueBuild.{method}", "-quit"])

    def test_ios_on_linux_is_rejected_before_launch(self):
        for args in (
            ["ios"],
            ["ios-export", "--application-id", "org.example.puzzle", "--version-name", "1.2.3", "--version-code", "7"],
        ):
            with self.subTest(action=args[0]), patch.object(unity.sys, "platform", "linux"):
                with self.assertRaisesRegex(SystemExit, "Windows or macOS Unity Editor"):
                    unity.main(args)
        self.run_editor.assert_not_called()

    def test_ios_can_export_through_the_native_windows_editor(self):
        editor = self.root / "Unity.exe"
        editor.touch(mode=0o755)
        translated = {"reports": r"C:\test\reports", self.root.name: r"C:\test"}
        with patch.object(unity.sys, "platform", "linux"), patch.dict(unity.os.environ, {"UNITY_EDITOR": str(editor)}):
            with patch.object(unity, "windows_path", side_effect=lambda path: translated.get(path.name, rf"C:\test\reports\{path.name}")):
                self.assertEqual(unity.main(["ios-project-check"]), 0)

        args = self.run_editor.call_args.args[0]
        self.assertEqual(args[2:6], ["-projectPath", r"C:\test", "-logFile", r"C:\test\reports\ios-project-check.log"])
        self.assertEqual(args[6:], ["-buildTarget", "iOS", "-executeMethod", "StatueBuild.IOSProjectCheck", "-quit"])

    def test_release_export_passes_platform_and_version_to_the_editor(self):
        for action, target, method, build in (
            ("android-export", "Android", "AndroidExport", "17"),
            ("ios-export", "iOS", "IOSExport", "17.1"),
        ):
            with self.subTest(action=action), patch.object(unity.sys, "platform", "darwin"):
                result = unity.main([
                    action, "--application-id", "org.example.puzzle",
                    "--version-name", "1.2.3", "--version-code", build,
                ])
                self.assertEqual(result, 0)
                args = self.run_editor.call_args.args[0]
                self.assertEqual(args[6:], [
                    "-buildTarget", target, "-executeMethod", f"StatueBuild.{method}", "-quit",
                    "-statueApplicationId", "org.example.puzzle", "-statueVersionName", "1.2.3", "-statueVersionCode", build,
                ])

    def test_android_export_requires_all_release_metadata(self):
        options = ["--application-id", "org.example.puzzle", "--version-name", "1.2.3", "--version-code", "17"]
        for index in range(0, len(options), 2):
            with self.subTest(omitted=options[index]), self.assertRaises(SystemExit):
                unity.main(["android-export", *options[:index], *options[index + 2:]])
        self.run_editor.assert_not_called()

    def test_android_release_metadata_cannot_override_the_qa_build(self):
        with self.assertRaises(SystemExit):
            unity.main(["android", "--application-id", "org.example.puzzle"])
        self.run_editor.assert_not_called()

    def test_missing_or_relative_editor_is_rejected_before_launch(self):
        for path in ("", "relative-editor", str(self.root / "missing-editor")):
            with self.subTest(path=path), patch.dict(unity.os.environ, {"UNITY_EDITOR": path}):
                with self.assertRaisesRegex(SystemExit, "absolute path"):
                    unity.main(["test"])
        self.run_editor.assert_not_called()

    def test_version_probe_respects_the_project_pin_without_opening_the_project(self):
        settings = self.root / "ProjectSettings"
        settings.mkdir()
        (settings / "ProjectVersion.txt").write_text("m_EditorVersion: 6000.3.30f1\n", encoding="utf-8")
        self.run_editor.return_value = subprocess.CompletedProcess([], 0, "6000.3.30f1\n", "")

        self.assertEqual(unity.main(["version"]), 0)
        self.run_editor.assert_called_once_with(
            [self.editor, "-version"], capture_output=True, text=True, timeout=15
        )
        self.assertIn("6000.3.30f1 matches", self.stdout.getvalue())

        self.run_editor.return_value = subprocess.CompletedProcess([], 0, "6000.3.0f1\n", "")
        with self.assertRaisesRegex(SystemExit, "differs from the project pin"):
            unity.main(["version"])

    def test_windows_editor_under_wsl_receives_native_project_log_and_results_paths(self):
        editor = self.root / "Unity.exe"
        editor.touch(mode=0o700)
        result = self.reports / "editmode.xml"
        native_root = r"C:\Project With Spaces\Water Sort"
        translations = {
            self.root: native_root,
            self.reports / "test.log": native_root + r"\reports\test.log",
            result: native_root + r"\reports\editmode.xml",
        }

        def write_results(args, cwd):
            result.write_text(PASSING_XML, encoding="utf-8")
            return subprocess.CompletedProcess(args, 0)

        self.run_editor.side_effect = write_results
        with (
            patch.object(unity.sys, "platform", "linux"),
            patch.dict(unity.os.environ, {"UNITY_EDITOR": str(editor)}),
            patch.object(unity, "windows_path", side_effect=translations.__getitem__),
        ):
            self.assertEqual(unity.main(["test"]), 0)

        self.run_editor.assert_called_once_with(
            [
                str(editor), "-batchmode", "-projectPath", translations[self.root],
                "-logFile", translations[self.reports / "test.log"],
                "-runTests", "-testPlatform", "EditMode", "-testResults", translations[result],
            ],
            cwd=self.root,
        )
