# Spectrum Mod Hub

An independent home for discovering, downloading, installing, and updating Spectrum game mods.

## Project status

**Planning and architecture phase.** This repository is the standalone distribution and integration project. It does not replace or modify the existing Spectrum Control Center, Event Hub, or production game-mod repositories.

## The goal

Allow a streamer to:

1. Visit the Mod Hub and sign in with Twitch.
2. Browse Spectrum mods by game.
3. Download a mod directly, or use an optional Windows installer.
4. Install the mod and its required dependencies.
5. Connect their Twitch account from the locally running mod.
6. Use the mod's supported core features without creating a Spectrum Control Center account.

Control Center connectivity may remain available as an optional advanced integration where it provides additional features.

## Non-negotiable project principles

- **Existing systems remain untouched.** Current Control Center users and current production mod behaviour must continue working.
- **Standalone means genuinely standalone.** Basic supported mod functionality must not require Control Center membership, its authentication flow, or Event Hub relaying.
- **One codebase per mod where practical.** Avoid maintaining separate standalone and Control Center gameplay implementations. Prefer a shared event contract and optional adapters.
- **Keep game-specific code game-specific.** Twitch connectivity and event normalisation should be reusable; gameplay actions remain in each game's mod.
- **Security first.** Never ship Twitch client secrets, signing secrets, or server credentials in a website bundle, installer, or game mod.
- **Ship in small, verifiable stages.** Audit first, prove the pattern with one game, then migrate the others.
- **Direct downloads remain supported.** The installer is an additional convenience, not a mandatory route.

## Current ecosystem

The following existing projects are expected migration sources. Confirm exact repository URLs, current branches, release versions, dependencies, and code paths during the audit before implementation.

| Game | Existing project / technology | Migration notes |
|---|---|---|
| R.E.P.O. | `spectrum-REPO-mod`, BepInEx | Candidate first migration; preserve existing gameplay and configuration. |
| PEAK | Existing PEAK mod project, BepInEx | Reuse the .NET integration approach where compatible. Confirm repository name and current release during audit. |
| Stardew Valley | Existing Stardew mod, SMAPI | Audit host/farmhand behaviour and charity/event integrations carefully. |
| Minecraft | `Chat-Summons-Minecraft`, Fabric | Java implementation; audit Spectrum Base Mod, pairing, membership and EventSub dependencies. |

The original repositories are the source of truth for current production behaviour until a standalone migration is explicitly approved.

## Documentation

- [Project plan and milestones](docs/PROJECT_PLAN.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Game migration strategy](docs/MIGRATION.md)
- [Security model](docs/SECURITY.md)
- [Architecture decisions and open questions](docs/DECISIONS.md)

## Scope boundaries

### In scope

- Standalone Mod Hub website and catalogue.
- Twitch sign-in for the website.
- Independent local Twitch authentication for supported mods.
- Shared Twitch event model and reusable client implementations.
- Versioned game-mod downloads and release metadata.
- Optional Windows installer, game detection, install/update/repair/uninstall.
- Documentation, compatibility information, changelogs and support guidance.
- Optional integration points for advanced Spectrum services.

### Out of scope for the initial release

- Replacing the existing Control Center.
- Rewriting or migrating the live production mods in place.
- Requiring users to join a Spectrum community or Control Center.
- Rebuilding every advanced Control Center feature as a standalone feature.
- A mandatory installer or launcher.
- Promising support for every game version before compatibility is tested.

## Definition of standalone

A release is not considered standalone-ready until a fresh user can install it on a clean supported setup, authenticate their own Twitch account, configure the mod, and use its documented core features with no Control Center account, membership record, pairing code, Event Hub connection, or hidden Spectrum service dependency.

Any exceptions must be clearly documented as optional or unsupported advanced functionality.

## Working approach

All migration work should happen in this repository and in explicitly designated standalone branches or new standalone repositories/packages. Do not change existing production branches or deployments as part of this project without a separate, explicit approval.


## Repository layout

Game source is organised under `mods/<game>/`:

```text
mods/
  repo/
    legacy/       # Frozen copy of the current Control Center-integrated source
    standalone/   # New independent implementation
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

The `legacy` directories are reference snapshots, not active development targets. The `standalone` directories are where independent migration work happens. See [baseline provenance](mods/BASELINES.md) for the pinned upstream revisions and import status.
