# R.E.P.O. — standalone implementation

**Status: Audit complete; project shell not yet created.**

This is the independent R.E.P.O. mod project. The existing production implementation is preserved in [`../legacy/`](../legacy/) and must remain unchanged.

## Project rules

- This project must work without a Spectrum Control Center account, membership, pairing code or mandatory Event Hub relay.
- Twitch authentication and event delivery will be owned by the local mod through a Twitch-supported native-app flow.
- Game-specific catalogue discovery, validation, player targeting and native spawn execution remain inside this project.
- Shared multiplayer spawns must continue to execute through the current R.E.P.O. host and native Photon/game APIs.
- Keep Unity/game API calls on the main thread.
- Keep optional hosted features (for example cross-channel charity fan-out and central lobby coordination) behind a separate adapter; they must not be required for standalone core features.
- Do not put Twitch client secrets, hosted service credentials or game assemblies in this directory or in Git.

## Current baseline

- Legacy version: `0.11.0`
- Runtime: .NET Standard 2.1 / C#
- Loader: BepInEx 5
- Multiplayer: Photon PUN
- Game source and build dependencies: see [the R.E.P.O. migration audit](../../../docs/REPO-MIGRATION-AUDIT.md).

## Planned layout

```text
standalone/
  src/
    Plugin.cs
    Game/
    Twitch/
    Events/
    Configuration/
  tests/
  docs/
  SpectrumRepoStandalone.csproj
```

The exact source split may change during implementation, but Twitch transport must remain separate from game logic.

## First milestones

1. Create an independent buildable project shell and define local game-assembly reference configuration.
2. Port and test the game-side spawn/catalogue code without hosted services.
3. Add normalized event contracts and deduplication.
4. Implement and test local Twitch OAuth, chat and EventSub handling against current Twitch documentation.
5. Connect supported local Twitch events to game actions.
6. Validate single-player, host/client multiplayer, reconnect and clean-install behaviour.

See [the migration audit](../../../docs/REPO-MIGRATION-AUDIT.md) for the current dependency map, feature inventory, risks and open decisions.
