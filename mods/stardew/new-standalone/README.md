# Stardew Valley — Standalone Mod (New Build)

This directory is the clean development home for the new standalone Stardew Valley mod.

## Separation from reference projects

- `../legacy/` is the preserved upstream snapshot. Do not edit it.
- `../standalone/` is the imported working copy of the existing Spectrum Stardew mod. It is a reference source only for this new build; do not treat it as the new product or deploy it.
- This directory contains the new standalone implementation. New code, project files, configuration, tests, and packaging belong here.

## Product direction

The mod connects directly to the streamer's Twitch channel after local OAuth authorisation. Twitch chat messages, chat commands, Bits, and channel point redemptions are handled inside the mod. Trigger rules and game behaviour are configured locally in-game; no Spectrum account, membership, pairing service, or hosted event relay is required.

## Development principles

1. Keep Twitch transport separate from trigger rules.
2. Keep trigger rules separate from Stardew-specific monster spawning.
3. Reuse or adapt proven monster catalogue, progression, pool, and spawn mechanics from the reference project where appropriate; recreate components cleanly when that is safer.
4. Keep all game-state changes on the SMAPI/game thread.
5. Never connect development builds to production Spectrum services.
6. Do not modify either reference directory as part of new-build work.

The new project will be scaffolded and implemented here incrementally. No source files have been copied into this directory yet.
