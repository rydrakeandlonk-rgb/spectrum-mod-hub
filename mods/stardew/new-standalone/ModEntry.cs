using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewStreamSummons.Configuration;

namespace StardewStreamSummons;

internal sealed class ModEntry : Mod
{
    private ModConfig config = new();

    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();
        this.config.Normalize();
        helper.WriteConfig(this.config);
        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        helper.Events.GameLoop.ReturnedToTitle += this.OnReturnedToTitle;
        this.Monitor.Log("Stardew Stream Summons loaded. Twitch connection is not configured yet.", LogLevel.Info);
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        // The in-game configuration UI will be registered in the UI phase.
    }

    private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
    {
        // Twitch transport will be disconnected here when implemented.
    }
}