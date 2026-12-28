# Game mod workspace

Each game has its own folder and two separate work areas:

- `legacy/` — the original project snapshot, preserved as the reference baseline.
- `standalone/` — the independent implementation we will build and test.

The four existing projects are together here:

- [R.E.P.O.](repo/)
- [PEAK](peak/)
- [Minecraft](minecraft/)
- [Stardew Valley](stardew/)

See [BASELINES.md](BASELINES.md) for the upstream repositories, pinned source commits and import details.

## Current state

The original project files have been copied into all four `standalone/` folders, keeping their original internal layouts. This is a source consolidation step only: the standalone copies still need to be adapted, built and tested one game at a time.

## Work boundaries

- Keep each game in its own directory. Do not combine game-specific source projects.
- Treat `legacy/` as read-only.
- Do all new development inside that game's `standalone/` directory.
- A standalone mod must not reference another game's project or depend on its legacy snapshot.
- Shared contracts/libraries may live in the repository's top-level shared area, but each game keeps its own runtime adapter and build.
