# Legacy baseline provenance

The four existing production mod projects have been brought into this repository as frozen snapshots under their respective `legacy/` directories. The snapshots preserve the mod-owned source, project/build files, documentation, manifests, workflows, tests and relevant assets.

**Verification:** each included source/project/documentation file was fetched from its pinned upstream commit and its Git blob SHA was compared with the imported file in this repository. All included files matched; no missing files or blob mismatches were found.

| Game | Upstream repository | Pinned commit | Upstream tracked files | Included | Excluded | Import status |
|---|---|---|---:|---:|---:|---|
| R.E.P.O. | https://github.com/rydrakeandlonk-rgb/spectrum-REPO-mod | `cca1c56ee6aadd9ca8743d9af102e878bb278a56` | 403 | 35 | 368 | Imported and hash-verified |
| PEAK | https://github.com/rydrakeandlonk-rgb/spectrum-PEAK-mod | `466e59cdb99ac33cb83ade6543ef55fa882b5019` | 1,341 | 30 | 1,311 | Imported and hash-verified |
| Stardew Valley | https://github.com/rydrakeandlonk-rgb/spectrum-stardew-mod | `3acf43fc23a738af3f424864b355dc08abc8b21d` | 44 | 44 | 0 | Imported and hash-verified |
| Minecraft | https://github.com/rydrakeandlonk-rgb/Chat-Summons-Minecraft | `647924a8d499b0ffbc7d5f6ce2d75ab5e0736813` | 12 | 12 | 0 | Imported and hash-verified |

## Snapshot rules and exclusions

- Every snapshot was imported from the exact commit SHA above, not from a moving branch.
- Mod-owned source, project/build files, documentation, manifests, workflows, tests and relevant assets/configuration were preserved.
- R.E.P.O.: excluded the 363 tracked files under upstream `Uploads/` (game-install dumps, decompiled game code and managed assemblies), plus four root binary/archive artifacts and `icon.png`.
- PEAK: excluded the 1,311 tracked files under upstream `Uploads/` (game-install data and decompiled/managed game assemblies).
- Stardew Valley and Minecraft: all 44 and 12 tracked files respectively were included.
- These exclusions are game-install/decompiler material rather than the mod projects themselves. No credentials or local machine state were intentionally copied.
- Each `legacy/README.md` records its source, pinned commit, import date, exclusions and verification; the original upstream README is retained as `UPSTREAM-README.md`.
- Keep legacy snapshots frozen. All edits, refactors and new development belong in `standalone/`.

## Directory map

- `mods/repo/legacy/` and `mods/repo/standalone/`
- `mods/peak/legacy/` and `mods/peak/standalone/`
- `mods/stardew/legacy/` and `mods/stardew/standalone/`
- `mods/minecraft/legacy/` and `mods/minecraft/standalone/`

## Import checklist

- [x] R.E.P.O. snapshot copied and Git-blob-verified.
- [x] PEAK snapshot copied and Git-blob-verified.
- [x] Stardew Valley snapshot copied and Git-blob-verified.
- [x] Minecraft snapshot copied and Git-blob-verified.


## Standalone working copies

The project files from each pinned baseline have also been copied into the corresponding `standalone/` folder, preserving their original internal paths. These are the working copies for the next migration stage; they are not yet confirmed standalone builds and have not all been adapted or tested.

| Game | Files copied into standalone | Status |
|---|---:|---|
| R.E.P.O. | 35 original project files, plus the existing standalone shell files | Source copied; adaptation and build validation pending |
| PEAK | 30 | Source copied; adaptation and build validation pending |
| Stardew Valley | 44 | Source copied; adaptation and build validation pending |
| Minecraft | 12 | Source copied; adaptation and build validation pending |

The `legacy/` directories remain the frozen reference snapshots. Future edits belong in `standalone/`.
