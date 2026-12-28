namespace StardewStreamSummons.Triggers;

/// <summary>Evaluates local rules without depending on Twitch transport or Stardew game APIs.</summary>
internal sealed class TriggerRuleEngine
{
    private readonly Random random;
    private readonly Dictionary<TriggerKind, DateTimeOffset> lastAcceptedByTrigger = new();
    private readonly Dictionary<(TriggerKind Kind, string UserId), DateTimeOffset> lastAcceptedByUser = new();

    public TriggerRuleEngine(Random? random = null) => this.random = random ?? Random.Shared;

    public bool TryEvaluate(TriggerKind kind, string viewerId, TriggerRule rule, DateTimeOffset now, out int spawnCount)
    {
        spawnCount = 0;
        rule.Normalize();
        if (!rule.Enabled)
            return false;

        if (this.lastAcceptedByTrigger.TryGetValue(kind, out DateTimeOffset lastChannelEvent) &&
            now - lastChannelEvent < TimeSpan.FromSeconds(rule.CooldownSeconds))
            return false;

        string userId = viewerId?.Trim() ?? "";
        if (rule.PerUserCooldownSeconds > 0 && userId.Length > 0 &&
            this.lastAcceptedByUser.TryGetValue((kind, userId), out DateTimeOffset lastViewerEvent) &&
            now - lastViewerEvent < TimeSpan.FromSeconds(rule.PerUserCooldownSeconds))
            return false;

        if (rule.ChanceDenominator > 1 && this.random.Next(rule.ChanceDenominator) != 0)
            return false;

        this.lastAcceptedByTrigger[kind] = now;
        if (userId.Length > 0)
            this.lastAcceptedByUser[(kind, userId)] = now;
        spawnCount = rule.SpawnCount;
        return true;
    }

    public void Reset()
    {
        this.lastAcceptedByTrigger.Clear();
        this.lastAcceptedByUser.Clear();
    }
}