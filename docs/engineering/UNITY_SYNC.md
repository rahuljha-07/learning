# WSL and native Windows Unity checkouts

The repository at `/home/rahuljha/project/water-sort` owns the Git history and regular source edits. The native project is `C:\Users\ASUS\source\water-sort`, accessible from WSL as `/mnt/c/Users/ASUS/source/water-sort`. Windows Unity and Android tooling run against the native checkout. Keep both checkouts and keep Unity project writing exclusive to one process.

Run from the WSL root:

```bash
python3 scripts/sync-unity.py status
python3 scripts/sync-unity.py push
python3 scripts/sync-unity.py check
```

The script uses a temporary local Git bundle and fast-forward only. It creates no remote. The check requires the same committed revision and a clean native worktree before launching Unity. If contributors are editing unrelated WSL files while Unity validates the last commit, use `push --committed-only` to publish just that committed snapshot. Dirty native files or divergent commits require review. The script never resets either checkout.

After importing, close the Editor, inspect `status`, review generated scenes, metadata, package lock and portable project settings, then pass every accepted path as a separate `--include`:

```bash
python3 scripts/sync-unity.py capture --include 'Assets/Scenes.meta' \
  --include 'Assets/Scenes/WaterSort.unity' \
  --include 'Assets/Scenes/WaterSort.unity.meta' \
  --message 'Capture reviewed Unity scene and metadata'
python3 scripts/sync-unity.py check
```

The example applies when those are the only native changes. Also include any reviewed lockfile, asset metadata, and other project settings from the run. Check settings for credentials, signing material and machine-only paths before capture. The capture commit is fast-forwarded back into WSL. If unrelated WSL work prevents that fast-forward, preserve both copies, resolve the WSL edits and use `pull` to import the captured commit. Normal source changes, merge-conflict resolution and release decisions originate in WSL.

Unity caches, local preferences, raw logs, test XML, visual capture working files and player build artifacts remain outside Git. Link sanitized verification summaries in STATUS. A native Git status showing only expected generated metadata is an invitation to review and capture, not to discard the project output.
