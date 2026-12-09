"""Deterministic checks for the smoke runner with ADB responses supplied by tests."""

import base64
from contextlib import redirect_stderr
import hashlib
import io
import json
from pathlib import Path
import struct
import subprocess
import tempfile
import unittest
from unittest.mock import call, patch
import zlib

from scripts import android_smoke as smoke


def adb_result(output="", returncode=0):
    return subprocess.CompletedProcess([], returncode, stdout=output.encode("utf-8"), stderr=b"")


def make_slot(payload, revision="7", format_version=1):
    body = revision + "\n" + json.dumps(payload, ensure_ascii=False, separators=(",", ":"))
    digest = base64.b64encode(hashlib.sha256(body.encode("utf-8")).digest()).decode("ascii")
    return f"StatueSave/{format_version} {digest}\n{body}"


class AndroidSmokeTargetTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory(prefix="statue-android-smoke-test-")
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name).resolve()
        self.adb = self.root / "adb"
        self.output = self.root / "evidence"
        self.serial = "emulator-5554"

    def reject(self, serial, message, responses, permitted_calls):
        arguments = [
            "--adb", str(self.adb), "--serial", serial, "--apk", str(self.root / "missing.apk"),
            "--sha256", "0" * 64, "--output", str(self.output),
        ]
        with patch.object(smoke, "run", side_effect=responses) as adb:
            with self.assertRaisesRegex(SystemExit, message):
                smoke.main(arguments)
            self.assertEqual(adb.call_args_list, permitted_calls)
        self.assertFalse(self.output.exists())

    def test_physical_serial_is_refused_before_any_adb_call(self):
        self.reject("USB_DEVICE_SERIAL", "Select an emulator serial", [], [])

    def test_offline_selected_emulator_is_refused_without_using_an_online_neighbor(self):
        devices = adb_result("List of devices attached\nemulator-5554\toffline\nemulator-5556\tdevice\n")
        self.reject(self.serial, "not an online ADB emulator", [devices], [call(self.adb, "devices")])

    def test_online_emulator_shaped_serial_needs_guest_emulator_properties(self):
        devices = adb_result("List of devices attached\nemulator-5554\tdevice\n")
        self.reject(self.serial, "does not identify itself as an emulator",
                    [devices, adb_result("0\n"), adb_result("\n")],
                    [
                        call(self.adb, "devices"),
                        call(self.adb, "-s", self.serial, "shell", "getprop", "ro.boot.qemu"),
                        call(self.adb, "-s", self.serial, "shell", "getprop", "ro.kernel.qemu"),
                    ])

    def test_booting_guest_is_refused_after_read_only_eligibility_checks(self):
        devices = adb_result("List of devices attached\nemulator-5554\tdevice\n")
        self.reject(self.serial, "Wait for Android to finish booting",
                    [devices, adb_result("1\n"), adb_result("\n"), adb_result("0\n")],
                    [
                        call(self.adb, "devices"),
                        call(self.adb, "-s", self.serial, "shell", "getprop", "ro.boot.qemu"),
                        call(self.adb, "-s", self.serial, "shell", "getprop", "ro.kernel.qemu"),
                        call(self.adb, "-s", self.serial, "shell", "getprop", "sys.boot_completed"),
                    ])

    def test_a_guest_with_existing_progress_is_never_reinstalled(self):
        apk = self.root / "test.apk"
        apk.write_bytes(b"test fixture")
        args = ["--adb", str(self.adb), "--serial", self.serial, "--apk", str(apk),
                "--sha256", hashlib.sha256(apk.read_bytes()).hexdigest(), "--output", str(self.output)]
        responses = [
            adb_result("List of devices attached\nemulator-5554\tdevice\n"),
            adb_result("1"), adb_result(""), adb_result("1"), adb_result("package:" + smoke.PACKAGE),
        ]
        with patch.object(smoke, "run", side_effect=responses) as adb:
            with self.assertRaisesRegex(SystemExit, "without an existing Statue save"):
                smoke.main(args)
            self.assertEqual(adb.call_args_list[-1], call(
                self.adb, "-s", self.serial, "shell", "pm", "list", "packages", smoke.PACKAGE))
        self.assertFalse(self.output.exists())


