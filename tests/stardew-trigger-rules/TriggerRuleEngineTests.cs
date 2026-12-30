using StardewStreamSummons.Triggers;
using Xunit;

namespace StardewStreamSummons.TriggerRules.Tests;

public sealed class TriggerRuleEngineTests
{
    [Fact]
    public void GuaranteedRuleReturnsConfiguredSpawnCount()
    {
        var engine = new TriggerRuleEngine();
        var rule = new TriggerRule { Enabled = true, SpawnCount = 5, ChanceDenominator = 1 };
        bool accepted = engine.TryEvaluate(TriggerKind.Bits, "viewer-1", rule, DateTimeOffset.UnixEpoch, out int count);
        Assert.True(accepted);
        Assert.Equal(5, count);
    }

    [Fact]
    public void DisabledRuleNeverAcceptsEvent()
    {
        var engine = new TriggerRuleEngine();
        var rule = new TriggerRule { Enabled = false };
        bool accepted = engine.TryEvaluate(TriggerKind.ChatMessage, "viewer-1", rule, DateTimeOffset.UnixEpoch, out int count);
        Assert.False(accepted);
        Assert.Equal(0, count);
    }

    [Fact]
    public void FailedChanceDoesNotConsumeCooldown()
    {
        var engine = new TriggerRuleEngine(new SequenceRandom(1, 0));
        var rule = new TriggerRule { Enabled = true, ChanceDenominator = 2, CooldownSeconds = 30 };
        bool first = engine.TryEvaluate(TriggerKind.ChatMessage, "viewer-1", rule, DateTimeOffset.UnixEpoch, out _);
        bool second = engine.TryEvaluate(TriggerKind.ChatMessage, "viewer-1", rule, DateTimeOffset.UnixEpoch.AddSeconds(1), out _);
        Assert.False(first);
        Assert.True(second);
    }

    [Fact]
    public void ChannelCooldownAppliesAcrossViewersForSameTrigger()
    {
        var engine = new TriggerRuleEngine();
        var rule = new TriggerRule { Enabled = true, CooldownSeconds = 10 };
        DateTimeOffset now = DateTimeOffset.UnixEpoch;
        Assert.True(engine.TryEvaluate(TriggerKind.ChatCommand, "viewer-1", rule, now, out _));
        Assert.False(engine.TryEvaluate(TriggerKind.ChatCommand, "viewer-2", rule, now.AddSeconds(5), out _));
    }

    [Fact]
    public void PerViewerCooldownDoesNotBlockAnotherViewer()
    {
        var engine = new TriggerRuleEngine();
        var rule = new TriggerRule { Enabled = true, PerUserCooldownSeconds = 10 };
        DateTimeOffset now = DateTimeOffset.UnixEpoch;
        Assert.True(engine.TryEvaluate(TriggerKind.ChatCommand, "viewer-1", rule, now, out _));
        Assert.False(engine.TryEvaluate(TriggerKind.ChatCommand, "viewer-1", rule, now.AddSeconds(5), out _));
        Assert.True(engine.TryEvaluate(TriggerKind.ChatCommand, "viewer-2", rule, now.AddSeconds(5), out _));
    }

    [Fact]
    public void TriggerKindsHaveIndependentChannelCooldowns()
    {
        var engine = new TriggerRuleEngine();
        var rule = new TriggerRule { Enabled = true, CooldownSeconds = 60 };
        DateTimeOffset now = DateTimeOffset.UnixEpoch;
        Assert.True(engine.TryEvaluate(TriggerKind.Bits, "viewer-1", rule, now, out _));
        Assert.True(engine.TryEvaluate(TriggerKind.ChannelPoints, "viewer-1", rule, now, out _));
    }

    [Fact]
    public void ResetClearsCooldownState()
    {
        var engine = new TriggerRuleEngine();
        var rule = new TriggerRule { Enabled = true, CooldownSeconds = 60 };
        DateTimeOffset now = DateTimeOffset.UnixEpoch;
        Assert.True(engine.TryEvaluate(TriggerKind.ChatMessage, "viewer-1", rule, now, out _));
        Assert.False(engine.TryEvaluate(TriggerKind.ChatMessage, "viewer-2", rule, now.AddSeconds(1), out _));
        engine.Reset();
        Assert.True(engine.TryEvaluate(TriggerKind.ChatMessage, "viewer-2", rule, now.AddSeconds(1), out _));
    }

    private sealed class SequenceRandom : Random
    {
        private readonly Queue<int> values;
        public SequenceRandom(params int[] values) => this.values = new Queue<int>(values);
        public override int Next(int maxValue) => this.values.Dequeue() % maxValue;
    }
}
