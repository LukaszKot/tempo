using Tempo.Timer.Domain.Aggregates;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class TimerEdgeCaseTests
{
    private static readonly DateTimeOffset Now = Given.Nine;

    [Fact]
    public void A_new_timer_is_a_pending_Session_1() =>
        Assert.Equal(
            Given.Pending(TimerPhase.Session, 1, 1500),
            LiveTimer.Create(Given.Account(), Given.Settings()).Status);

    [Fact]
    public void Skip_during_a_break_moves_to_the_next_pending_Session()
    {
        var timer = Given.Timer(
            Given.Account(), Given.Settings(), Given.Running(TimerPhase.ShortBreak, 2, 300, Now.AddMinutes(5)));

        timer.Skip(Now.AddMinutes(1));

        Assert.Equal(Given.Pending(TimerPhase.Session, 3, 1500), timer.Status);
    }

    [Fact]
    public void Previous_at_Session_1_stays_on_Session_1()
    {
        var timer = LiveTimer.Create(Given.Account(), Given.Settings());
        timer.Start(Now);

        timer.Previous(Now.AddMinutes(10));

        Assert.Equal(Given.Pending(TimerPhase.Session, 1, 1500), timer.Status);
    }

    [Fact]
    public void Cycle_length_1_alternates_Session_and_Long_Break()
    {
        var timer = LiveTimer.Create(Given.Account(), Given.Settings(cycleLength: 1));

        timer.Next(Now);
        Assert.Equal(Given.Pending(TimerPhase.LongBreak, 1, 1800), timer.Status);

        timer.Next(Now);
        Assert.Equal(Given.Pending(TimerPhase.Session, 1, 1500), timer.Status);
    }

    [Fact]
    public void Skipping_through_a_cycle_follows_the_phase_order()
    {
        var timer = LiveTimer.Create(Given.Account(), Given.Settings(cycleLength: 3));
        var phases = new List<(TimerPhase, int)>();

        for (var step = 0; step < 7; step++)
        {
            phases.Add((timer.Status.Phase, timer.Status.CycleProgress.Value));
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
}
