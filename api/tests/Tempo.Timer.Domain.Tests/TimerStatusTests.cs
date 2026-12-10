using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class TimerStatusTests
{
    private static readonly DateTimeOffset At = Given.Nine.AddMinutes(25);

    [Theory]
    [InlineData(TimerState.Running, false, "timer.status.willCompleteAt")]
    [InlineData(TimerState.Pending, true, "timer.status.willCompleteAt")]
    [InlineData(TimerState.Paused, true, "timer.status.willCompleteAt")]
    public void WillCompleteAt_is_set_only_while_running(TimerState state, bool withWillCompleteAt, string code)
    {
        var result = TimerStatus.Create(TimerPhase.Session, state, 1, 1500, withWillCompleteAt ? At : null);

        Assert.True(result.IsFailure);
        Assert.Equal(code, result.Error.Code);
    }

    [Fact]
    public void CycleProgress_starts_at_1() =>
        Assert.Equal(
            "timer.status.cycleProgress",
            TimerStatus.Create(TimerPhase.Session, TimerState.Pending, 0, 1500, null).Error.Code);

    [Fact]
    public void RemainingSeconds_is_at_least_1() =>
        Assert.Equal(
            "timer.status.remainingSeconds",
            TimerStatus.Create(TimerPhase.Session, TimerState.Paused, 1, 0, null).Error.Code);

    [Fact]
    public void A_valid_status_keeps_its_values()
    {
        var running = TimerStatus.Create(TimerPhase.LongBreak, TimerState.Running, 4, 1800, At).Value;

        Assert.Equal(
            (TimerPhase.LongBreak, TimerState.Running, 4, 1800, (DateTimeOffset?)At),
            (running.Phase, running.State, running.CycleProgress, running.RemainingSeconds, running.WillCompleteAt));
    }
}
