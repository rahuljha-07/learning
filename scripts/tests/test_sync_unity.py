import importlib.util
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest


spec = importlib.util.spec_from_file_location("sync_unity", Path(__file__).parents[1] / "sync-unity.py")
sync = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = sync
spec.loader.exec_module(sync)


class SyncTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory(prefix="statue-sync-test-")
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name)
        self.source = self.repository("source")
        (self.source.path / "README.md").write_text("initial\n")
        version = self.source.path / sync.VERSION_FILE
        version.parent.mkdir()
        version.write_text("m_EditorVersion: 6000.3.30f1\n")
        self.source.run("add", ".")
        self.source.run("commit", "--quiet", "-m", "Initial")
        target = self.root / "native"
        subprocess.run(["git", "clone", "--quiet", "--no-local", self.source.path, target], check=True)
        self.target = sync.Repository(target)
        self.target.run("remote", "remove", "origin")
        self.configure(self.target)

    def repository(self, name):
        path = self.root / name
        path.mkdir()
        repo = sync.Repository(path)
        repo.run("init", "--quiet", "-b", "main")
        self.configure(repo)
        return repo

    @staticmethod
    def configure(repo):
        for command in (("config", "user.name", "Statue Tests"),
                        ("config", "user.email", "tests@example.invalid"), ("config", "commit.gpgsign", "false")):
            repo.run(*command)

    def test_publish_advances_clean_native_to_committed_snapshot(self):
        (self.source.path / "README.md").write_text("new source\n")
        self.source.run("commit", "--quiet", "-am", "Advance source")
        (self.source.path / "draft").write_text("local draft\n")
        with self.assertRaises(sync.SyncError):
            sync.publish(self.source, self.target, committed_only=False)
        sync.publish(self.source, self.target, committed_only=True)
        self.assertEqual(self.source.head, self.target.head)
        self.assertEqual("new source\n", (self.target.path / "README.md").read_text())
        self.assertFalse((self.target.path / "draft").exists())

    def test_dirty_native_is_preserved(self):
        old = self.target.head
        (self.target.path / "README.md").write_text("native edit\n")
        with self.assertRaises(sync.SyncError):
            sync.publish(self.source, self.target, committed_only=False)
        self.assertEqual(old, self.target.head)
        self.assertEqual("native edit\n", (self.target.path / "README.md").read_text())

    def test_capture_requires_exact_review_and_fast_forwards_both(self):
        path = "Assets/Scene Folder/Board.unity.meta"
        generated = self.target.path / path
        generated.parent.mkdir(parents=True)
        generated.write_text("fileFormatVersion: 2\n")
        (self.source.path / "README.md").write_text("in-progress source\n")
        with self.assertRaises(sync.SyncError):
            sync.capture(self.source, self.target, ["Assets/Unreviewed.meta"], "Capture")
        sync.capture(self.source, self.target, [path], "Capture")
        self.assertEqual(self.source.head, self.target.head)
        self.assertEqual(generated.read_bytes(), (self.source.path / path).read_bytes())
        self.assertEqual("in-progress source\n", (self.source.path / "README.md").read_text())
        self.assertEqual("", self.source.read("remote"))
        self.assertEqual("", self.target.read("remote"))

    def test_editor_pin_cannot_change_during_capture(self):
        (self.target.path / sync.VERSION_FILE).write_text("m_EditorVersion: 6000.3.21f1\n")
        with self.assertRaisesRegex(sync.SyncError, "approved Unity editor pin"):
            sync.capture(self.source, self.target, [sync.VERSION_FILE], "Capture")
        self.assertEqual(self.source.head, self.target.head)
        self.assertEqual(" M", self.target.changes[0][0])

    def test_unsafe_generated_paths_are_refused(self):
        for path in ("Library/File.asset", "Assets/../.env", "Assets/Credentials.asset", "ProjectSettings/key.p12",
                     "Assets/GameLogic.cs"):
            self.assertFalse(sync.allowed_generated(path))
        self.assertTrue(sync.allowed_generated("Packages/packages-lock.json"))

    def test_divergence_requires_deliberate_resolution(self):
        for repo in (self.source, self.target):
            (repo.path / "README.md").write_text(f"{repo.path.name}\n")
            repo.run("commit", "--quiet", "-am", "Independent commit")
        original = self.target.head
        with self.assertRaisesRegex(sync.SyncError, "diverged"):
            sync.publish(self.source, self.target, committed_only=False)
        self.assertEqual(original, self.target.head)
