using Tempo.SharedKernel.Domain;

namespace Tempo.Timer.Domain.Tests;

public class TimerEdgeCaseTests
{
    private static readonly AccountId Account = new(Guid.NewGuid());
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    private static TimerSettings Settings(int cycleLength = 4) => new(25, 5, 30, cycleLength, false, false);

    [Fact]
    public void A_new_timer_is_a_pending_Session_1() =>
        Assert.Equal(
            TimerStatus.Pending(TimerPhase.Session, 1, 1500),
            LiveTimer.Create(Account, Settings()).Status);

    [Fact]
    public void Skip_during_a_break_moves_to_the_next_pending_Session()
    {
        var timer = LiveTimer.Restore(
            Account, Settings(), TimerStatus.Running(TimerPhase.ShortBreak, 2, 300, Now.AddMinutes(5)));

        timer.Skip(Now.AddMinutes(1));

        Assert.Equal(TimerStatus.Pending(TimerPhase.Session, 3, 1500), timer.Status);
    }

    [Fact]
    public void Previous_at_Session_1_stays_on_Session_1()
    {
        var timer = LiveTimer.Create(Account, Settings());
        timer.Start(Now);

        timer.Previous(Now.AddMinutes(10));

        Assert.Equal(TimerStatus.Pending(TimerPhase.Session, 1, 1500), timer.Status);
    }

    [Fact]
    public void Cycle_length_1_alternates_Session_and_Long_Break()
    {
        var timer = LiveTimer.Create(Account, Settings(cycleLength: 1));

        timer.Next(Now);
        Assert.Equal(TimerStatus.Pending(TimerPhase.LongBreak, 1, 1800), timer.Status);

        timer.Next(Now);
        Assert.Equal(TimerStatus.Pending(TimerPhase.Session, 1, 1500), timer.Status);
    }

    [Fact]
    public void Skipping_through_a_cycle_follows_the_phase_order()
    {
        var timer = LiveTimer.Create(Account, Settings(cycleLength: 3));
        var phases = new List<(TimerPhase, int)>();

        for (var step = 0; step < 7; step++)
        {
            phases.Add((timer.Status.Phase, timer.Status.CycleProgress));
            timer.Skip(Now);
        }

        Assert.Equal(
            [
                (TimerPhase.Session, 1), (TimerPhase.ShortBreak, 1),
                (TimerPhase.Session, 2), (TimerPhase.ShortBreak, 2),
                (TimerPhase.Session, 3), (TimerPhase.LongBreak, 3),
                (TimerPhase.Session, 1),
            ],
            phases);
    }

    [Theory]
    [InlineData(0, 5, 30, 4)]
    [InlineData(91, 5, 30, 4)]
    [InlineData(25, 0, 30, 4)]
    [InlineData(25, 91, 30, 4)]
    [InlineData(25, 5, 0, 4)]
    [InlineData(25, 5, 91, 4)]
    [InlineData(25, 5, 30, 0)]
    [InlineData(25, 5, 30, 11)]
    public void Settings_out_of_range_are_rejected(int session, int shortBreak, int longBreak, int cycleLength) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new TimerSettings(session, shortBreak, longBreak, cycleLength, false, false));

    [Theory]
    [InlineData(1, 1, 1, 1)]
    [InlineData(90, 90, 90, 10)]
    public void Settings_at_the_limits_are_accepted(int session, int shortBreak, int longBreak, int cycleLength)
    {
        var settings = new TimerSettings(session, shortBreak, longBreak, cycleLength, false, false);

        Assert.Equal(cycleLength, settings.CycleLength);
    }
}
