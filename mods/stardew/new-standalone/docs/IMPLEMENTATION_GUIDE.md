# Stardew Stream Summons — Step-by-Step Implementation Guide

Living execution checklist. Update this document in the same commit as every meaningful implementation change.

**Last updated:** 2026-12-31  
**Current phase:** Phase 2 — Stardew gameplay foundation  
**Overall status:** In progress

## Status key

- [ ] Not started
- [~] In progress
- [x] Complete
- [!] Blocked / decision required

## Phase 0 — Product boundaries and architecture

- [x] Create a new product directory separate from `legacy/` and the imported `standalone/` reference.
- [x] Establish direct-to-Twitch architecture: no Spectrum account, pairing service, gateway, or relay.
- [x] Define Twitch transport, event normalisation, trigger rules, and Stardew gameplay boundaries.
- [x] Record security, multiplayer, and reliability principles.
- [x] Create the design document and this living guide.

**Acceptance:** All new work is under `mods/stardew/new-standalone/`; reference directories remain unchanged.

## Phase 1 — Clean project foundation

- [x] Create an independent SMAPI project and assembly identity.
- [x] Create a new SMAPI manifest with no Spectrum or GMCM dependency.
- [x] Add a standalone SMAPI entry point and local configuration model.
- [x] Add distinct trigger types: chat, commands, Bits, and channel points.
- [x] Add per-trigger settings and validation.
- [x] Add a provider-neutral rules engine for enablement, chance, and cooldown evaluation.
- [x] Add GitHub Actions CI using SMAPI's official reference-assembly build environment.
- [x] Add isolated automated tests for trigger rules and cooldown behaviour.
- [ ] Confirm successful CI build and test results.

**Acceptance:** Project compiles independently, contains no Spectrum endpoint/client dependency, and rules can be tested without Twitch or Stardew.

## Phase 2 — Reuse the proven Stardew gameplay system

- [x] Review the reference monster catalogue, constructor logic, progression model, location pools, and spawner.
- [x] Identify Spectrum command/networking dependencies in the old spawner and entry point.
- [x] Copy/adapt the monster catalogue, progression snapshot, location pools, and pool diagnostics into the new project.
- [x] Introduce provider-neutral `SpawnRequest`.
- [x] Replace the old command/network-coupled spawner with a local Stardew gameplay adapter.
- [x] Add local developer console commands that use the same spawn request path intended for Twitch events.
- [ ] Confirm a successful CI build against the available reference assemblies.
- [ ] Run catalogue validation and constructor tests in a loaded host save.
- [ ] Verify progression gates and safe tile selection in-game.

**Acceptance:** Local developer commands spawn eligible monsters without a Twitch account or network connection.

## Phase 3 — Twitch OAuth and account connection

- [ ] Confirm public Twitch application registration and callback approach.
- [ ] Verify supported desktop OAuth flow, redirect URI, and required scopes against current Twitch documentation.
- [ ] Implement token persistence using platform-appropriate secure storage.
- [ ] Implement token refresh, logout, revocation, and invalid-token recovery.
- [ ] Show connected broadcaster identity and status in-game.
- [ ] Ensure tokens never enter logs, source control, or multiplayer messages.

**Acceptance:** Streamer can connect/disconnect their account without Spectrum services.

## Phase 4 — Twitch event transport

- [ ] Implement EventSub WebSocket lifecycle.
- [ ] Subscribe to chat and broadcaster event types for Bits and channel points.
- [ ] Implement reconnect handoff, bounded backoff, and session recovery.
- [ ] Normalise events into provider-neutral records.
- [ ] Deduplicate event deliveries.
- [ ] Parse configured chat commands.
- [ ] Enforce command-vs-ordinary-chat precedence.
- [ ] Confirm required scopes and broadcaster eligibility/error messages.

**Acceptance:** Twitch events reach the local event queue without invoking Stardew APIs from network callbacks.

## Phase 5 — Rules-to-game integration

- [ ] Map each normalised event to its independent trigger rule.
- [ ] Evaluate count, chance, cooldown, and per-viewer cooldown.
- [ ] Convert accepted results into provider-neutral spawn requests.
- [ ] Queue requests for the SMAPI game thread.
- [ ] Enforce host-only event ownership in multiplayer.
- [ ] Add queue limits, rate limits, and safe failure handling.
- [ ] Decide and implement Bits amount handling and channel-point reward filtering.

**Acceptance:** Each Twitch event source independently produces configured monster requests.

