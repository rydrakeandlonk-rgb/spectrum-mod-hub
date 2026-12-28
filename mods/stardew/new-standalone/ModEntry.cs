using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewStreamSummons.Configuration;
using StardewStreamSummons.Gameplay;

namespace StardewStreamSummons;

internal sealed class ModEntry : Mod
{
    private ModConfig config = new();
    private MonsterSpawner? monsterSpawner;

    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();
        this.config.Normalize();
        helper.WriteConfig(this.config);

        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        helper.Events.GameLoop.ReturnedToTitle += this.OnReturnedToTitle;

        helper.ConsoleCommands.Add("sss_spawn_random", "Spawn one progression-eligible random monster. Usage: sss_spawn_random [easy|normal|hard]", this.OnSpawnRandom);
        helper.ConsoleCommands.Add("sss_spawn", "Spawn a named progression-eligible monster. Usage: sss_spawn <monster name or ID>", this.OnSpawnNamed);
        helper.ConsoleCommands.Add("sss_spawn_horde", "Spawn a group of progression-eligible random monsters. Usage: sss_spawn_horde [count]", this.OnSpawnHorde);
        helper.ConsoleCommands.Add("sss_catalog_test", "Validate every supported monster constructor without adding monsters to the world.", this.OnCatalogTest);
        helper.ConsoleCommands.Add("sss_pool_status", "Show the active save's unlocked monster pools and catalogue validation status.", this.OnPoolStatus);

        this.Monitor.Log("Stardew Stream Summons loaded. Twitch connection is not configured yet.", LogLevel.Info);
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        // The in-game configuration UI will be registered in the UI phase.
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        this.monsterSpawner = Context.IsMainPlayer ? new MonsterSpawner(this.Monitor) : null;
        if (Context.IsMainPlayer)
            this.Monitor.Log("Monster spawning is ready. Use sss_spawn_random to run a local test.", LogLevel.Info);
    }

    private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
    {
        this.monsterSpawner = null;
        MonsterProgressionSnapshot.ClearTestOverride();
    }

    private void OnSpawnRandom(string command, string[] args)
    {
        string difficulty = args.Length == 0 ? "normal" : args[0].Trim().ToLowerInvariant();
        if (args.Length > 1 || difficulty is not ("easy" or "normal" or "hard"))
        {
            this.Monitor.Log("Usage: sss_spawn_random [easy|normal|hard]", LogLevel.Warn);
            return;
        }

        this.ExecuteLocalSpawn(new SpawnRequest(Difficulty: difficulty));
    }

    private void OnSpawnNamed(string command, string[] args)
    {
        if (args.Length == 0)
        {
            this.Monitor.Log("Usage: sss_spawn <monster name or ID>", LogLevel.Warn);
            return;
        }

        this.ExecuteLocalSpawn(new SpawnRequest(MonsterId: string.Join(" ", args)));
    }

    private void OnSpawnHorde(string command, string[] args)
    {
        int count = 10;
        if (args.Length > 1 || (args.Length == 1 && !int.TryParse(args[0], out count)))
        {
            this.Monitor.Log("Usage: sss_spawn_horde [count]", LogLevel.Warn);
            return;
        }

        this.ExecuteLocalSpawn(new SpawnRequest(Count: Math.Clamp(count, 1, 50)));
    }

    private void OnCatalogTest(string command, string[] args)
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer || Game1.player is null)
        {
            this.Monitor.Log("Load a save as the host before running the monster catalogue test.", LogLevel.Warn);
            return;
        }

        int passed = 0;
        int failed = 0;
        foreach (string displayName in MonsterCatalog.GetAllTestableTypes())
        {
            string error = "";
            bool created = MonsterCatalog.TryGetCanonicalType(displayName, out string id, ignoreProgression: true) &&
                MonsterCatalog.TryCreateMonster(id, Game1.player.Position, out _, out error, ignoreProgression: true);
            if (!created)
            {
                failed++;
                this.Monitor.Log($"CATALOG TEST FAILED | {displayName} | {error}", LogLevel.Error);
                continue;
            }

            passed++;
        }

        this.Monitor.Log($"Monster catalogue test complete: {passed} passed, {failed} failed, {passed + failed} checked. No monsters were added to the world.", failed == 0 ? LogLevel.Info : LogLevel.Error);
    }

    private void OnPoolStatus(string command, string[] args)
    {
        if (!Context.IsWorldReady || Game1.player is null)
        {
            this.Monitor.Log("Load a save before checking monster pool progression.", LogLevel.Warn);
            return;
        }

        MonsterProgressionSnapshot progression = MonsterProgressionSnapshot.Read(Game1.player, useTestOverride: false);
        IReadOnlyList<MonsterPool> pools = MonsterLocationPools.GetUnlockedPools(progression);
        IReadOnlyList<string> eligible = MonsterCatalog.GetEligibleTypes();
        IReadOnlyList<string> issues = MonsterCatalog.GetCatalogValidationIssues();
        this.Monitor.Log($"Progression: {progression.ProgressionStageName} | Combat {progression.CombatLevel}/10 | Area {progression.CurrentAreaName}", LogLevel.Info);
        this.Monitor.Log($"Unlocked pools: {string.Join(", ", pools)}", LogLevel.Info);
        this.Monitor.Log($"Eligible monster variants: {eligible.Count}/{MonsterCatalog.AllTypes.Count}", LogLevel.Info);
        this.Monitor.Log(issues.Count == 0 ? "Monster catalogue and pool validation passed." : $"Catalogue issues ({issues.Count}): {string.Join(" | ", issues)}", issues.Count == 0 ? LogLevel.Info : LogLevel.Warn);
    }

    private void ExecuteLocalSpawn(SpawnRequest request)
    {
        if (this.monsterSpawner is null)
        {
            this.Monitor.Log("Load a save as the host before testing monster spawns.", LogLevel.Warn);
            return;
        }

        bool success = this.monsterSpawner.TrySpawn(request, out int spawned, out string detail);
        this.Monitor.Log($"{(success ? "SPAWN TEST" : "SPAWN TEST FAILED")} | {spawned}/{Math.Clamp(request.Count, 1, 50)} | {detail}", success ? LogLevel.Info : LogLevel.Warn);
    }
}
