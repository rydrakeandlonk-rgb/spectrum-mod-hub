using StardewStreamSummons.Triggers;

namespace StardewStreamSummons.Configuration;

internal sealed class ModConfig
{
    public int ConfigVersion { get; set; } = 1;

    // OAuth tokens are managed by the Twitch component; never store a client secret here.
    public string TwitchAccessToken { get; set; } = "";
    public string TwitchRefreshToken { get; set; } = "";
    public string TwitchUserId { get; set; } = "";
    public string TwitchLogin { get; set; } = "";

    public TriggerRule ChatMessages { get; set; } = new()
    {
        Enabled = false, SpawnCount = 1, ChanceDenominator = 100
    };
    public TriggerRule ChatCommands { get; set; } = new()
    {
        Enabled = false, SpawnCount = 1, ChanceDenominator = 1,
        CooldownSeconds = 2, PerUserCooldownSeconds = 10, CommandText = "!monster"
    };
    public TriggerRule Bits { get; set; } = new()
    {
        Enabled = false, SpawnCount = 5, ChanceDenominator = 1, CooldownSeconds = 2
    };
    public TriggerRule ChannelPoints { get; set; } = new()
    {
        Enabled = false, SpawnCount = 1, ChanceDenominator = 1, CooldownSeconds = 2
    };

    public void Normalize()
    {
        this.ConfigVersion = 1;
        this.ChatMessages ??= new TriggerRule();
        this.ChatCommands ??= new TriggerRule();
        this.Bits ??= new TriggerRule();
        this.ChannelPoints ??= new TriggerRule();
        foreach (TriggerRule rule in this.GetRules())
            rule.Normalize();
        this.ChatCommands.CommandText = string.IsNullOrWhiteSpace(this.ChatCommands.CommandText)
            ? "!monster" : this.ChatCommands.CommandText.Trim();
    }

    public IEnumerable<TriggerRule> GetRules()
    {
        yield return this.ChatMessages;
        yield return this.ChatCommands;
        yield return this.Bits;
        yield return this.ChannelPoints;
    }
}