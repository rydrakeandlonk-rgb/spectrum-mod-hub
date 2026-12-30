# Stardew Stream Summons

Standalone Twitch-connected monster summoning for Stardew Valley.

This is the new product workspace. It is separate from the preserved `../legacy/` snapshot and the imported `../standalone/` reference project.

## Current status

Early development. An independent SMAPI project, local trigger configuration, provider-neutral trigger rules engine, and Stardew gameplay foundation are in place. Twitch connectivity and trigger-to-spawn integration are not implemented yet.

## Documentation

- [Design document](docs/DESIGN.md)
- [Step-by-step implementation guide](docs/IMPLEMENTATION_GUIDE.md)

## Build

GitHub Actions builds this project using the official SMAPI reference-assembly workflow. The hosted runner does not need a paid Stardew Valley installation: it downloads public reference assemblies for compile-time checks.

For local development, install Stardew Valley and SMAPI, then run:

```sh
dotnet build StardewStreamSummons.csproj
```

CI compilation against reference assemblies does not replace in-game testing against the target Stardew Valley and SMAPI versions.
