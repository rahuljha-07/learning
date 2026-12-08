# Create the next game

Begin after the Water Sort founder, player and release gates are reviewed. Give the new game distinct gameplay, original content and an approved platform identity. Record actual effort by module.

1. Create `Assets/Games/<Game>/Domain`, `Presentation` and `Resources`. Put deterministic rules, a catalog schema, solver and versioned save payload in Domain. Give automated tests the actual catalog.
2. Add a separate Unity scene and controller. Compose `Statue.Core` and `Statue.UI` services in that controller. Use the save path and preference namespace from the configuration template. Keep Unity rendering and platform input outside rule code.
3. Assign stable content, wallet and reward IDs. Record generation, asset provenance and licensing. Exercise shop and reward transactions through the journal.
4. Run portable NUnit, Unity Edit Mode and Play Mode, and target development builds. Capture approved Unity source and metadata through the native synchronization workflow. Verify player contents, devices, privacy and IP before distribution.
5. Record which interfaces worked as-is and which needed adapters. Extract a versioned UPM package once two games demonstrate stable contracts. The 7–14 day target estimates small-game development effort. Validation, distribution and store review have separate schedules.

## Configuration template

Complete this table in the new module's design notes before wiring its composition root.

| Decision | Placeholder | Integration point |
|---|---|---|
| Internal name and source namespace | `<codename>` and `Statue.<Game>` | Scene, Domain and Presentation assembly definitions |
| Platform identifiers | Founder-approved Android and iOS identifiers | Unity Player Settings |
| Local save location | `<persistentDataPath>/<game>/progress.json` | `LocalProgress` or `FileProgressStore` |
| Preferences prefix and defaults | `<game>.`, audio, haptics, text and reduced motion | `UnityGamePreferences` |
| Layout and locale | Portrait reference size and approved language fallback | `PortraitStage` and `LocalText` |
| Content and schema | Catalog version, accepted stable IDs and provenance | Game catalog, build validator and tests |
| Wallet and collectibles | Stable SKU, coin cost, reward and achievement keys | `EarnableCatalog`, `Economy` and game rules |
| Optional daily play | UTC epoch, ordered roster, version, seed and transform | `DailySchedule` and game puzzles |
| Diagnostics and live-service policy | Bounded local history and Option C adapters | `LocalEventHistory`, `DisabledAds` and `DisabledPurchases` |

**Ball Sort** can share layout, transactions and save code. It needs a single-ball move rule and a solver and generator that use that rule. **Block Puzzle** needs occupancy, piece placement and line clearing. **Screw Puzzle** needs attachment and removal rules and an independent solver and art direction. Each game needs original content and device acceptance.
