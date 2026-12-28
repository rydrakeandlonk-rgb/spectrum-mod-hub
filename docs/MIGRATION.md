# Game Migration Strategy

## 1. Purpose

Bring the existing Spectrum game mods into one repository, then work through them one at a time to create independent standalone versions. Existing production repositories and releases must remain unchanged throughout this work.

## 2. Repository layout and migration rules

- Each game has its own folder under `mods/`.
- The original repository is preserved in that game's `legacy/` folder as a read-only baseline.
- New development belongs in that game's `standalone/` folder.
- Do not combine game-specific source projects or runtime code.
- Preserve existing gameplay and features wherever possible.
- Standalone mods must not require Control Center membership, pairing codes or a mandatory hosted relay.
- Hosted Spectrum services may be supported as optional enhancements, never as a prerequisite for core standalone operation.
- Keep local credentials and game installation assemblies out of Git and out of distributed mod packages.
- Build and test each standalone mod before moving on to the next game.

## 3. Work sequence

1. **Repository consolidation:** keep the four existing projects together under `mods/repo`, `mods/peak`, `mods/minecraft` and `mods/stardew`. Preserve each original project in `legacy/`.
2. **R.E.P.O.:** move the existing implementation into its standalone project, then separate local Twitch connectivity from game logic and validate gameplay.
3. **PEAK:** repeat the same process using the shared contracts and runtime components where appropriate.
4. **Minecraft:** create a standalone Fabric implementation, preserving server-side authority and the existing spawn behaviour.
5. **Stardew Valley:** create a standalone SMAPI implementation, preserving host/farmhand responsibilities and multiplayer synchronisation.
6. **Shared platform:** once the game projects are in place, build out the website, catalogue, release metadata and optional installer around the standalone packages.

## 4. Per-game completion

A game is ready to move to the next stage when:

- Its standalone project contains the required gameplay implementation.
- It can build against locally supplied game dependencies.
- Core features work without Control Center membership or mandatory hosted services.
- Twitch connection and event handling are implemented and tested for that runtime.
- Existing multiplayer authority and game-thread requirements are respected.
- A clean-install test and feature-parity notes are recorded.
