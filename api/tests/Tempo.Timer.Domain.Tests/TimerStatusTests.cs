using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class TimerStatusTests
{
    private static readonly DateTimeOffset At = Given.Nine.AddMinutes(25);

    [Theory]
    [InlineData(TimerState.Running, false)]
    [InlineData(TimerState.Pending, true)]
    [InlineData(TimerState.Paused, true)]
    public void WillCompleteAt_is_set_only_while_running(TimerState state, bool withWillCompleteAt)
    {
        var result = TimerStatus.Create(
            TimerPhase.Session, state, Given.Progress(1), Given.Seconds(1500), withWillCompleteAt ? At : null);

        Assert.Equal("timer.status.willCompleteAt", result.Error.Code);
    }

    [Fact]
    public void A_valid_status_keeps_its_values()
    {
        var running = TimerStatus.Create(TimerPhase.LongBreak, TimerState.Running, Given.Progress(4), Given.Seconds(1800), At).Value;

        Assert.Equal(
            (TimerPhase.LongBreak, TimerState.Running, Given.Progress(4), Given.Seconds(1800), (DateTimeOffset?)At),
            (running.Phase, running.State, running.CycleProgress, running.RemainingTime, running.WillCompleteAt));
    }
}
