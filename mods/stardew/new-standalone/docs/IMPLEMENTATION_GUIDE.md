# Stardew Stream Summons — Step-by-Step Implementation Guide

Living execution checklist. Update this document in the same commit as every meaningful implementation change.

**Last updated:** 2026-12-28  
**Current phase:** Phase 1 — clean project foundation  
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
- [x] Add distinct trigger types: chat, chat commands, Bits, and channel points.
- [x] Add per-trigger settings and validation.
- [x] Add a provider-neutral rules engine for enablement, chance, and cooldown evaluation.
- [ ] Build against the target Stardew/SMAPI environment.
- [ ] Add automated tests for probability, cooldowns, and independent trigger state.
- [ ] Add active CI workflow at repository root or another supported workflow path.

**Acceptance:** Project compiles independently, contains no Spectrum endpoint/client dependency, and rules can be tested without Twitch or Stardew.

## Phase 2 — Reuse the proven Stardew gameplay system

- [ ] Review reference monster catalogue, constructor logic, progression model, location pools, and spawner.
- [ ] Identify and remove Spectrum command/networking types from gameplay dependencies.
- [ ] Copy/adapt minimum required gameplay files into the new project.
- [ ] Introduce provider-neutral `SpawnRequest`.
- [ ] Route developer test commands through the same spawn pipeline as Twitch events.
- [ ] Preserve progression-aware eligibility and safe spawn placement.
- [ ] Validate monster constructors and pool definitions.

**Acceptance:** Local developer commands spawn eligible monsters without a Twitch account or network connection.

## Phase 3 — Twitch OAuth and account connection

- [ ] Confirm public Twitch application registration and callback approach.
- [ ] Implement desktop OAuth with PKCE; no client secret in the mod.
- [ ] Implement token persistence and platform-appropriate secure storage.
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

### 2026-12-28 — Initial project foundation

- Created independent `StardewStreamSummons` SMAPI project and manifest.
- Added local configuration with independent defaults for chat, commands, Bits, and channel points.
- Added provider-neutral trigger kinds, rule model, validation, and chance/cooldown engine.
- Added this implementation guide and the design document.
- Twitch network code and Stardew monster gameplay code are not connected yet.
- Build and automated tests have not been run.