## Phase 6 — In-game configuration and status UI

- [ ] Add a dedicated in-game configuration experience.
- [ ] Add Connect / Disconnect Twitch controls.
- [ ] Show broadcaster identity and transport status.
- [ ] Add independent toggles and settings for all four triggers.
- [ ] Add monster pool/difficulty selection.
- [ ] Add test buttons and recent event diagnostics.
- [ ] Validate and persist settings safely.

**Acceptance:** Streamer can configure the mod without editing JSON or using a web dashboard.

## Phase 7 — Multiplayer, safety, and resilience

- [ ] Verify only host connects to Twitch.
- [ ] Verify host-side spawns synchronise correctly to farmhands.
- [ ] Test reconnects, duplicate events, token expiry, logout, and title transitions.
- [ ] Test paused/disabled spawning and queue overflow.
- [ ] Verify all game mutations occur on the game thread.
- [ ] Verify no production Spectrum service is contacted.

**Acceptance:** Multiplayer sessions remain stable and events cannot cause unsafe or duplicate game actions.

## Phase 8 — Packaging, documentation, and release

- [ ] Finalise mod identity, version, icon, and release notes.
- [ ] Build a clean distributable package.
- [ ] Document prerequisites, installation, updates, and uninstall.
- [ ] Document Twitch connection and permissions.
- [ ] Document trigger settings and troubleshooting.
- [ ] Test clean installation on a separate Stardew profile.
- [ ] Confirm licensing/redistribution rights for reused source.
- [ ] Publish artifacts only after explicit approval.

**Acceptance:** A new streamer can install, authorise Twitch, configure triggers, and use the mod without Spectrum infrastructure.

## Change log

### 2026-12-31 — Add trigger rules unit tests

- Added a standalone .NET test project that links only the provider-neutral trigger rules source files. It does not load SMAPI, Stardew, or Twitch.
- Covered guaranteed spawn counts, disabled rules, failed probability not consuming cooldown, channel-wide cooldown, per-viewer cooldown, trigger independence, and cooldown reset.
- Extended GitHub Actions to run the test suite after compiling the mod.
- Tests are pending the next GitHub Actions result.

### 2026-12-31 — Fix CI game-reference environment

- Diagnosed the first GitHub Actions failure: dependency restore succeeded, but the build package could not find a Stardew Valley game folder on the hosted runner.
- Replaced the plain .NET setup step with Pathoschild's official `SMAPI-ModBuildWorkflow/add-build-environment@v1` action. It installs the .NET 6 SDK and places Stardew/SMAPI reference assemblies in the standard Linux game path, so CI can compile without downloading or installing the paid game.
- The reference-assembly repository currently documents Stardew Valley 1.6.15 and SMAPI 4.4.0. The project's manifest currently declares SMAPI 4.5.0 minimum, so CI success against these reference assemblies will be a compile check, not a substitute for testing against the user's installed SMAPI 4.5.2 runtime.
- Next check: confirm the new GitHub Actions run completes; fix any actual compiler errors it reports.

### 2026-12-29 — Initial build automation

- Added `.github/workflows/stardew-standalone.yml` to restore and build the new standalone project on changes to its directory, pull requests, and manual dispatch.
- The first run restored NuGet dependencies successfully but failed during compilation because no Stardew game/reference folder existed on the hosted runner. Replaced its environment setup on 2026-12-31.

### 2026-12-28 — Phase 2 gameplay foundation

- Imported the existing monster catalogue, progression snapshot, location pools, and diagnostics into the new namespace.
- Replaced the Spectrum-command-based spawner with a small local adapter accepting `SpawnRequest`.
- Added host-only local console tests: `sss_spawn_random`, `sss_spawn`, and `sss_spawn_horde`.
- Added `sss_catalog_test` (constructor/setup checks without world insertion) and `sss_pool_status` (progression/pool diagnostics).
- The new gameplay path contains no Twitch client, Spectrum networking types, gateway URL, or Control Center dependency.
- Build and in-game constructor/progression tests have not yet been run.

### 2026-12-28 — Initial project foundation

- Created independent `StardewStreamSummons` SMAPI project and manifest.
- Added local configuration with independent defaults for chat, commands, Bits, and channel points.
- Added provider-neutral trigger kinds, rule model, validation, and chance/cooldown engine.
- Added this implementation guide and the design document.
- Twitch network code and Stardew monster gameplay code were not connected at that stage.
