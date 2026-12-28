# Game mod workspace

Each game has a frozen `legacy/` baseline and a separate `standalone/` development project. All four legacy source snapshots have been imported from pinned upstream commits and their included files verified against upstream Git blob hashes.

See [BASELINES.md](BASELINES.md) for provenance, import counts, exclusions and verification details.

## Work boundaries

- Keep each game in its own directory. Do not combine game-specific source projects.
- Treat `legacy/` as read-only reference material.
- Do all new development inside that game's `standalone/` directory.
- A standalone mod must not reference another game's project or depend on its legacy snapshot.
- Shared contracts/libraries may live in the repository's top-level shared area, but each game keeps its own runtime adapter and build.
