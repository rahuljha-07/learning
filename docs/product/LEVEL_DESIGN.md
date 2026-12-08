# Level pipeline

The release candidate's catalog retains the 100 original stable IDs in order, the documented seed and all stored solutions. Verify the accepted asset with `python3 tools/levels.py`. Add `--audit` for minimum-pour distributions and color-equivalent layouts. The two original equivalent pairs remain in the story catalog. The ten opening boards have minimum lengths of three to six pours. Human difficulty still needs observation. [Calibration](../../reports/difficulty-calibration.md)

Generate expansions into a new path outside Resources for review. This command builds a 24-level candidate.

```sh
python3 -m tools.append_levels --output /tmp/statue-candidate.json \
  --count 24 --colors 5 --seed 20261208 --min-pours 12 --max-pours 18
```

The generator preserves existing entries, appends stable IDs, rejects new color-equivalent layouts and stores its seed and difficulty settings. It bounds BFS and independently replays the entire output. The historical `--generate` command is for an empty catalog path. Review candidate minimum pours and player difficulty before adopting expansion content. Keep all accepted IDs and layouts. CI runs validator and expansion tests. Unity's `Statue/Validate puzzle catalog` menu and build callback replay stored solutions against runtime C# rules. The NUnit suite also independently solves the accepted boards.

## Daily schedule

UTC dates begin at December 7, 2026. The version-one schedule rotates 89 pinned story boards from IDs `v1-0011` through `v1-0100`, excluding `v1-0026` because its layout is color-equivalent to another board in the roster. Seeded, date-specific tube and color permutations preserve the legal move graph and shortest-path length. The roster repeats after 89 dates with date-specific presentation and completion keys. The archive includes all elapsed dates and future story additions leave existing Daily dates stable. A schedule or transformation change requires an explicit version and migration plan.
