"""Synchronize a native Windows Unity checkout with this WSL Git history."""

import argparse
from dataclasses import dataclass
import os
from pathlib import Path, PurePosixPath
import re
import subprocess
import tempfile


ROOT = Path(__file__).resolve().parents[1]
WINDOWS_GIT = "/mnt/c/Program Files/Git/cmd/git.exe"
POWERSHELL = "/mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe"
UNITY_ASSET_SUFFIXES = {".meta", ".unity", ".asset", ".prefab", ".controller", ".anim", ".mat"}
PROJECT_SETTINGS_SUFFIXES = {".asset", ".json", ".txt"}
PRIVATE_PATHS = re.compile(r"\b(?:password|token|secret|private[_ -]?key|credential|keystore)s?\b", re.I)
VERSION_FILE = "ProjectSettings/ProjectVersion.txt"


class SyncError(Exception):
    pass


def output(args, cwd=None):
    return subprocess.check_output(args, cwd=cwd).decode("utf-8").strip()


def convert_path(path, direction):
    return output(["wslpath", direction, os.fspath(path)])


def checkout_path():
    home = output([POWERSHELL, "-NoProfile", "-NonInteractive", "-Command", "$env:USERPROFILE"])
    return Path(convert_path(home, "-u")) / "source" / "water-sort"


@dataclass(frozen=True)
class Repository:
    path: Path
    program: str = "git"
    windows: bool = False

    def command(self, *args):
        return [self.program, "-C", self.resolve(self.path), *args]

    def resolve(self, path):
        return convert_path(path, "-w") if self.windows else os.fspath(path)

    def read(self, *args):
        return output(self.command(*args))

    def run(self, *args):
        subprocess.run(self.command(*args), check=True)

    @property
    def head(self):
        return self.read("rev-parse", "HEAD")

    @property
    def branch(self):
        return self.read("symbolic-ref", "--short", "HEAD")

    @property
    def changes(self):
        # Keep the NUL separators and spaces in file names and porcelain codes.
        raw = subprocess.check_output(self.command("status", "--porcelain=v1", "-z", "--untracked-files=all"))
        return parse_status(raw)


def parse_status(raw):
    result = []
    for record in raw.decode("utf-8").split("\0"):
        if not record:
            continue
        if len(record) < 4 or record[2] != " " or any(code in record[:2] for code in "RCU"):
            raise SyncError("Resolve Git renames or conflicts before synchronization.")
        result.append((record[:2], record[3:]))
    return result


def allowed_generated(name):
    path = PurePosixPath(name)
    if len(path.parts) < 2 or ".." in path.parts or PRIVATE_PATHS.search(name):
        return False
    if name == "Packages/packages-lock.json":
        return True
    if path.parts[0] == "Assets":
        return path.suffix.lower() in UNITY_ASSET_SUFFIXES
    return path.parts[0] == "ProjectSettings" and path.suffix.lower() in PROJECT_SETTINGS_SUFFIXES


def editor_version(text):
    return next((line.partition(":")[2].strip() for line in text.splitlines()
                 if line.startswith("m_EditorVersion:")), None)


def status(source, target):
    for label, repo in (("WSL", source), ("Windows", target)):
        print(f"{label}: {repo.path} [{repo.branch} {repo.head}]")
        for code, path in repo.changes:
            print(f"  {code} {path}")
    return source.head == target.head


def preflight(source, target):
    if source.path == target.path or source.branch != target.branch:
        raise SyncError("Select two separate checkouts on the same named branch.")
    if (target.path / "Temp" / "UnityLockfile").exists():
        raise SyncError("Close the Windows Unity project before synchronizing its checkout.")


def fetch(source, target):
    # Bundle refs directly between checkouts without configuring a remote.
    with tempfile.TemporaryDirectory(prefix="statue-transfer-") as directory:
        bundle = Path(directory) / "snapshot.bundle"
        ref = f"refs/heads/{source.branch}"
        source.run("bundle", "create", source.resolve(bundle), ref)
        target.run("fetch", "--no-tags", target.resolve(bundle), ref)


def require_ancestor(repo, parent, child):
    result = subprocess.run(repo.command("merge-base", "--is-ancestor", parent, child))
    if result.returncode != 0:
        raise SyncError("The checkouts have diverged. Review both histories before synchronizing.")


