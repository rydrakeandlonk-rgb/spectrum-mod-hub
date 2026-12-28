# Legacy baseline provenance

This file pins the upstream revisions that must be preserved under each game's `legacy/` directory.

**Import status is deliberately explicit:** a pinned source revision is not considered imported until all intended tracked source files have been copied and verified. The current entries below are source references only; the complete snapshots have not yet been imported.

| Game | Upstream repository | Pinned commit | Upstream commit date | Import status |
|---|---|---|---|---|
| R.E.P.O. | https://github.com/rydrakeandlonk-rgb/spectrum-REPO-mod | `cca1c56ee6aadd9ca8743d9af102e878bb278a56` | 2026-12-08 | Pending |
| PEAK | https://github.com/rydrakeandlonk-rgb/spectrum-PEAK-mod | `466e59cdb99ac33cb83ade6543ef55fa882b5019` | 2026-11-30 | Pending |
| Stardew Valley | https://github.com/rydrakeandlonk-rgb/spectrum-stardew-mod | `3acf43fc23a738af3f424864b355dc08abc8b21d` | 2026-11-22 | Pending |
| Minecraft | https://github.com/rydrakeandlonk-rgb/Chat-Summons-Minecraft | `647924a8d499b0ffbc7d5f6ce2d75ab5e0736813` | 2026-12-17 | Pending |

## Snapshot rules

- Import from the exact commit SHA above, not the moving default branch.
- Preserve source, project/build files, documentation, manifests and relevant workflows.
- Exclude secrets, local machine state, caches and generated build output.
- Review third-party game assemblies, decompiled game code, SDKs and redistributable binaries individually. Do not copy them blindly; some may be copyrighted, large, unnecessary or unsuitable for redistribution.
- Record every intentional exclusion with its path and reason.
- Verify the imported tracked-file list and file contents against the pinned upstream revision.
- Add the upstream URL, SHA, import date and exclusions to the game's `legacy/README.md`.
- Keep legacy snapshots frozen. All edits and refactors belong in `standalone/`.

## Directory map

- `mods/repo/legacy/` and `mods/repo/standalone/`
- `mods/peak/legacy/` and `mods/peak/standalone/`
- `mods/stardew/legacy/` and `mods/stardew/standalone/`
- `mods/minecraft/legacy/` and `mods/minecraft/standalone/`

## Import checklist

- [ ] R.E.P.O. snapshot copied and verified.
- [ ] PEAK snapshot copied and verified.
- [ ] Stardew Valley snapshot copied and verified.
- [ ] Minecraft snapshot copied and verified.
