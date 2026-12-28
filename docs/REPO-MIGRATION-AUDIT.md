# R.E.P.O. standalone migration audit

**Status:** Initial source audit complete; implementation not started.  
**Legacy baseline:** R.E.P.O. mod 0.11.0, pinned upstream commit `cca1c56ee6aadd9ca8743d9af102e878bb278a56`.  
**Source location:** [`mods/repo/legacy/`](../mods/repo/legacy/).

This document records what the imported source actually does and what the standalone implementation must replace. It does not authorise changes to the legacy baseline or the production repository.

## 1. Project identity

| Item | Current baseline |
|---|---|
| Game | R.E.P.O. |
| Mod loader | BepInEx 5 |
| Runtime target | .NET Standard 2.1 |
| Language | C# |
| Multiplayer | Photon PUN / R.E.P.O. host authority |
| Plugin ID | `com.spectrum.repomod` |
| Current version | `0.11.0` |
| Package | Vortex/Nexus archive containing `SpectrumRepoMod.dll` |
| Required mod dependency | BepInEx 5 |
| Additional Spectrum Base Mod dependency | None identified in the project file |

The exact game build and supported BepInEx package version need to be recorded from the current production build environment before a standalone release.

## 2. Existing feature inventory

| Feature | Current implementation | Standalone disposition |
|---|---|---|
| Twitch account connection | Device-code pairing approved through Spectrum Control Center; host credential issued by Game Mods | **Replace:** local Twitch OAuth initiated from the game mod |
| Twitch channel-point redemptions | Arrive as `repo.spawn.request` messages through the hosted Game Mods gateway | **Replace:** local Twitch event subscription and normalized redemption handling |
| Valuables | Dynamic catalogue discovery and validated native spawn | **Preserve** |
| Monsters | Dynamic `EnemySetup` discovery and native host-side spawn | **Preserve** |
| Utility/shop items | Behaviour-based catalogue with explicit non-combat safety checks | **Preserve** |
| Random category | Weighted choice across enabled categories with eligible candidates | **Preserve**, with local settings replacing remote policy |
| Player targeting | Redemption's Photon actor number resolves to a live player avatar | **Preserve** |
| Multiplayer replication | Current R.E.P.O. host executes shared spawns through Photon/game APIs | **Preserve** |
| Duplicate protection | Request IDs cached locally (bounded to 512) and acknowledged to gateway | **Preserve and adapt** to Twitch event IDs |
| Spawn callouts | Native possessed-chat phrases with per-category local BepInEx settings | **Preserve** |
| Modded content registration | Public `RepoSpawnRegistry` API | **Preserve or version deliberately** |
| Local testing | F8 panel and host-only test spawn buttons | **Preserve** |
| Live catalogue reporting | Catalogue and diagnostics sent to hosted service | **Defer or make optional**; not needed for local spawning |
| Central lobby coordination | Game Mods correlates streamer connections and routes requests to the current host | **Optional hosted enhancement** |
| Cross-channel charity fan-out | Depends on hosted charity/event routing, not the local game spawn executor | **Optional hosted enhancement / separate audit** |

### Existing spawn categories

- `valuable`
- `monster`
- `utility_item`
- `random` (weighted selection across enabled categories)

The current remote policy carries category enabled flags and weights. The standalone version needs local configuration with sensible defaults and clear controls; it must not silently assume a Control Center policy is available.

## 3. Hosted dependency map

### Mandatory in the current version

1. **Spectrum Game Mods worker**
   - `POST /connect/repo/pairing/start`
   - `POST /connect/repo/pairing/poll`
   - WebSocket at `wss://spectrum-game-mods.rydrakeandlonk.workers.dev/connect/repo/{broadcaster_user_id}`
   - Issues and validates the private host credential.
   - Registers the mod session, receives session/config messages, accepts spawn requests, and receives acknowledgements.
   - Coordinates lobby membership and current host routing.

2. **Spectrum Control Center**
   - Browser approval of the pairing code.
   - Twitch identity and Spectrum membership/host eligibility checks.
   - Remote category enabled flags and weights / operator configuration.

3. **Event Hub / Twitch ingress**
   - The R.E.P.O. mod does not own a Twitch EventSub client.
   - Redemptions reach the game through the hosted service path; Twitch subscription and event ingress are outside this repository's game runtime.

### Not a direct dependency in the current game project

- No direct Twitch API/EventSub client is present in the R.E.P.O. source.
- No Spectrum Base Mod reference is present in the project file.
- No direct Control Center HTTP client is present in the R.E.P.O. plugin; the browser approval and hosted gateway bridge the service boundary.

## 4. Existing runtime structure

