# Game Migration Strategy

## 1. Purpose

Move the existing Spectrum game mods toward an independent operating mode without changing the current production behaviour or disrupting current Control Center users.

This document is a migration guide, not permission to edit or replace existing production releases. Each game migration must begin with source inspection and a reviewed plan.

## 2. Migration rules

- Preserve the existing game logic wherever possible.
- Do not remove current Control Center/Event Hub functionality from production builds.
- Work in a clearly named standalone branch, package or new repository.
- Identify dependencies by tracing actual code and runtime configuration.
- Replace mandatory hosted dependencies with local implementations only where the feature can safely operate locally.
- Retain hosted integrations as explicit optional adapters where they provide genuinely shared capabilities.
- Keep a regression checklist for current gameplay behaviour.
- Test on a clean machine/account with no Control Center membership.
- Document feature parity gaps instead of silently dropping features.

## 3. Common audit template

For every game, record:

### Project identity
- Source repository and canonical URL:
- Default branch / release branch:
- Current stable or test release:
- Game version(s):
- Mod loader and version:
- Runtime / language:
- Build and packaging process:

### Dependency inventory
For each dependency, record the code location, purpose, whether it is mandatory, and proposed replacement.

- Control Center authentication:
- Control Center API calls:
- Event Hub WebSocket / HTTP calls:
- Game Mods worker calls:
- Spectrum Base Mod dependency:
- Twitch API / EventSub calls:
- Central configuration:
- Membership / role / guest checks:
- Charity integration:
- Multi-streamer coordination:
- Update/download mechanism:
- Telemetry/logging:

### Behaviour inventory
- Chat events:
- Channel point redemptions:
- Donations/charity:
- Game actions:
- Configuration:
- Permissions:
- Multiplayer/server authority:
- Test tools:
- Recovery and reconnect behaviour:

### Proposed disposition
Classify every feature:
- **Standalone core:** must work locally without Control Center.
- **Optional hosted enhancement:** standalone mod works without it; connecting hosted service adds capability.
- **Hosted-only:** requires server-side coordination and is not part of the initial standalone feature set.
- **Deferred:** intentionally not migrated yet.

## 4. Proposed migration sequence

The sequence below is provisional and must be confirmed after the audit.

### A. R.E.P.O. — first .NET proof
Why first: it is a useful candidate to validate a local Twitch integration in a BepInEx environment before expanding to another .NET game.

Audit:
- BepInEx and plugin lifecycle.
- Current Control Center and Game Mods connection flow.
- Event Hub message format and reconnect logic.
- Twitch chat and channel-point event source.
- Streamer allow-list/weighting and lobby behaviour.
- Configuration persistence and test hooks.
- Charity event behaviour and which parts require hosted fan-out.

Migration:
1. Establish standalone development branch/package.
2. Add shared .NET Twitch adapter.
3. Add local Twitch authentication and connection UI/commands.
4. Map incoming events to the existing internal game-event model.
5. Preserve spawn and gameplay rules.
6. Keep optional hosted charity/multi-streamer features behind a separate adapter.
7. Test no-Control-Center operation and regression behaviour.

### B. PEAK — second .NET proof
Audit:
- Current repository identity and release state.
- BepInEx version and plugin lifecycle.
- Current redemption/event flow.
- Existing item and game-event logic.
- Any R.E.P.O.-specific assumptions that should not leak into shared code.

Migration:
1. Reuse shared .NET client and event contract.
2. Implement a PEAK-specific adapter.
3. Preserve game-specific action logic and settings.
4. Test local Twitch auth, events, reconnection and no-hosted-service mode.

### C. Minecraft — Java/Fabric implementation
Audit:
- Fabric mod entry points and lifecycle.
- Spectrum Base Mod dependency and exact responsibilities.
- Control Center browser authentication/pairing.
- Membership and authorised-streamer validation.
- EventSub subscription and relay path.
- Server/client authority, permissions and multiplayer topology.
- Spawn pool, variants, naming, configuration and test commands.

Migration:
1. Define Java implementation against the shared event contract.
2. Implement local OAuth and safe token storage for the server/runtime environment.
3. Decide whether Twitch connection belongs on the server, a dedicated companion process, or a client; do not assume a client-side connection is appropriate for a multiplayer server.
4. Replace mandatory dashboard pairing with an explicit standalone connection/configuration flow.
5. Preserve server-side authority over game actions.
6. Test with no Control Center membership and with multiple permitted players.
7. Document server administration and credential ownership.

