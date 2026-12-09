"""Exercise the verified development APK on an explicitly selected disposable Android emulator."""

import argparse
import base64
from contextlib import contextmanager
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
import sys
import time
from xml.etree import ElementTree
import zlib

if __package__:
    from .unity import PROJECT_ROOT, windows_path
else:
    from unity import PROJECT_ROOT, windows_path


PACKAGE = "com.projectstatue.qa.watersort"
ACTIVITY = PACKAGE + "/com.unity3d.player.UnityPlayerGameActivity"
CATALOG = PROJECT_ROOT / "Assets/Games/WaterSort/Resources/levels.json"
RESOLUTIONS = ("720x1280", "720x1600", "960x1280")
BACK = (-208, -550)
PICTURE = b"\x89PNG\r\n\x1a\n"
CRASH = re.compile(r"FATAL EXCEPTION|Fatal signal|\b\w+Exception:", re.IGNORECASE)
FULLSCREEN_WINDOW = re.compile(r"^\s*mCurrentFocus=.*\bImmersiveModeConfirmation\}", re.MULTILINE)
# Unity reports label -1 while the engine splash is loading and 0 for the game's first scene.
READY = re.compile(r"SetGameState: isLoading: false, mode: [^,]+, label: 0,")


def require(condition, message):
    if not condition:
        raise RuntimeError(message)


def run(adb, *args):
    return subprocess.run([str(adb), *args], capture_output=True, timeout=90)


def target_ready(adb, serial):
    require(re.fullmatch(r"emulator-\d+", serial), "Select an emulator serial such as emulator-5554.")
    result = run(adb, "devices")
    require(result.returncode == 0, "ADB could not list emulators.")
    devices = dict(line.split()[:2] for line in result.stdout.decode().splitlines()[1:] if "\t" in line)
    require(devices.get(serial) == "device", f"{serial} is not an online ADB emulator.")
    target = Emulator(adb, serial)
    flags = (target.shell("getprop", "ro.boot.qemu"), target.shell("getprop", "ro.kernel.qemu"))
    require("1" in flags, "The selected Android guest does not identify itself as an emulator.")
    require(target.shell("getprop", "sys.boot_completed") == "1", "Wait for Android to finish booting.")
    return target


def png_size(data):
    require(len(data) >= 33 and data.startswith(PICTURE + b"\0\0\0\rIHDR"), "Screen capture was not a PNG.")
    width, height = struct.unpack_from(">II", data, 16)
    require(width > 0 and height > width, f"Expected a portrait game frame, got {width}×{height}.")
    return width, height


