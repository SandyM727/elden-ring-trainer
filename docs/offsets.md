# Elden Ring Trainer — Offset Tables

Offset tables live in `src-native/offsets/eldenring-<version>.json`.
Each key maps to a base-relative address inside `eldenring.exe` for that patch.

## Keys
- `PlayerHP`, `PlayerFP`, `PlayerStamina` — 4 bytes float each
- `PlayerPosition` — 12 bytes (X, Y, Z floats)
- `PlayerStatsStruct` — player level, runes, attributes
- `InventorySpawnBuffer` — item spawn injection buffer

## Adding a New Patch
1. Run `scripts/update-offsets.ps1 -GameVersion 1.17.0`
2. Diff and update the JSON with new addresses from your own CE table
3. Rebuild with `scripts/build-release.ps1`