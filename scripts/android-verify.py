"""Verify an Android APK or unsigned AAB without installing or modifying it."""

import argparse
from dataclasses import dataclass
import hashlib
from pathlib import Path
import re
from struct import Struct
import subprocess
import sys
from xml.etree import ElementTree as ET
from zipfile import BadZipFile, ZipFile

if __package__:
    from .unity import windows_path
else:
    from unity import windows_path


ANDROID = "{http://schemas.android.com/apk/res/android}"
JAR_SIGNATURE = re.compile(r"META-INF/(?:[^/]+\.(?:SF|RSA|DSA|EC)|SIG-[^/]+)", re.IGNORECASE)
ELF64_HEADER = Struct("<16sHHIQQQIHHHHHH")
ELF64_PROGRAM_HEADER = Struct("<IIQQQQQQ")
PAGE_SIZE = 16 * 1024


@dataclass
class Manifest:
    application_id: str
    version_name: str
    version_code: str
    permissions: set[str]
    debuggable: bool
    min_sdk: str = ""
    target_sdk: str = ""


def apk_manifest(output):
    package = re.search(r"^package: (.*)$", output, re.MULTILINE)
    if package is None:
        raise ValueError("AAPT2 did not report APK package metadata.")
    fields = dict(re.findall(r"(\w+)='([^']*)'", package[1]))
    permissions = set(re.findall(r"^uses-permission(?:-sdk-\d+)?: name='([^']+)'", output, re.MULTILINE))
    debug = re.search(r"^application-debuggable\s*$", output, re.MULTILINE) is not None
    sdk = dict(re.findall(r"^(minSdkVersion|sdkVersion|targetSdkVersion):'([^']+)'", output, re.MULTILINE))
    return Manifest(fields.get("name", ""), fields.get("versionName", ""), fields.get("versionCode", ""),
                    permissions, debug, sdk.get("minSdkVersion", sdk.get("sdkVersion", "")),
                    sdk.get("targetSdkVersion", ""))


def bundle_manifest(output):
    root = ET.fromstring(output)
    application = root.find("application")
    if root.tag != "manifest" or application is None:
        raise ValueError("Bundletool did not report an Android application manifest.")
    sdk = root.find("uses-sdk")
    permissions = {node.get(ANDROID + "name", "") for node in root if node.tag.startswith("uses-permission")}
    return Manifest(root.get("package", ""), root.get(ANDROID + "versionName", ""),
                    root.get(ANDROID + "versionCode", ""), permissions,
                    application.get(ANDROID + "debuggable", "false") != "false",
                    sdk.get(ANDROID + "minSdkVersion", "") if sdk is not None else "",
                    sdk.get(ANDROID + "targetSdkVersion", "") if sdk is not None else "")


def archive_members(artifact, required):
    with ZipFile(artifact) as archive:
        names = archive.namelist()
        members = set(names)
        if len(names) != len(members):
            raise ValueError("The artifact contains duplicate ZIP members.")
        missing = set(required) - members
        if missing:
            raise ValueError("The archive is missing " + ", ".join(sorted(missing)) + ".")
        damaged = archive.testzip()
        if damaged is not None:
            raise ValueError(f"CRC verification failed for {damaged}.")
    return members


def verify_elf_alignment(artifact, members, prefix):
    libraries = sorted(name for name in members if name.startswith(prefix) and name.endswith(".so"))
    if not libraries:
        raise ValueError(f"No native libraries found under {prefix}.")
    with ZipFile(artifact) as archive:
        for name in libraries:
            with archive.open(name) as library:
                raw = library.read(ELF64_HEADER.size)
                if len(raw) != ELF64_HEADER.size or not raw.startswith(b"\x7fELF\x02\x01"):
                    raise ValueError(f"{name} is not a little-endian 64-bit ELF library.")
                header = ELF64_HEADER.unpack(raw)
                offset, size, count = header[5], header[9], header[10]
                if size != ELF64_PROGRAM_HEADER.size or offset + size * count > archive.getinfo(name).file_size:
                    raise ValueError(f"{name} has an invalid ELF program header table.")
                library.seek(offset)
                load_segments = 0
                for _ in range(count):
                    kind, _, file_offset, address, _, _, _, alignment = ELF64_PROGRAM_HEADER.unpack(library.read(size))
                    if kind == 1:
                        load_segments += 1
                        if alignment < PAGE_SIZE or (file_offset - address) % PAGE_SIZE:
                            raise ValueError(f"{name} has a load segment incompatible with 16 KB pages.")
                if not load_segments:
                    raise ValueError(f"{name} has no ELF load segment.")
    return len(libraries)


def expect_manifest(manifest, args, release):
    for label, actual, expected in (
        ("application ID", manifest.application_id, args.application_id),
        ("version name", manifest.version_name, args.version_name),
        ("version code", manifest.version_code, str(args.version_code)),
    ):
        if actual != expected:
            raise ValueError(f"Unexpected {label} {actual!r}, expected {expected!r}.")
    if release and manifest.debuggable:
        raise ValueError("The release bundle manifest is debuggable.")
    prohibited = manifest.permissions.intersection(args.forbid_permission)
    if prohibited:
        raise ValueError("Forbidden manifest permissions found for " + ", ".join(sorted(prohibited)) + ".")


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as artifact:
        for data in iter(lambda: artifact.read(1024 * 1024), b""):
            digest.update(data)
    return digest.hexdigest()