class AndroidSmokeFormattingTests(unittest.TestCase):
    def test_stage_projection_centers_design_across_portrait_aspects(self):
        cases = (
            ((720, 1280), (228, 525), (588, 115)),
            ((720, 1600), (228, 525), (588, 275)),
            ((960, 1280), (228, 525), (708, 115)),
            ((360, 640), (-208, -550), (76, 595)),
        )
        for size, point, pixel in cases:
            with self.subTest(size=size, point=point):
                self.assertEqual(smoke.stage_point(*size, *point), pixel)

    def test_save_slot_verifies_utf8_checksum_and_returns_revision_and_payload(self):
        payload = {"version": 2, "coins": 10, "rewards": ["level:v1-0001"], "memo": "reef \u00f1"}
        self.assertIsNone(smoke.read_slot(""))
        self.assertEqual(smoke.read_slot(make_slot(payload, revision="41")), (41, payload))

    def test_bad_header_checksum_revision_and_payload_version_are_refused(self):
        payload = {"version": 2, "coins": 10}
        valid = make_slot(payload)
        cases = (
            (make_slot(payload, format_version=9), "corrupt progress slot"),
            (valid.replace('"coins":10', '"coins":11'), "corrupt progress slot"),
            (make_slot(payload, revision="0"), "invalid save revision"),
            (make_slot({"version": 1, "coins": 10}), "current v2 progress payload"),
            (make_slot([]), "current v2 progress payload"),
        )
        for contents, error in cases:
            with self.subTest(error=error), self.assertRaisesRegex(RuntimeError, error):
                smoke.read_slot(contents)


class AndroidSmokeRestorationTests(unittest.TestCase):
    def setUp(self):
        self.target = smoke.Emulator(Path("adb"), "emulator-5554")

    def shell_call(self, *args):
        return call(self.target.adb, "-s", self.target.serial, "shell", *args)

    def test_display_baseline_is_restored_when_the_test_stops(self):
        for override in (None, "840x1440"):
            with self.subTest(override=override):
                baseline = "Physical size: 1080x1920\n"
                if override is not None:
                    baseline += f"Override size: {override}\n"
                with patch.object(smoke, "run", side_effect=[adb_result(baseline), adb_result(), adb_result()]) as adb:
                    with self.assertRaisesRegex(RuntimeError, "stopped mid-capture"):
                        with smoke.isolated_display(self.target):
                            self.target.shell("wm", "size", "720x1280")
                            raise RuntimeError("stopped mid-capture")
                    self.assertEqual(adb.call_args_list, [
                        self.shell_call("wm", "size"),
                        self.shell_call("wm", "size", "720x1280"),
                        self.shell_call("wm", "size", override or "reset"),
                    ])

    def test_offline_body_failure_restores_each_original_network_setting(self):
        responses = [
            adb_result("0\n"), adb_result("1\n"), adb_result("0\n"),
            adb_result(), adb_result(), adb_result(),
            adb_result("Active default network: none\n"),
            adb_result(), adb_result(), adb_result(),
        ]
        with patch.object(smoke, "run", side_effect=responses) as adb:
            with self.assertRaisesRegex(RuntimeError, "puzzle check stopped"):
                with smoke.offline(self.target):
                    raise RuntimeError("puzzle check stopped")
            self.assertEqual(adb.call_args_list, [
                self.shell_call("settings", "get", "global", "airplane_mode_on"),
                self.shell_call("settings", "get", "global", "wifi_on"),
                self.shell_call("settings", "get", "global", "mobile_data"),
                self.shell_call("cmd", "connectivity", "airplane-mode", "enable"),
                self.shell_call("svc", "wifi", "disable"),
                self.shell_call("svc", "data", "disable"),
                self.shell_call("dumpsys", "connectivity"),
                self.shell_call("cmd", "connectivity", "airplane-mode", "disable"),
                self.shell_call("svc", "wifi", "enable"),
                self.shell_call("svc", "data", "disable"),
            ])

    def test_offline_setup_failure_still_restores_network_settings(self):
        responses = [
            adb_result("1\n"), adb_result("0\n"), adb_result("1\n"),
            adb_result(), adb_result("rejected", returncode=1),
            adb_result(), adb_result(), adb_result(),
        ]
        with patch.object(smoke, "run", side_effect=responses) as adb:
            with self.assertRaisesRegex(RuntimeError, "ADB shell failed with exit 1"):
                with smoke.offline(self.target):
                    self.fail("The offline body must not run after a failed setup.")
            self.assertEqual(adb.call_args_list[-3:], [
                self.shell_call("cmd", "connectivity", "airplane-mode", "enable"),
                self.shell_call("svc", "wifi", "disable"),
                self.shell_call("svc", "data", "enable"),
            ])

    def test_restore_attempts_the_remaining_commands_and_preserves_the_body_failure(self):
        responses = [
            adb_result("0"), adb_result("1"), adb_result("1"),
            adb_result(), adb_result(), adb_result(), adb_result("Active default network: none"),
            adb_result("rejected", returncode=1), adb_result(), adb_result(),
        ]
        stderr = io.StringIO()
        with patch.object(smoke, "run", side_effect=responses) as adb, redirect_stderr(stderr):
            with self.assertRaisesRegex(RuntimeError, "original failure"):
                with smoke.offline(self.target):
                    raise RuntimeError("original failure")
            self.assertEqual(adb.call_args_list[-2:], [
                self.shell_call("svc", "wifi", "enable"), self.shell_call("svc", "data", "enable"),
            ])
        self.assertIn("Could not restore emulator network settings.", stderr.getvalue())


