namespace StardewStreamSummons.Gameplay;

/// <summary>A game-provider-neutral request to spawn one or more monsters.</summary>
internal sealed record SpawnRequest(
    int Count = 1,
    string Difficulty = "normal",
    string? MonsterId = null);
