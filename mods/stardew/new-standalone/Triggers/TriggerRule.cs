namespace StardewStreamSummons.Triggers;

internal sealed class TriggerRule
{
    public bool Enabled { get; set; }
    public int SpawnCount { get; set; } = 1;

    // 1 means guaranteed; 100 means a one-in-one-hundred chance.
    public int ChanceDenominator { get; set; } = 1;

    // Minimum seconds between accepted events from the whole channel.
    public int CooldownSeconds { get; set; }

    // Optional minimum seconds between accepted events from the same viewer.
    public int PerUserCooldownSeconds { get; set; }

    // Used only by the ChatCommand trigger.
    public string CommandText { get; set; } = "!monster";

    public void Normalize()
    {
        this.SpawnCount = Math.Clamp(this.SpawnCount, 1, 50);
        this.ChanceDenominator = Math.Clamp(this.ChanceDenominator, 1, 10000);
        this.CooldownSeconds = Math.Clamp(this.CooldownSeconds, 0, 3600);
        this.PerUserCooldownSeconds = Math.Clamp(this.PerUserCooldownSeconds, 0, 86400);
        this.CommandText = string.IsNullOrWhiteSpace(this.CommandText) ? "!monster" : this.CommandText.Trim();
    }
}