class AndroidSmokeGuestTests(unittest.TestCase):
    def test_rendered_ocean_is_distinct_from_splash_and_android_overlays(self):
        def capture(pixel):
            def chunk(kind, payload):
                return struct.pack(">I", len(payload)) + kind + payload + struct.pack(">I", zlib.crc32(kind + payload))
            header = struct.pack(">IIBBBBB", 4, 5, 8, 6, 0, 0, 0)
            sub_row = b"\x01" + bytes((*pixel, 255)) + bytes(12)
            return smoke.PICTURE + chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(sub_row * 5)) + chunk(b"IEND", b"")

        self.assertTrue(smoke.shows_ocean_background(capture((23, 91, 102))))
        for pixel in ((0, 0, 0), (31, 31, 32), (238, 237, 244)):
            self.assertFalse(smoke.shows_ocean_background(capture(pixel)))

    def test_engine_startup_is_distinct_from_game_scene_readiness(self):
        self.assertIsNone(smoke.READY.search("SetGameState: isLoading: false, mode: UNKNOWN, label: -1, quality: 2"))
        self.assertTrue(smoke.READY.search("SetGameState: isLoading: false, mode: UNKNOWN, label: 0, quality: 2"))

    def test_accepts_only_the_focused_system_fullscreen_confirmation(self):
        target = smoke.Emulator(Path("adb"), "emulator-5564")
        hierarchy = ('<hierarchy><node package="com.android.systemui" resource-id="com.android.systemui:id/ok" '
                     'clickable="true" bounds="[565,166][636,214]"/></hierarchy>')
        with patch.object(target, "shell", side_effect=[
            "mCurrentFocus=Window{123 u0 ImmersiveModeConfirmation}", "", hierarchy, "", "",
            f"mCurrentFocus=Window{{456 u0 {smoke.ACTIVITY}}}",
        ]) as shell:
            self.assertFalse(target.game_has_focus())
            self.assertTrue(target.game_has_focus())
        self.assertIn(call("input", "tap", "600", "190"), shell.call_args_list)
        self.assertIn(call("rm", "-f", "/data/local/tmp/statue-smoke-window.xml"), shell.call_args_list)

    def test_distinguishes_absent_journal_from_unreadable_storage(self):
        target = smoke.Emulator(Path("adb"), "emulator-5564")
        journey = smoke.Journey(target, Path("evidence"), "0", [])
        saved = {"version": 2, "coins": 10}
        with patch.object(target, "command", side_effect=[b"absent", b"denied", b"slot\n" + make_slot(saved).encode()]):
            self.assertIsNone(journey.slot(""))
            with self.assertRaisesRegex(RuntimeError, "could not read the game journal"):
                journey.slot("")
            self.assertEqual(journey.slot(".bak"), (7, saved))