def path_for(tool, file):
    return windows_path(file) if sys.platform == "linux" and tool.suffix.lower() == ".exe" else str(file)


def run_tool(tool, *options):
    if not tool.is_file():
        raise ValueError(f"Tool is missing at {tool}.")
    result = subprocess.run([str(tool), *options], capture_output=True, text=True, errors="replace", timeout=60)
    if result.returncode:
        details = result.stderr.strip() or result.stdout.strip()
        raise ValueError(f"{tool.name} exited with code {result.returncode}. {details}")
    return result.stdout


def sdk_tool(directory, name):
    windows = directory / (name + ".exe")
    return windows if windows.is_file() else directory / name


def verify_apk(args):
    if args.build_tools is None:
        raise ValueError("An APK requires --build-tools pointing to an installed SDK build-tools version.")
    aapt2 = sdk_tool(args.build_tools, "aapt2")
    zipalign = sdk_tool(args.build_tools, "zipalign")
    signer = args.build_tools / "lib" / "apksigner.jar"
    if not signer.is_file():
        raise ValueError(f"APK signature verifier is missing at {signer}.")
    manifest = apk_manifest(run_tool(aapt2, "dump", "badging", path_for(aapt2, args.artifact)))
    expect_manifest(manifest, args, release=False)
    signature = run_tool(args.java, "-jar", path_for(args.java, signer), "verify", "--verbose", "--print-certs",
                         path_for(args.java, args.artifact))
    run_tool(zipalign, "-c", "-P", "16", "-v", "4", path_for(zipalign, args.artifact))
    print(signature.strip())
    print("APK signature verified. APK ZIP alignment check for 16 KB passed.")
    return manifest


def verify_bundle(args, members):
    if any(JAR_SIGNATURE.fullmatch(name) for name in members):
        raise ValueError("The release bundle contains JAR signature entries. An unsigned bundle is required.")
    if args.bundletool is None or not args.bundletool.is_file():
        raise ValueError("A bundle requires --bundletool pointing to an available official bundletool JAR.")
    jar = path_for(args.java, args.bundletool)
    bundle = "--bundle=" + path_for(args.java, args.artifact)
    run_tool(args.java, "-jar", jar, "validate", bundle)
    manifest = bundle_manifest(run_tool(args.java, "-jar", jar, "dump", "manifest", bundle, "--module=base"))
    expect_manifest(manifest, args, release=True)
    alignment = run_tool(args.java, "-jar", jar, "dump", "config", bundle)
    if "PAGE_ALIGNMENT_16K" not in alignment:
        raise ValueError("Bundletool did not find a 16 KB ZIP alignment request in the AAB configuration.")
    print("Bundletool validated the AAB and found a 16 KB ZIP alignment request. No JAR signature entries found.")
    return manifest


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("artifact", type=Path)
    parser.add_argument("--java", type=Path, required=True)
    parser.add_argument("--build-tools", type=Path, help="Installed Android SDK build-tools version for APK checks.")
    parser.add_argument("--bundletool", type=Path, help="Official bundletool JAR for unsigned AAB checks.")
    parser.add_argument("--application-id", required=True)
    parser.add_argument("--version-name", required=True)
    parser.add_argument("--version-code", type=int, required=True)
    parser.add_argument("--abi", default="arm64-v8a", choices=("arm64-v8a", "x86_64"))
    parser.add_argument("--require-library", action="append", default=[])
    parser.add_argument("--forbid-permission", action="append", default=[])
    args = parser.parse_args(argv)
    args.artifact = args.artifact.resolve()
    args.java = args.java.resolve()
    if args.build_tools is not None:
        args.build_tools = args.build_tools.resolve()
    if args.bundletool is not None:
        args.bundletool = args.bundletool.resolve()
    kind = args.artifact.suffix.lower()
    if kind not in (".apk", ".aab"):
        parser.error("select an .apk or .aab artifact")

    release = kind == ".aab"
    library_prefix = f"{'base/' if release else ''}lib/{args.abi}/"
    required = ["BundleConfig.pb", "base/manifest/AndroidManifest.xml"] if release else ["AndroidManifest.xml"]
    required.extend(library_prefix + name for name in args.require_library)
    try:
        members = archive_members(args.artifact, required)
        aligned = verify_elf_alignment(args.artifact, members, library_prefix)
        manifest = verify_bundle(args, members) if release else verify_apk(args)
        print(f"Checked 16 KB ELF load segment alignment in {aligned} native libraries.")
        print(f"{manifest.application_id} {manifest.version_name} ({manifest.version_code}), ABI {args.abi}.")
        print(f"Manifest min SDK {manifest.min_sdk or 'unspecified'}, target SDK {manifest.target_sdk or 'unspecified'}. "
              f"Debuggable {str(manifest.debuggable).lower()}.")
        print("Manifest permissions " + (", ".join(sorted(manifest.permissions)) or "none"))
        print(f"SHA-256 {sha256(args.artifact)}  {args.artifact}")
    except (OSError, ValueError, BadZipFile, ET.ParseError, subprocess.TimeoutExpired) as error:
        raise SystemExit(f"Android artifact verification failed. {error}") from None
    return 0


if __name__ == "__main__":
    sys.exit(main())
