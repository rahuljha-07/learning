# Data models
The level catalog contains a version, seed and levels with stable ID, capacity, bottom-to-top color arrays, solution index pairs and minimum pours. Each color ID is positive and occurs exactly as many times as the tube capacity.

`ProgressData` v1 contains a version, coins, zero-based level index, reward IDs and owned SKU strings. V2 adds an opaque session payload and keeps the original ledger fields. The Water Sort payload contains a level ID, content version and ordered pour pairs. The original catalog and legal replay determine the current board. Completion uses the existing `level:<levelId>` reward identifier for idempotency. Keep stable SKU and level IDs across content releases. [Save design](SAVE_SYSTEM.md)
