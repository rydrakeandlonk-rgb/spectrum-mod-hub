using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Monsters;

namespace StardewStreamSummons.Gameplay;

/// <summary>
/// Game-thread adapter between provider-neutral spawn requests and Stardew's
/// progression-aware monster catalogue.
/// </summary>
internal sealed class MonsterSpawner
{
    private static readonly Point[] NearbyTileOffsets =
    {
        new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
        new(1, 1), new(-1, 1), new(1, -1), new(-1, -1),
        new(2, 0), new(-2, 0), new(0, 2), new(0, -2)
    };

    private const int MaximumMonstersPerRequest = 50;
    private readonly IMonitor monitor;

    public MonsterSpawner(IMonitor monitor) => this.monitor = monitor;

    public bool TrySpawn(SpawnRequest request, out int spawnedCount, out string detail)
    {
        spawnedCount = 0;
        detail = "Spawn request could not be completed.";

        if (!Context.IsWorldReady || !Context.IsMainPlayer || Game1.player?.currentLocation is null)
        {
            detail = "The host world is not ready.";
            return false;
        }

        if (Game1.eventUp)
        {
            detail = "A game event is currently active.";
            return false;
        }

        Farmer farmer = Game1.player;
        GameLocation location = farmer.currentLocation;
        int requested = Math.Clamp(request.Count, 1, MaximumMonstersPerRequest);
        string difficulty = string.IsNullOrWhiteSpace(request.Difficulty) ? "normal" : request.Difficulty.Trim();

        List<Vector2> tiles = GetCandidateTiles(location, farmer.Tile);
        if (tiles.Count == 0)
        {
            detail = "No safe spawn tiles are available on the current map.";
            return false;
        }

        foreach (Vector2 tile in tiles)
        {
            if (spawnedCount >= requested)
                break;
            if (!location.CanSpawnCharacterHere(tile))
                continue;

            string monsterId;
            if (string.IsNullOrWhiteSpace(request.MonsterId))
            {
                try
                {
                    monsterId = MonsterCatalog.GetRandomType(difficulty, useTestProgression: false);
                }
                catch (InvalidOperationException ex)
                {
                    detail = ex.Message;
                    break;
                }
            }
            else if (!MonsterCatalog.TryGetCanonicalType(request.MonsterId, out monsterId, useTestProgression: false))
            {
                detail = $"'{request.MonsterId}' is not available in this save's unlocked monster pools.";
                break;
            }

            if (!MonsterCatalog.TryCreateMonster(
                    monsterId, tile * 64f, out Monster? monster, out string error,
                    useTestProgression: false) || monster is null)
            {
                this.monitor.Log($"Monster creation failed for {monsterId}: {error}", LogLevel.Warn);
                continue;
            }

            int before = location.characters.Count;
            location.characters.Add(monster);
            if (location.characters.Count > before)
                spawnedCount++;
        }

        detail = spawnedCount == requested
            ? $"Spawned {spawnedCount} monster(s) in {location.Name}."
            : $"Spawned {spawnedCount} of {requested} requested monster(s) in {location.Name}.";
        this.monitor.Log(detail, spawnedCount > 0 ? LogLevel.Info : LogLevel.Warn);
        return spawnedCount > 0;
    }

    private static List<Vector2> GetCandidateTiles(GameLocation location, Vector2 playerTile)
    {
        var nearby = new List<Vector2>();
        foreach (Point offset in NearbyTileOffsets)
        {
            var tile = new Vector2(playerTile.X + offset.X, playerTile.Y + offset.Y);
            if (location.CanSpawnCharacterHere(tile))
                nearby.Add(tile);
        }

        int width = location.map?.Layers?.Count > 0 ? location.map.Layers[0].LayerWidth : 0;
        int height = location.map?.Layers?.Count > 0 ? location.map.Layers[0].LayerHeight : 0;
        var fallback = new List<Vector2>();
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            var tile = new Vector2(x, y);
            if (!nearby.Contains(tile) && location.CanSpawnCharacterHere(tile))
                fallback.Add(tile);
        }

        for (int i = fallback.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (fallback[i], fallback[j]) = (fallback[j], fallback[i]);
        }

        nearby.AddRange(fallback);
        return nearby;
    }
}
