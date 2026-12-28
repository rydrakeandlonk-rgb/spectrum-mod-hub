# R.E.P.O. — legacy baseline

This is the frozen legacy source snapshot for the existing production mod.

- **Upstream repository:** https://github.com/rydrakeandlonk-rgb/spectrum-REPO-mod
- **Pinned source commit:** [`cca1c56ee6aadd9ca8743d9af102e878bb278a56`](https://github.com/rydrakeandlonk-rgb/spectrum-REPO-mod/commit/cca1c56ee6aadd9ca8743d9af102e878bb278a56)
- **Imported:** 2026-12-28
- **Snapshot:** tracked source, project/build configuration, workflows and documentation from the pinned revision.
- **Intentional exclusions:** 363 tracked files under upstream `Uploads/` (game-install dumps, decompiled game code, managed assemblies and bundled archives), four root binary/archive artifacts, and `icon.png`.
- **Original upstream README:** [UPSTREAM-README.md](UPSTREAM-README.md)
- **Import verification:** every included upstream source/project/documentation file was compared by Git blob SHA at the pinned commit. No mismatches or missing files were found.

Do not develop in this directory. It is retained as a historical baseline for comparison and regression checks. All new work for this game belongs in the sibling `standalone/` directory. The standalone project must not depend on this legacy directory at runtime or build time.