### D. Stardew Valley — SMAPI and multiplayer
Audit:
- SMAPI lifecycle and supported runtime.
- Gateway/worker dependencies.
- Host versus farmhand responsibilities.
- How chat and redemption events are received and distributed.
- How game actions are synchronised to farmhands.
- Charity horde test and production behaviour.
- Configuration ownership and host changes.

Migration:
1. Confirm host is the Twitch-authenticated authority unless the existing design requires another explicit model.
2. Implement local Twitch connection through the shared .NET adapter if compatible.
3. Route game actions through the existing safe host/game-thread mechanism.
4. Keep farmhands as game clients, not holders of the broadcaster's Twitch credentials.
5. Classify charity and cross-channel features as standalone, optional hosted or hosted-only.
6. Test single-player, multiplayer host, farmhands, disconnects and host transitions.

## 5. Shared runtime implementations

The same logical event contract should be implemented independently for:
- .NET environments (BepInEx and potentially SMAPI).
- Java/Fabric.

Do not force a single binary/library across incompatible runtimes. Shared fixtures and contract tests are the mechanism for keeping behaviour consistent.

## 6. Feature parity matrix

Maintain a live matrix as audits and migrations proceed.

| Capability | R.E.P.O. | PEAK | Minecraft | Stardew |
|---|---|---|---|---|
| Direct local Twitch authentication | Audit | Audit | Audit | Audit |
| Chat messages | Audit | Audit | Audit | Audit |
| Channel points | Audit | Audit | Audit | Audit |
| Local configuration | Audit | Audit | Audit | Audit |
| Local test mode | Audit | Audit | Audit | Audit |
| Optional Control Center link | Audit | Audit | Audit | Audit |
| Charity / cross-channel features | Audit | Audit | Audit | Audit |
| Clean-install standalone test | Not started | Not started | Not started | Not started |

Update this matrix only when code and tests establish the status.

## 7. Regression test template

- Existing gameplay action still works.
- Existing configuration values retain intended meaning.
- Unsupported event types are safely ignored.
- Duplicate events do not trigger duplicate actions.
- Twitch disconnect does not crash or hang the game.
- Reconnect restores subscriptions correctly.
- Expired/revoked token gives a clear recovery path.
- Wrong broadcaster identity is detected.
- No token appears in logs or config exports.
- Optional hosted service outage does not break standalone core features.
- No Control Center account or membership is needed for standalone tests.
- Supported game and mod-loader versions are verified.

## 8. Migration completion

A migration is complete only when:
- the source and dependency audit is recorded;
- the standalone feature set and limitations are documented;
- clean-install tests pass;
- regression tests pass;
- package metadata and dependencies are correct;
- support and rollback instructions exist;
- the standalone release is published without replacing the existing production release.


## 9. In-repository source layout

Every game gets a paired directory:

```text
mods/
  repo/
    legacy/
    standalone/
  peak/
    legacy/
    standalone/
  stardew/
    legacy/
    standalone/
  minecraft/
    legacy/
    standalone/
```

### Legacy directories
- Contain an exact, frozen source snapshot from the existing production repository at a recorded commit.
- Preserve project files, source, documentation, build scripts and relevant workflows needed to understand/rebuild the baseline.
- Exclude secrets, local machine state, caches, generated build outputs and third-party game assemblies/binaries unless there is a clear, licensed requirement.
- Include a README with the upstream URL, commit SHA, import date, exclusions and a warning not to develop here.
- Do not apply formatting, refactors, renames or standalone changes to the snapshot.

### Standalone directories
- Contain the independent version being developed for the Mod Hub.
- May begin as a copy of the relevant legacy project when migration starts, followed by deliberate refactoring.
- Must document changes and preserve a clear comparison path to the legacy baseline.
- Must not rely on Control Center membership, pairing or Event Hub for documented core functionality.

### Import verification
For each baseline:
1. Pin the exact upstream commit SHA.
2. Compare the upstream tracked file list with the imported snapshot.
3. Verify content hashes for imported text/source files and binary assets that are intentionally included.
4. Record any exclusions and the reason for each.
5. Confirm no credentials, local configuration or unrelated game binaries were imported.
6. Mark the baseline as imported only after verification.

Do not use a moving branch name such as `main` as the only provenance reference.
