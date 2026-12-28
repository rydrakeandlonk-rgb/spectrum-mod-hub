# Stardew Stream Summons

Standalone Twitch-connected monster summoning for Stardew Valley.

This is the new product workspace. It is separate from the preserved `../legacy/` snapshot and the imported `../standalone/` reference project.

## Current status

Early development. An independent SMAPI project, local trigger configuration, and provider-neutral trigger rules engine are scaffolded. Twitch connectivity and Stardew monster spawning are not connected yet.

## Documentation

- [Design document](docs/DESIGN.md)
- [Step-by-step implementation guide](docs/IMPLEMENTATION_GUIDE.md)

## Build

Requires the .NET SDK and a compatible Stardew Valley/SMAPI development environment.

```sh
dotnet build StardewStreamSummons.csproj
```

The build has not yet been verified in this workspace.
