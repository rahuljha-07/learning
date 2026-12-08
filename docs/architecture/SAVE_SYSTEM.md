# Save system

`progress.json` and `progress.json.bak` are interchangeable committed slots. StudioCore validates each and reads the highest valid revision. Legacy v1 JSON gives the primary precedence. Migration preserves the story index, coins, reward IDs and owned SKUs. The next write publishes v2 to the other slot.

A v2 slot carries the `StatueSave/1` header and a SHA-256 checksum over its revision and JSON payload. The writer holds a per-save lock, compares the current slot against the version it loaded, writes and flushes `progress.json.tmp`, then moves it to the inactive slot. A partial or complete temporary write can be discarded when reopening. The last committed slot remains available during publication. The journal detects accidental corruption and refuses unknown future formats.

The additive extension field uses the existing v2 journal. The story cursor and `session` still describe the story board. The `extension` holds versioned Water Sort state, including independent saved attempts for each UTC Daily date, the active mode, tutorial and reef placement. A player can resume the story after a Daily challenge and return to each date's saved board. A newer extension, story catalog or Daily board version is protected from overwrite by the current game. An unreadable extension can be recreated while preserving the wallet and owned collection. Earlier executables predating the extension can discard that field if they write the v2 save. Keep a backup before testing a downgrade.

Puzzle moves, mode changes, reward grants, purchases and placements commit their related state together. A failed board write restores the last in-memory state and exposes a retry path. Sound effects, music, haptics, reduced motion, liquid numbers and larger text are separate namespaced PlayerPrefs. Data is local to the app installation.

Portable tests cover v1 migration, stale writers, damaged and unpublished slots, and a combined story, Daily, ownership and placement commit. Unity exercises its JSON adapter separately. Abrupt process termination and filesystem behavior on target devices remain device QA. [Data models](DATA_MODELS.md) · [Project status](../../STATUS.md)
