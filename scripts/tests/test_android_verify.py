import importlib.util
import io
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from contextlib import redirect_stdout
from types import SimpleNamespace
from unittest.mock import patch
from zipfile import ZipFile


SPEC = importlib.util.spec_from_file_location(
    "scripts.android_verify", Path(__file__).resolve().parents[1] / "android-verify.py"
)
verify = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = verify
SPEC.loader.exec_module(verify)

BADGING = """package: name='com.example.puzzle' versionCode='1' versionName='0.1.0'
sdkVersion:'25'
targetSdkVersion:'36'
uses-permission: name='android.permission.VIBRATE'
uses-permission-sdk-23: name='android.permission.POST_NOTIFICATIONS'
application-debuggable
native-code: 'arm64-v8a'
"""

BUNDLE_MANIFEST = """<manifest xmlns:android="http://schemas.android.com/apk/res/android"
package="com.example.puzzle" android:versionCode="1" android:versionName="0.1.0">
<uses-sdk android:minSdkVersion="25" android:targetSdkVersion="36"/>
<uses-permission android:name="android.permission.VIBRATE"/>
<application android:debuggable="false"/>
</manifest>"""


class AndroidVerifierTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.args = SimpleNamespace(
            application_id="com.example.puzzle", version_name="0.1.0", version_code=1, forbid_permission=[]
        )

    def test_apk_badging_extracts_metadata_and_permissions(self):
        for sdk_field in ("sdkVersion", "minSdkVersion"):
            with self.subTest(sdk_field=sdk_field):
                manifest = verify.apk_manifest(BADGING.replace("sdkVersion:", sdk_field + ":"))
                verify.expect_manifest(manifest, self.args, release=False)
                self.assertEqual(manifest.permissions,
                                 {"android.permission.VIBRATE", "android.permission.POST_NOTIFICATIONS"})
                self.assertEqual((manifest.min_sdk, manifest.target_sdk), ("25", "36"))
                self.assertTrue(manifest.debuggable)

    def test_metadata_mismatch_and_permission_are_rejected(self):
        manifest = verify.apk_manifest(BADGING)
        self.args.version_code = 2
        with self.assertRaisesRegex(ValueError, "Unexpected version code"):
            verify.expect_manifest(manifest, self.args, release=False)
        self.args.version_code = 1
        self.args.forbid_permission = ["android.permission.VIBRATE"]
        with self.assertRaisesRegex(ValueError, "Forbidden manifest permissions"):
            verify.expect_manifest(manifest, self.args, release=False)

    def test_archive_requires_expected_native_libraries(self):
        artifact = self.root / "game.apk"
        with ZipFile(artifact, "w") as archive:
            archive.writestr("AndroidManifest.xml", b"fixture")
        with self.assertRaisesRegex(ValueError, "libil2cpp.so"):
            verify.archive_members(artifact, ["AndroidManifest.xml", "lib/arm64-v8a/libil2cpp.so"])

    def test_native_library_load_segments_require_16_kb_alignment(self):
        artifact = self.root / "game.apk"
        name = "lib/arm64-v8a/libil2cpp.so"
        header = verify.ELF64_HEADER.pack(b"\x7fELF\x02\x01", 3, 183, 1, 0, verify.ELF64_HEADER.size,
                                           0, 0, verify.ELF64_HEADER.size, verify.ELF64_PROGRAM_HEADER.size,
                                           1, 0, 0, 0)
        for alignment, address in ((16384, 16384), (4096, 16384), (16384, 4096)):
            with self.subTest(alignment=alignment, address=address):
                segment = verify.ELF64_PROGRAM_HEADER.pack(1, 0, 0, address, 0, 0, 0, alignment)
                with ZipFile(artifact, "w") as archive:
                    archive.writestr(name, header + segment)
                if alignment == address == 16384:
                    self.assertEqual(verify.verify_elf_alignment(artifact, {name}, "lib/arm64-v8a/"), 1)
                else:
                    with self.assertRaisesRegex(ValueError, "incompatible with 16 KB"):
                        verify.verify_elf_alignment(artifact, {name}, "lib/arm64-v8a/")

    def test_apk_verifier_uses_windows_paths_and_16_kb_alignment(self):
        self.args.build_tools = self.root / "tools"
        self.args.build_tools.mkdir()
        lib = self.args.build_tools / "lib"
        lib.mkdir()
        (lib / "apksigner.jar").touch()
        for name in ("aapt2.exe", "zipalign.exe"):
            (self.args.build_tools / name).touch()
        self.args.artifact = self.root / "game.apk"
        self.args.java = self.root / "java.exe"
        self.args.java.touch()

        def translated(path):
            return "C:\\test\\" + path.name

        outputs = (BADGING, "Verified", "Verification successful")
        replies = [subprocess.CompletedProcess([], 0, text, "") for text in outputs]
        with patch.object(verify.sys, "platform", "linux"), patch.object(verify, "windows_path", translated), \
                patch.object(verify.subprocess, "run", side_effect=replies) as run, redirect_stdout(io.StringIO()):
            verify.verify_apk(self.args)
        commands = [call.args[0][1:] for call in run.call_args_list]
        self.assertEqual(commands, [
            ["dump", "badging", r"C:\test\game.apk"],
            ["-jar", r"C:\test\apksigner.jar", "verify", "--verbose", "--print-certs", r"C:\test\game.apk"],
            ["-c", "-P", "16", "-v", "4", r"C:\test\game.apk"],
        ])

    def test_bundle_verifies_manifest_and_alignment_with_bundletool(self):
        self.args.bundletool = self.root / "bundletool.jar"
        self.args.bundletool.touch()
        self.args.java = self.root / "java"
        self.args.artifact = self.root / "game.aab"
        with patch.object(verify, "run_tool", side_effect=["", BUNDLE_MANIFEST, "PAGE_ALIGNMENT_16K"]) as run, \
                redirect_stdout(io.StringIO()):
            manifest = verify.verify_bundle(self.args, {"BundleConfig.pb"})
        self.assertFalse(manifest.debuggable)
        self.assertEqual([call.args[3] for call in run.call_args_list], ["validate", "dump", "dump"])
        with patch.object(verify, "run_tool", side_effect=["", BUNDLE_MANIFEST, "PAGE_ALIGNMENT_4K"]):
            with self.assertRaisesRegex(ValueError, "16 KB ZIP alignment"):
                verify.verify_bundle(self.args, {"BundleConfig.pb"})

    def test_unsigned_bundle_rejects_signature_and_debuggable_manifest(self):
        with self.assertRaisesRegex(ValueError, "JAR signature entries"):
            verify.verify_bundle(self.args, {"META-INF/SIGNER.RSA"})
        debug_xml = BUNDLE_MANIFEST.replace('debuggable="false"', 'debuggable="true"')
        with self.assertRaisesRegex(ValueError, "release bundle manifest is debuggable"):
            verify.expect_manifest(verify.bundle_manifest(debug_xml), self.args, release=True)
