namespace Tempo.Timer.Domain.Tests;

public class TimerStatusTests
{
    private static readonly DateTimeOffset At = new(2026, 1, 1, 9, 25, 0, TimeSpan.Zero);

    [Fact]
    public void Running_needs_willCompleteAt() =>
        Assert.Throws<ArgumentException>(() =>
            TimerStatus.Create(TimerPhase.Session, TimerState.Running, 1, 1500, null));

    [Theory]
    [InlineData(TimerState.Pending)]
    [InlineData(TimerState.Paused)]
    public void Only_Running_has_willCompleteAt(TimerState state) =>
        Assert.Throws<ArgumentException>(() =>
            TimerStatus.Create(TimerPhase.Session, state, 1, 1500, At));

    [Fact]
    public void CycleProgress_starts_at_1() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TimerStatus.Pending(TimerPhase.Session, 0, 1500));

    [Fact]
    public void RemainingSeconds_is_at_least_1() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TimerStatus.Paused(TimerPhase.Session, 1, 0));

    [Fact]
    public void Valid_statuses_keep_their_values()
    {
        var running = TimerStatus.Running(TimerPhase.LongBreak, 4, 1800, At);

        Assert.Equal(
            (TimerPhase.LongBreak, TimerState.Running, 4, 1800, (DateTimeOffset?)At),
            (running.Phase, running.State, running.CycleProgress, running.RemainingSeconds, running.WillCompleteAt));
    }
}