def publish(source, target, committed_only):
    preflight(source, target)
    if target.changes:
        raise SyncError("Windows has local changes. Review them and capture Unity-generated files before pushing.")
    if source.changes and not committed_only:
        raise SyncError("WSL has uncommitted files. Commit the milestone or explicitly select --committed-only.")
    if source.head != target.head:
        fetch(source, target)
        require_ancestor(target, target.head, "FETCH_HEAD")
        target.run("merge", "--ff-only", "FETCH_HEAD")
    if source.head != target.head or target.changes:
        raise SyncError("The Windows checkout does not match the committed WSL snapshot.")
    print(f"Unity checkout synchronized and clean at {source.head}.")


def import_generated(source, target):
    preflight(source, target)
    if target.changes:
        raise SyncError("Finish reviewing Windows changes before importing its generated commit.")
    if source.head == target.head:
        print(f"Both checkouts already share {source.head}.")
        return
    fetch(target, source)
    require_ancestor(source, source.head, "FETCH_HEAD")
    paths = subprocess.check_output(source.command("diff", "--name-only", "-z", "HEAD", "FETCH_HEAD"))
    for path in filter(None, paths.decode("utf-8").split("\0")):
        if not allowed_generated(path):
            raise SyncError(f"Windows authored an unsupported path: {path}")
        if path == VERSION_FILE and editor_version(source.read("show", f"HEAD:{path}")) != editor_version(
                source.read("show", f"FETCH_HEAD:{path}")):
            raise SyncError("The Windows-generated commit changes the approved Unity editor pin.")
    source.run("merge", "--ff-only", "FETCH_HEAD")
    if source.head != target.head:
        raise SyncError("The Unity-generated commit did not reach the WSL history.")
    print(f"Imported Unity-generated files into the authoritative history at {source.head}.")


def capture(source, target, approved_paths, message):
    preflight(source, target)
    if source.head != target.head:
        raise SyncError("For existing Windows-only commits, use pull. Otherwise synchronize HEAD before capture.")
    changes = target.changes
    if not changes:
        print("There are no Windows changes to capture.")
        return
    paths = {path for _, path in changes}
    if paths != set(approved_paths):
        raise SyncError("List every reviewed Windows change with --include. Inspect both checkouts using status.")
    if any(code[0] not in " ?" and code[1] != " " for code, _ in changes):
        raise SyncError("The same native path has staged and unstaged edits. Review both before capture.")
    for path in paths:
        if not allowed_generated(path):
            raise SyncError(f"Windows authored an unsupported path: {path}")
        if path == VERSION_FILE and editor_version(source.read("show", f"HEAD:{path}")) != editor_version(
                (target.path / path).read_text(encoding="utf-8")):
            raise SyncError("The Windows checkout changed the approved Unity editor pin.")
    # The caller reviews exact generated files, including any platform settings.
    target.run("add", "--", *sorted(paths))
    # Unity YAML commonly serializes empty keys with a trailing space.
    target.run("-c", "core.whitespace=-blank-at-eol", "diff", "--cached", "--check")
    target.run(
        "-c", "user.name=Project Statue", "-c", "user.email=baseline@project-statue.invalid",
        "-c", "commit.gpgsign=false", "commit", "-m", message,
    )
    import_generated(source, target)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--windows", type=Path, help="Path to the native checkout as seen by WSL.")
    parser.add_argument("action", choices=("status", "check", "push", "capture", "pull"))
    parser.add_argument("--committed-only", action="store_true", help="Push HEAD while WSL has in-progress edits.")
    parser.add_argument("--include", action="append", default=[], help="A reviewed Windows-generated path.")
    parser.add_argument("--message", help="Commit message for reviewed Unity changes.")
    args = parser.parse_args()
    try:
        source = Repository(ROOT)
        target = Repository((args.windows or checkout_path()).resolve(), WINDOWS_GIT, windows=True)
        if args.action in {"status", "check"}:
            equal = status(source, target)
            if args.action == "check" and (not equal or target.changes):
                raise SyncError("Unity requires identical commits and a clean Windows checkout.")
        elif args.action == "push":
            publish(source, target, args.committed_only)
        elif args.action == "pull":
            import_generated(source, target)
        else:
            if not args.message or not args.include:
                parser.error("capture requires --message and one --include per reviewed change.")
            capture(source, target, args.include, args.message)
    except (OSError, subprocess.CalledProcessError, SyncError) as error:
        parser.exit(1, f"Sync stopped: {error}\n")


if __name__ == "__main__":
    main()