def shows_ocean_background(data):
    width, _ = png_size(data)
    depth, color, _, _, interlace = data[24:29]
    require(depth == 8 and color in (2, 6) and interlace == 0, "Unsupported ADB screenshot pixel format.")
    channels = 3 if color == 2 else 4
    needed = 1 + width * channels
    first_row = bytearray()
    decoder = zlib.decompressobj()
    offset = len(PICTURE)
    while offset + 12 <= len(data) and len(first_row) < needed:
        size, kind = struct.unpack_from(">I4s", data, offset)
        if kind == b"IDAT":
            first_row.extend(decoder.decompress(data[offset + 8:offset + 8 + size], needed - len(first_row)))
        offset += size + 12
    require(len(first_row) == needed and first_row[0] <= 4, "Invalid first row in the ADB screenshot.")
    # Up and upper-left are zero on the first scanline.
    if first_row[0] in (1, 3, 4):
        for i in range(1 + channels, len(first_row)):
            left = first_row[i - channels]
            first_row[i] = (first_row[i] + (left // 2 if first_row[0] == 3 else left)) & 255
    for x in (width // 4, width // 2, width * 3 // 4):
        start = 1 + x * channels
        red, green, blue = first_row[start:start + 3]
        if 30 <= green <= 180 and green - red >= 20 and blue - red >= 20:
            return True
    return False


def stage_point(width, height, x, y):
    scale = min(width / 720, height / 1280)
    return round(width / 2 + scale * x), round(height / 2 - scale * y)


def read_slot(contents):
    if not contents:
        return None
    header, body = contents.split("\n", 1)
    revision, payload = body.split("\n", 1)
    checksum = base64.b64encode(hashlib.sha256(body.encode()).digest()).decode()
    require(header == "StatueSave/1 " + checksum, "Read an unexpected or corrupt progress slot.")
    require(re.fullmatch(r"[1-9][0-9]*", revision), "Read an invalid save revision.")
    progress = json.loads(payload)
    require(isinstance(progress, dict) and progress.get("version") == 2, "Expected a current v2 progress payload.")
    return int(revision), progress


class Emulator:
    def __init__(self, adb, serial):
        self.adb = adb
        self.serial = serial

    def command(self, *args, binary=False):
        result = run(self.adb, "-s", self.serial, *args)
        if result.returncode:
            error = (result.stderr or result.stdout).decode(errors="replace").strip()
            raise RuntimeError(f"ADB {args[0]} failed with exit {result.returncode}. {error}")
        return result.stdout if binary else result.stdout.decode().strip()

    def shell(self, *args):
        return self.command("shell", *args)

    def launch(self):
        result = self.shell("am", "start", "-W", "-n", ACTIVITY)
        require(re.search(r"^Status:\s+ok\s*$", result, re.MULTILINE), "Android did not start the game activity.")
        return result

    def foreground(self):
        resumed = self.shell("dumpsys", "activity", "activities")
        return any(PACKAGE + "/" in line for line in resumed.splitlines()
                   if re.search(r"topResumedActivity\s*=|mResumedActivity\s*:", line))

    def game_has_focus(self):
        windows = self.shell("dumpsys", "window")
        if FULLSCREEN_WINDOW.search(windows):
            self.acknowledge_fullscreen()
            return False
        return any(PACKAGE + "/" in line for line in windows.splitlines() if "mCurrentFocus=" in line)

    def acknowledge_fullscreen(self):
        path = "/data/local/tmp/statue-smoke-window.xml"
        try:
            self.shell("uiautomator", "dump", path)
            try:
                tree = ElementTree.fromstring(self.shell("cat", path))
            except ElementTree.ParseError as error:
                raise RuntimeError("Android's fullscreen confirmation hierarchy could not be read.") from error
            button = next((node for node in tree.iter("node")
                           if node.get("resource-id") == "com.android.systemui:id/ok"
                           and node.get("package") == "com.android.systemui" and node.get("clickable") == "true"), None)
            bounds = re.fullmatch(r"\[(\d+),(\d+)\]\[(\d+),(\d+)\]", button.get("bounds", "")) if button is not None else None
            require(bounds, "Android's fullscreen confirmation button could not be located.")
            left, top, right, bottom = map(int, bounds.groups())
            self.shell("input", "tap", str((left + right) // 2), str((top + bottom) // 2))
        finally:
            self.shell("rm", "-f", path)

    def frame(self):
        require(self.foreground(), "The Project Statue activity is not foregrounded.")
        data = self.command("exec-out", "screencap", "-p", binary=True)
        size = png_size(data)
        return data, size

    def tap(self, size, point):
        self.shell("input", "tap", *(str(value) for value in stage_point(*size, *point)))
        time.sleep(.28)


@contextmanager
def isolated_display(target):
    current = target.shell("wm", "size")
    prior = re.search(r"^Override size: (\d+x\d+)\s*$", current, flags=re.MULTILINE)
    try:
        yield
    finally:
        restore(target, "display size", [("wm", "size", prior[1] if prior else "reset")])


def restore(target, label, commands):
    active_failure = sys.exc_info()[1]
    failed = []
    for command in commands:
        try:
            target.shell(*command)
        except (OSError, RuntimeError, subprocess.TimeoutExpired) as error:
            failed.append(str(error))
    if not failed:
        return
    message = f"Could not restore emulator {label}. " + " ".join(failed)
    if active_failure is None:
        raise RuntimeError(message)
    print(message, file=sys.stderr)


@contextmanager
def offline(target):
    original = {key: target.shell("settings", "get", "global", key)
                for key in ("airplane_mode_on", "wifi_on", "mobile_data")}
    require(all(value in ("0", "1") for value in original.values()), "Emulator network settings have no stable baseline.")
    try:
        target.shell("cmd", "connectivity", "airplane-mode", "enable")
        target.shell("svc", "wifi", "disable")
        target.shell("svc", "data", "disable")
        for _ in range(20):
            if "Active default network: none" in target.shell("dumpsys", "connectivity"):
                break
            time.sleep(.5)
        else:
            raise RuntimeError("Android still reports a default network.")
        yield
    finally:
        air, wifi, data = ("enable" if original[key] == "1" else "disable"
                          for key in ("airplane_mode_on", "wifi_on", "mobile_data"))
        restore(target, "network settings", [("cmd", "connectivity", "airplane-mode", air),
                                             ("svc", "wifi", wifi), ("svc", "data", data)])


class Journey:
    def __init__(self, target, output, user, levels):
        self.target = target
        self.output = output
        self.save = f"/storage/emulated/{user}/Android/data/{PACKAGE}/files/progress.json"
        self.levels = levels
        self.size = (720, 1280)
        self.pids = set()

    def slot(self, suffix):
        path = self.save + suffix
        cmd = (f"if [ ! -r {self.save.rsplit('/', 1)[0]} ]; then printf denied; "
               f"elif [ ! -e {path} ]; then printf absent; "
               f"elif [ -r {path} ]; then printf 'slot\\n'; cat {path}; else printf denied; fi")
        raw = self.target.command("exec-out", cmd, binary=True)
        if raw == b"absent":
            return None
        require(raw.startswith(b"slot\n"), "ADB could not read the game journal on this disposable emulator.")
        return read_slot(raw[5:].decode())

    def journal(self):
        slots = [value for value in (self.slot(""), self.slot(".bak")) if value is not None]
        return max(slots, key=lambda value: value[0]) if slots else (0, {})

    def await_save(self, accepts, message):
        deadline = time.monotonic() + 12
        while time.monotonic() < deadline:
            journal = self.journal()
            if accepts(journal[1]):
                return journal
            time.sleep(.25)
        raise RuntimeError(message)

    def capture(self, name, expected=None):
        data, self.size = self.target.frame()
        if expected is not None:
            require("x".join(map(str, self.size)) == expected, f"Emulator reported an unexpected viewport {self.size}.")
        (self.output / f"{name}.png").write_bytes(data)
        return data

    def press(self, x, y):
        self.target.tap(self.size, (x, y))

    def launch(self, label):
        begun = time.monotonic()
        log = self.target.launch()
        (self.output / f"{label}-launch.txt").write_text(log + "\n")
        deadline = time.monotonic() + 75
        while time.monotonic() < deadline:
            if self.target.foreground():
                result = run(self.target.adb, "-s", self.target.serial, "shell", "pidof", "-s", PACKAGE)
                process = result.stdout.decode().strip()
                if result.returncode == 0 and process.isdecimal():
                    self.pids.add(process)
                    if (self.target.game_has_focus()
                            and READY.search(self.target.command("logcat", "-d", f"--pid={process}", "-s", "Unity:I"))
                            and shows_ocean_background(self.target.command("exec-out", "screencap", "-p", binary=True))):
                        with (self.output / f"{label}-launch.txt").open("a") as evidence:
                            evidence.write(f"Focused Unity startup and settle (host seconds): {time.monotonic() - begun:.2f}\n")
                        return
            time.sleep(.5)
        raise RuntimeError("Unity startup did not finish in a focused foreground activity.")

    def press_tube(self, index):
        self.press(round((index - 1.5) * 154), 55)

    def pour(self, move):
        self.press_tube(move["from"])
        self.press_tube(move["to"])
        time.sleep(1.15)

    def solve(self, index):
        page = self.levels[index]
        require(len(page["tubes"]) == 4, "The smoke walkthrough expects four tubes on the first two levels.")
        for move in page["solution"]:
            self.pour(move)
        self.await_save(lambda progress: progress.get("coins") == (index + 1) * 10
                        and f"level:{page['id']}" in progress.get("rewards", []),
                        f"Expected exactly one reward for {page['id']}.")

    def collect_logs(self):
        errors = []
        for pid in sorted(self.pids):
            log = self.target.command("logcat", "-d", f"--pid={pid}")
            (self.output / f"game-{pid}.log").write_text(log + "\n")
            errors.extend(line for line in log.splitlines() if CRASH.search(line))
        require(not errors, "Game log contains an exception or fatal error. Inspect the artifact logs.")

    def play(self):
        self.launch("cold")
        first = self.capture("01-story", RESOLUTIONS[0])
        self.press(228, 525)
        require(self.capture("02-settings") != first, "The Settings entry did not change the frame.")
        self.press(*BACK)

        self.press_tube(0)
        self.press_tube(1)
        require(self.journal() == (0, {}), "An invalid pour wrote progress.")
        self.pour(self.levels[0]["solution"][0])
        first_move = self.levels[0]["solution"][0]
        committed = self.await_save(
            lambda progress: json.loads(progress.get("session", "{}")).get("moves") == [first_move["from"], first_move["to"]],
            "The valid pour did not commit the expected move.")

        self.target.shell("input", "keyevent", "KEYCODE_HOME")
        for _ in range(20):
            if not self.target.foreground():
                break
            time.sleep(.15)
        else:
            raise RuntimeError("The game did not enter the background.")
        self.launch("resume")
        require(self.journal() == committed, "Backgrounding changed the committed board.")
        self.target.shell("am", "force-stop", PACKAGE)
        self.launch("recovery")
        require(self.journal() == committed, "Force-stop and reopen changed the committed board.")
        self.press(-211, -341)
        self.await_save(lambda progress: json.loads(progress.get("session", "{}")).get("moves") == [],
                        "Undo did not reach the restored board.")

        with offline(self.target):
            self.solve(0)
            self.capture("03-offline-win")
            self.press(0, -451)
            self.solve(1)
            self.press(215, -572)
            self.press(7, -550)
            self.capture("04-shop")
            self.press(201, 310)
            self.await_save(lambda progress: progress.get("coins") == 0 and progress.get("owned") == ["coral"],
                            "Virtual purchase did not settle once.")
            self.press(*BACK)
            self.press(0, -341)
            _, restored = self.await_save(lambda progress: progress.get("coins") == 5 and any(
                p.get("sku") == "coral" for p in json.loads(progress.get("extension", "{}")).get("placements", [])),
                "Reef placement or its milestone was not saved.")
            self.capture("05-reef")
            self.press(*BACK)
            self.press(0, -572)
            self.capture("06-daily-archive")
            self.press(196, 337)
            _, daily = self.await_save(lambda progress: json.loads(progress.get("extension", "{}")).get("activeDaily")
                                       and progress["session"] == restored["session"],
                                       "Daily mode did not preserve the story session.")
            self.target.shell("am", "force-stop", PACKAGE)
            self.launch("daily-recovery")
            self.press(0, -451)
            self.await_save(lambda progress: not json.loads(progress.get("extension", "{}")).get("activeDaily")
                            and progress.get("session") == daily["session"] and progress.get("owned") == ["coral"],
                            "Return to story lost progress or inventory.")

        for index, size in enumerate(RESOLUTIONS[1:], 7):
            self.target.shell("wm", "size", size)
            time.sleep(1)
            puzzle = self.capture(f"{index}-{size}-puzzle", size)
            self.press(228, 525)
            require(self.capture(f"{index}-{size}-settings", size) != puzzle,
                    f"Settings did not respond at viewport {size}.")
            self.press(*BACK)


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--adb", required=True, type=Path)
    parser.add_argument("--serial", required=True)
    parser.add_argument("--apk", required=True, type=Path)
    parser.add_argument("--sha256", required=True, help="Expected SHA-256 from Android artifact verification.")
    parser.add_argument("--output", required=True, type=Path, help="New evidence folder, normally under ignored Builds.")
    args = parser.parse_args(argv)
    try:
        target = target_ready(args.adb.resolve(), args.serial)
        apk = args.apk.resolve()
        require(apk.suffix.lower() == ".apk" and hashlib.sha256(apk.read_bytes()).hexdigest() == args.sha256.lower(),
                "The APK does not match the verified SHA-256.")
        package_state = target.shell("pm", "list", "packages", PACKAGE).splitlines()
        require(f"package:{PACKAGE}" not in package_state, "Use a fresh disposable emulator without an existing Statue save.")
        user = target.shell("am", "get-current-user")
        require(user.isascii() and user.isdecimal(), "Could not determine the emulator user.")
        abi = target.shell("getprop", "ro.product.cpu.abilist").split(",")
        require("arm64-v8a" in abi, "This guest does not report support for the APK's ARM64 ABI.")
        args.output.mkdir(parents=True, exist_ok=False)
        levels = json.loads(CATALOG.read_text())["levels"]
        build = {"apk_sha256": args.sha256.lower(), "model": target.shell("getprop", "ro.product.model"),
                 "api": target.shell("getprop", "ro.build.version.sdk"), "abis": abi,
                 "page_size": target.shell("getconf", "PAGE_SIZE")}
        (args.output / "environment.json").write_text(json.dumps(build, indent=2) + "\n")
        apk_path = windows_path(apk) if target.adb.suffix.lower() == ".exe" and sys.platform == "linux" else str(apk)
        require("Success" in target.command("install", apk_path), "Android did not report successful installation.")
        journey = Journey(target, args.output, user, levels)
        with isolated_display(target):
            target.shell("wm", "size", RESOLUTIONS[0])
            try:
                journey.play()
            except (OSError, RuntimeError, ValueError, subprocess.TimeoutExpired):
                try:
                    journey.collect_logs()
                except (OSError, RuntimeError, subprocess.TimeoutExpired) as log_error:
                    print(f"Could not confirm game logs. {log_error}", file=sys.stderr)
                raise
            else:
                journey.collect_logs()
        print(f"Android emulator journey passed. Evidence is in {args.output}.")
    except (OSError, RuntimeError, ValueError, subprocess.TimeoutExpired) as error:
        raise SystemExit(f"Android emulator smoke stopped. {error}") from None
    return 0


if __name__ == "__main__":
    sys.exit(main())