| File | Responsibility | Migration approach |
|---|---|---|
| `src/Plugin.cs` | BepInEx lifecycle, F8 panel, pairing orchestration, session state, request deduplication, target resolution, callouts | Retain game-facing lifecycle; replace pairing/gateway orchestration |
| `src/Runtime/RepoPairingClient.cs` | Hosted device-code pairing | Remove from standalone runtime; replace with local Twitch auth adapter |
| `src/Runtime/RepoGatewayClient.cs` | Hosted WebSocket, session state, catalogue reporting, remote policy, spawn messages/acks | Replace core event path; keep hosted adapter separate if optional features require it |
| `src/Runtime/RepoCatalogBuilder.cs` | Combines catalogue sources and mod registrations | Preserve |
| `src/Runtime/RepoValuableCatalogue.cs` | Valuable discovery | Preserve |
| `src/Runtime/RepoMonsterCatalogue.cs` | Monster discovery | Preserve |
| `src/Runtime/RepoUtilityItemCatalogue.cs` | Utility item discovery and classification | Preserve |
| `src/Runtime/RepoRuntimeModels.cs` | Runtime policy and candidate validation | Preserve validation; replace remote policy source |
| `src/Runtime/RepoSpawnExecutor.cs` | Native spawn execution | Preserve and regression-test |
| `src/Runtime/RepoSpawnRegistry.cs` | Public API for modded spawn registrations | Preserve or intentionally version |
| `src/Runtime/RepoSpawnTarget.cs` | Typed target references | Preserve |
| `src/Rewards/*` | Reward selection / policy helpers and tests | Inspect for current inclusion/use before deciding what to carry forward |

## 5. Security and reliability findings

- The current pairing flow receives a private host token and stores it in ordinary BepInEx configuration alongside the gateway URL. This is a hosted-service credential, not a Twitch token. Standalone must not carry this credential forward as its local Twitch authentication design.
- The standalone local OAuth flow must use a Twitch-supported native-app flow, validate the authenticated broadcaster identity, request only required scopes, and use protected local token storage where available.
- The existing gateway runs network I/O asynchronously and queues received messages for execution on Unity's main thread. Preserve this thread boundary.
- The existing gateway retries connections on a fixed five-second delay. Standalone Twitch transport should use bounded backoff and the current Twitch reconnect/session rules rather than copying this retry loop blindly.
- Current message receive code has a 1 MB cap. New local event parsing should also impose explicit size and field limits.
- Current request deduplication is keyed by gateway request ID. The local event path should deduplicate using Twitch's stable event/message identifier, and must still ensure one game action per source event.
- Host authority is checked immediately before execution. This must remain a hard gate; local Twitch connectivity must never let a non-host client create a second shared spawn.
- Unity/game API work is dispatched to the main thread. No Unity object access should occur on WebSocket or OAuth background continuations.
- Logs must not contain access/refresh tokens or hosted credentials.

## 6. Build and packaging constraints

The legacy project targets `netstandard2.1`, uses `BepInEx.Core`, and compiles against R.E.P.O./Unity/Photon assemblies from `../Uploads/Managed/`. Those local game assemblies were intentionally excluded from the legacy snapshot, so the imported copy is not expected to build by itself.

For standalone:
- Keep game-provided assemblies out of Git.
- Establish one documented local reference directory or build property for the exact supported game install.
- Add a pre-build check that reports missing required assemblies clearly.
- Keep the package output separate from source and include only files required by the chosen install format.
- Retain the current Vortex/manual ZIP route; do not make the Mod Hub installer a prerequisite.
- Confirm the current Nexus workflow's package and release gates before reusing it.

## 7. Standalone architecture proposal

Keep game logic independent of Twitch transport:

```text
BepInEx Plugin / F8 UI
        |
        +-- Local Settings
        |
        +-- Twitch Client Adapter
        |      +-- OAuth / Token Store
        |      +-- Chat / EventSub transports
        |      +-- Normalized event stream
        |
        +-- Event Router / Deduplicator
        |      +-- Channel point redemption -> spawn command
        |      +-- (future supported events)
        |
        +-- R.E.P.O. Game Adapter
               +-- Catalogue discovery / validation
               +-- Player and host resolution
               +-- Native spawn executor
               +-- Spawn callouts
```

The exact Twitch transport and scopes are not decided in this audit. Chat and channel-point redemptions must be treated as distinct capabilities and checked against current Twitch documentation before implementation. Do not assume that one permission or transport covers both.

### Optional hosted adapter

Keep multi-streamer lobby routing, cross-channel charity fan-out and central operator dashboards outside the local core. If retained, expose them as a separately visible optional connection mode. An outage or missing configuration for that adapter must not disable direct local Twitch functionality.

## 8. Migration sequence

1. **Create the standalone project shell** with its own project file, assembly/plugin identity, local game-reference configuration and build checks.
2. **Move game logic first**: copy the catalogue, validation, spawn execution, target and callout code into standalone without hosted transport.
3. **Add local settings and a local test mode**; prove the game-side spawn path still works before Twitch is connected.
4. **Define normalized events and deduplication** independent of Twitch payload types.
5. **Audit current Twitch OAuth, chat and EventSub documentation**, then implement the local .NET Twitch adapter and token lifecycle.
6. **Wire channel-point events to the existing spawn command**, preserving host authority and player targeting where a target can be resolved.
7. **Add optional hosted capabilities only after standalone core works.**
8. **Run multiplayer and clean-install regression tests**, then package a private test build.

## 9. Open questions / validation gates

- Which exact R.E.P.O. game build and managed assemblies should the standalone project target?
- Which Twitch application registration and redirect strategy will be used for native desktop OAuth?
- Which Twitch scopes are required for channel-point redemptions, and which separate scope/transport is needed for chat?
- What is the desired standalone multi-streamer model: one authenticated broadcaster per game instance initially, or multiple local broadcaster connections?
- How should redemption targeting work when the authenticated broadcaster is not the player hosting the R.E.P.O. lobby? The existing hosted router resolves this across participants; a local-only mode needs an explicit rule.
- Which hosted capabilities should remain optional in the first standalone release?

Do not block the first game-side standalone proof on optional hosted coordination. First prove local settings, catalogue and native host-authoritative spawning.
