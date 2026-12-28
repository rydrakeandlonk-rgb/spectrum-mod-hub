# R.E.P.O. — legacy baseline

<badge-placeholder>

This is the frozen legacy source snapshot for the existing production mod.

- **Upstream repository:** https://github.com/rydrakeandlonk-rgb/spectrum-REPO-mod
- **Pinned source commit:** [`cca1c56ee6aadd9ca8743d9af102e878bb278a56`](https://github.com/rydrakeandlonk-rgb/spectrum-REPO-mod/commit/cca1c56ee6aadd9ca8743d9af102e878bb278a56)
- **Imported:** 2026-12-28
- **Preserved upstream project files:** source, project/build configuration, workflows and documentation as listed in the pinned commit.
- **Intentional exclusions:** The upstream `Uploads/` directory (game installation dumps, decompiled game code, managed game assemblies and bundled archives), plus root game binaries, archives and image assets.
- **Original upstream README:** [UPSTREAM-README.md](UPSTREAM-README.md)
- **Import verification:** tracked source files included in the snapshot were checked against the upstream Git blob SHA at the pinned commit; no mismatches or missing files were found.

Do not develop in this directory. It exists as a historical baseline for comparison and regression checks. All new work for this game belongs in the sibling `standalone/` directory. The standalone project must not depend on this legacy directory at runtime or build time.
