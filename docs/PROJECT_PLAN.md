# Spectrum Mod Hub — Project Plan

## 1. Vision

Build an independent distribution and onboarding platform for Spectrum game mods. A streamer can discover a mod, sign in to the website with Twitch, download it, install it, authenticate Twitch from the local game mod, and use its supported core features without a Spectrum Control Center account.

The Mod Hub is a new product surface. The existing Control Center, Event Hub, and production mod behaviour remain operational and unchanged during this project.

## 2. Product outcomes

### Streamer outcomes
- Discover available mods by game.
- Understand features, requirements, supported game versions and known limitations before downloading.
- Sign in with Twitch to have a personal website session.
- Download releases directly or install through an optional Windows installer.
- Connect Twitch from the mod itself, independently of Control Center.
- Configure, test, update and uninstall supported mods without needing Control Center.

### Maintainer outcomes
- Publish versioned releases with structured metadata.
- Maintain compatibility information and changelogs.
- Reuse Twitch integration logic across games where language/runtime permits.
- Keep game-specific gameplay code intact.
- Preserve optional advanced integrations with Spectrum services.
- Avoid disrupting current users and production deployments.

## 3. Guiding rules

1. No breaking changes to existing production repositories or deployments as part of standalone development.
2. Consolidate the existing game-mod repositories into this repository before beginning standalone migration work.
3. Separate website authentication from local game-mod authentication.
4. Do not put client secrets or server credentials in distributed client software.
5. Do not make the installer a prerequisite for direct downloads.
6. Do not duplicate gameplay implementations unless there is a compelling, documented reason.
7. Every migrated mod must pass a clean-machine standalone acceptance test.
8. Advanced features that still require a hosted Spectrum service must be identified honestly and remain optional.
9. Version compatibility and dependency requirements must be explicit in release metadata.
10. Prefer small pull requests and independently testable milestones.

## 4. Delivery phases

### Phase 0 — Repository and project foundation
- [x] Create the independent `spectrum-mod-hub` repository.
- [x] Establish project overview and planning documents.
- [ ] Confirm repository visibility, default branch, licensing and contribution expectations.
- [ ] Add issue templates and pull-request template.
- [ ] Establish a project board or milestone labels.
- [ ] Add CI checks for documentation and future code.
- **Exit criteria:** project scope and rules are recorded; no production project has been modified.

### Phase 1 — Consolidate existing mod repositories
- [x] Import each existing mod repository into its own game folder under `mods/`.
- [x] Preserve the original project structure, source, build files, documentation, manifests, workflows, tests and mod-owned assets in frozen `legacy/` snapshots.
- [x] Record upstream commit provenance and import verification in `mods/BASELINES.md`.
- [x] Copy the imported project files into their matching `standalone/` workspaces as the starting point for each migration.
- **Exit criteria:** all four mod projects are together in this repository, with the original snapshots kept unchanged and separate standalone workspaces ready.

### Phase 2 — Work through the mods
- [x] Copy the complete mod-owned project source, build files, documentation, tests, manifests, workflows and assets into each game's `standalone/` workspace, preserving the original folder structure.
- [ ] Work through R.E.P.O., PEAK, Minecraft and Stardew Valley one at a time to adapt each copied project for standalone operation.
- [ ] Preserve gameplay behaviour while separating it from mandatory hosted services.
- [ ] Build and test each standalone project before considering that game complete.
- **Exit criteria:** each mod has its own standalone project and verified baseline functionality.

### Phase 3 — Twitch integration design and proof of concept
- [ ] Register/confirm the Twitch application(s), ownership, redirect strategy and required scopes.
- [ ] Decide whether website and desktop clients share a Twitch application or use separate applications; document the security and operational trade-offs.
- [ ] Define local OAuth flow (prefer Authorization Code with PKCE for native clients where supported).
- [ ] Define secure local token storage and revocation behaviour per operating system/runtime.
- [ ] Define Twitch EventSub WebSocket lifecycle, subscription creation, reconnect, session replacement, keepalive, revocation and error handling.
- [ ] Define chat ingestion approach and required scopes separately from EventSub channel-point subscriptions.
- [ ] Define a language-neutral normalized event contract.
- [ ] Build a small test client outside any game.
- [ ] Verify broadcaster identity and permissions; never trust a username supplied by a client as proof of identity.
- **Exit criteria:** a local test application can authenticate a Twitch account, receive the approved test events, recover from disconnects and store credentials safely.

