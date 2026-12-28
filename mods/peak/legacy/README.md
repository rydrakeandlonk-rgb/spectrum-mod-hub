# PEAK — legacy baseline

<badge-placeholder>

This is the frozen legacy source snapshot for the existing production mod.

- **Upstream repository:** https://github.com/rydrakeandlonk-rgb/spectrum-PEAK-mod
- **Pinned source commit:** [`466e59cdb99ac33cb83ade6543ef55fa882b5019`](https://github.com/rydrakeandlonk-rgb/spectrum-PEAK-mod/commit/466e59cdb99ac33cb83ade6543ef55fa882b5019)
- **Imported:** 2026-12-28
- **Preserved upstream project files:** source, project/build configuration, workflows and documentation as listed in the pinned commit.
- **Intentional exclusions:** The upstream `Uploads/` directory (game-install data and managed game assemblies) and binary build/dependency artifacts.
- **Original upstream README:** [UPSTREAM-README.md](UPSTREAM-README.md)
- **Import verification:** tracked source files included in the snapshot were checked against the upstream Git blob SHA at the pinned commit; no mismatches or missing files were found.

Do not develop in this directory. It exists as a historical baseline for comparison and regression checks. All new work for this game belongs in the sibling `standalone/` directory. The standalone project must not depend on this legacy directory at runtime or build time.
