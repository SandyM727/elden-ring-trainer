# Contributing to Elden Ring Trainer

Thanks for helping the community keep this trainer updated for new patches.

## Development
- .NET 8 SDK (x64) required
- `dotnet build EldenRingTrainer.sln`
- `dotnet test tests/EldenRingTrainer.Tests.csproj`

## Adding Cheats
1. Add the offset key to `src-native/offsets/eldenring-<version>.json`
2. Implement a service under `src/core/services/` (one service per cheat)
3. Register it in `TrainerBootstrap`
4. Wire the toggle in `TrainerWindow.xaml`

## Offset Tables
See `docs/offsets.md`. PRs updating offsets for new game patches are the most
valuable contribution.

## Code Style
- Nullable enabled, no suppressions without a comment
- One service per cheat, no god-classes
- Tests for offset parsing and profile serialization