### Phase 3 — Shared client libraries and adapters
- [ ] Implement a reusable .NET Twitch client for BepInEx/SMAPI-compatible environments where technically appropriate.
- [ ] Implement a Java Twitch client for Fabric.
- [ ] Keep shared event schemas and behavioural contracts language-neutral.
- [ ] Define a small adapter interface consumed by each game mod.
- [ ] Add structured logs, diagnostics, connection status and a local test-event facility.
- [ ] Add automated tests for parsing, deduplication, reconnect and token lifecycle.
- **Exit criteria:** reference clients in both runtimes meet the same event-contract tests.

### Phase 4 — Standalone Twitch integration
- [x] Create an isolated standalone BepInEx project shell in `mods/repo/standalone/` (gameplay and Twitch integration are not yet ported).
- [ ] Create the standalone test branch/package and validate the first build without changing the live release line.
- [ ] Replace mandatory Control Center authentication/event dependencies with the shared local Twitch adapter.
- [ ] Preserve existing spawn logic, settings, streamer validation and gameplay behaviour where possible.
- [ ] Explicitly separate optional Control Center features from standalone core behaviour.
- [ ] Test with a fresh install and Twitch account that has no Control Center membership.
- [ ] Compare standalone behaviour with the current production mod using a regression checklist.
- [ ] Publish a private/test release first.
- **Exit criteria:** standalone R.E.P.O. passes clean-install, Twitch, gameplay, reconnect and no-Control-Center tests.

### Phase 5 — PEAK migration
- [ ] Audit PEAK-specific dependencies and current source repository.
- [ ] Reuse the .NET client and event contract.
- [ ] Preserve existing item/event mechanics and configuration.
- [ ] Test direct Twitch connection and standalone operation.
- [ ] Publish a test release and complete regression checks.
- **Exit criteria:** PEAK passes the standalone acceptance checklist.

### Phase 6 — Minecraft migration
- [ ] Audit Fabric mod, Spectrum Base Mod, Control Center pairing, membership validation and EventSub dependencies.
- [ ] Define standalone Java authentication and token storage.
- [ ] Replace mandatory dashboard pairing with local Twitch connection.
- [ ] Preserve spawn pool, variants, custom naming, permissions/settings and server behaviour where possible.
- [ ] Decide and document server-side versus client-side responsibilities for multiplayer.
- [ ] Test on a clean Fabric server and client with no Control Center membership.
- [ ] Ensure only permitted/authorised users can operate the mod according to the new standalone policy.
- **Exit criteria:** Minecraft standalone works on a fresh supported server/client setup without Control Center.

### Phase 7 — Stardew Valley migration
- [ ] Audit SMAPI architecture, host/farmhand behaviour, multiplayer synchronisation and gateway dependencies.
- [ ] Identify which Twitch connection belongs to the host and how farmhands receive game actions.
- [ ] Preserve existing chat-spawn, reward, charity and host controls where feasible; classify hosted-only features.
- [ ] Use the shared .NET client if compatible with the mod's runtime and lifecycle.
- [ ] Test single-player, host, farmhand, reconnect and host migration scenarios as applicable.
- **Exit criteria:** standalone Stardew behaviour is documented and passes its multiplayer-specific acceptance tests.

### Phase 8 — Mod Hub website and release service
- [ ] Choose frontend framework and deployment target.
- [ ] Implement Twitch website sign-in and secure web sessions.
- [ ] Build game catalogue, mod detail pages, compatibility, dependencies, screenshots and changelogs.
- [ ] Define release manifest schema and validation.
- [ ] Store versioned packages in object storage (candidate: Cloudflare R2).
- [ ] Implement download endpoints, cache policy, integrity hashes and release metadata.
- [ ] Add maintainer-only release publishing workflow.
- [ ] Add privacy policy, terms, support and security contact information as appropriate.
- **Exit criteria:** a user can sign in, browse a published test mod and download a verified package.

### Phase 9 — Optional Windows installer
- [ ] Choose installer technology after package formats and game installation methods are understood.
- [ ] Define a manifest-driven package format.
- [ ] Implement game discovery with user confirmation; never silently modify arbitrary folders.
- [ ] Implement dependency checks and installation handlers per game.
- [ ] Support install, update, repair and uninstall.
- [ ] Preserve user configuration and backups during updates.
- [ ] Verify package hashes and publisher authenticity.
- [ ] Test permissions, non-default library locations, multiple installations and failure recovery.
- [ ] Keep direct ZIP/manual installation supported.
- **Exit criteria:** installer can safely install, update, repair and remove at least the first supported mod on clean Windows test machines.

