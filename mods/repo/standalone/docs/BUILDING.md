# Building the standalone R.E.P.O. mod

## Requirements

- .NET SDK capable of building `netstandard2.1` projects.
- BepInEx 5 package restore access.
- A local R.E.P.O. installation whose managed Unity assemblies match the game version being targeted.

## Configure local game references

The project does not include proprietary game assemblies in Git. Set the environment variable `REPO_GAME_MANAGED_DIR` to the game's managed assembly directory (the folder containing `UnityEngine.CoreModule.dll`).

Example PowerShell:

```powershell
$env:REPO_GAME_MANAGED_DIR = "D:\Games\R.E.P.O.\REPO_Data\Managed"
dotnet build .\SpectrumRepoStandalone.csproj
```

The path above is an example only; use the actual installation path on the build machine.

You can alternatively pass an MSBuild property:

```powershell
dotnet build .\SpectrumRepoStandalone.csproj -p:GameManagedDir="D:\Games\R.E.P.O.\REPO_Data\Managed"
```

The build fails early with a clear error if the required Unity assemblies are missing.

## Current status

The first project shell only references BepInEx and Unity UI/input assemblies. Game-specific R.E.P.O. and Photon references will be added when the gameplay layer is ported. No package or release workflow is configured yet.
