# Data models

The level catalog contains a schema version, seed and ordered levels. Each level has a stable ID, capacity, bottom-to-top color arrays, zero-based solution pairs and a minimum-pour count. Each positive color ID occurs exactly as many times as the capacity. The story selector uses catalog order. Archives and rewards use stable IDs.

| Save data | Purpose |
|---|---|
| `ProgressData` | Version, coin balance, zero-based story cursor, reward ledger, owned SKU list, optional opaque `session` and `extension` strings. |
| Story `SavedPuzzle` | Level ID, catalog version and flat sequence of ordered source and destination indices. The catalog and legal replay determine the current board and undo history. |
| `WaterSortProgress` v1 | Tutorial completion, highest unlocked story index, active UTC Daily date, Daily attempts and reef placements. Stored in `ProgressData.extension`. |
| `DailyAttempt` | UTC date and its `SavedPuzzle`. The puzzle stores the catalog board ID and Daily transformation version. |
| `ReefPlacement` | Owned SKU and one configured zone and site pair. Moving the piece changes its placement while preserving ownership. |
| Reward ledger | `level:<id>`, `daily:<yyyy-MM-dd>` and `achievement:<id>` keys make each qualifying reward idempotent. |

Legacy v1 progress lacks the optional payloads. V2 progress created before Daily and reef placement already has the story session and gets a fresh extension when opened. Keep level, SKU, zone, site and reward identifiers stable. [Save design](SAVE_SYSTEM.md)