### Phase 10 — Public beta and launch
- [ ] Publish clear compatibility matrix and known limitations.
- [ ] Recruit a small group of external streamers.
- [ ] Collect crash reports only with transparent consent and minimal data.
- [ ] Validate support and update workflows.
- [ ] Run security review of OAuth, tokens, API endpoints, package publishing and installer.
- [ ] Publish stable release and maintenance policy.
- **Exit criteria:** beta feedback is resolved or documented, release integrity is verified, and support/rollback processes exist.

## 5. Suggested priority

1. Audit all projects.
2. Prove local Twitch authentication and event delivery.
3. Migrate R.E.P.O. as the first .NET game.
4. Build a thin Mod Hub that can distribute that test package.
5. Migrate PEAK.
6. Build the installer once package metadata stabilises.
7. Migrate Minecraft.
8. Migrate Stardew Valley.

This is a proposed order, not a commitment to begin implementation before the audit confirms feasibility. The installer can be developed in parallel after the package contract is agreed.

## 6. Cross-cutting work

- Twitch developer application configuration and compliance.
- Privacy, retention and token revocation.
- Rate limits, reconnect backoff and duplicate-event handling.
- Logging that avoids credentials and sensitive payloads.
- Release signing/integrity and rollback.
- Game-version compatibility matrix.
- Documentation and support.
- Automated builds and tests for every supported runtime.

## 7. Standalone acceptance checklist

A mod is standalone-ready only when all applicable checks pass:

- [ ] A new user can obtain the package from the Mod Hub or direct release.
- [ ] Installation works on a clean supported game setup.
- [ ] No Control Center account, membership, guest record or pairing code is required.
- [ ] Twitch authentication starts from the local mod and completes securely.
- [ ] The correct broadcaster account is identified and shown to the user.
- [ ] Only required Twitch scopes are requested.
- [ ] Supported chat/events are received and parsed correctly.
- [ ] Reconnect, expired token, revoked access and Twitch outage cases are handled.
- [ ] Duplicate events do not cause duplicate game actions.
- [ ] Existing core gameplay behaviour is preserved or documented.
- [ ] Configuration survives restart and update.
- [ ] Logs are useful and do not expose tokens.
- [ ] Optional hosted features are clearly distinguished from core standalone features.
- [ ] A clean test with no Control Center access succeeds.

## 8. Release and migration policy

- Existing production repositories remain unchanged while standalone work is developed.
- Standalone code should live in this repository or clearly named standalone repositories/branches/packages.
- Do not overwrite existing release assets or repoint existing download links.
- Keep standalone versioning and compatibility metadata independent until a deliberate consolidation decision is made.
- Any later shared-code extraction from production projects must be reviewed for regression risk and explicitly approved.


## 9. Baseline source preservation (required before migration)

Before modifying or porting any game mod, import a complete, unmodified snapshot of its current source into this repository under `mods/<game>/legacy/`. Record the exact upstream commit SHA, source repository, import date and any exclusions in `mods/BASELINES.md`.

The new independent implementation belongs in the sibling `mods/<game>/standalone/` directory. Do not develop directly in `legacy/`.

- [ ] Import complete R.E.P.O. source snapshot into `mods/repo/legacy/`.
- [ ] Import complete PEAK source snapshot into `mods/peak/legacy/`.
- [ ] Import complete Stardew Valley source snapshot into `mods/stardew/legacy/`.
- [ ] Import complete Minecraft source snapshot into `mods/minecraft/legacy/`.
- [ ] Verify each snapshot against its recorded upstream commit (tracked file list and content).
- [ ] Add a short README to each legacy directory explaining its provenance and frozen status.
- [ ] Create the corresponding standalone directories and project scaffolds only when each migration begins.

**Important:** a README or placeholder folder is not a completed source snapshot. Mark a baseline imported only after the tracked source files have been copied and verified. Avoid copying build outputs, game binaries, secrets, local credentials, or generated files unless there is a documented reason and redistribution rights have been checked.

**Updated sequencing:** baseline import is a gate between Phase 1 audit and any game migration. The audit can inspect upstream repositories, but the standalone implementation should not begin until the relevant legacy snapshot is present and verified.
