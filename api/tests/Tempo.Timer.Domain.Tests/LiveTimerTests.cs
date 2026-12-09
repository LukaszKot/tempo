using Tempo.SharedKernel.Domain;

namespace Tempo.Timer.Domain.Tests;

public class LiveTimerTests
{
    private static readonly AccountId Account = new(Guid.NewGuid());
    private static readonly DateTimeOffset Nine = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    private static TimerSettings Settings(bool autoStart = false) => new(25, 5, 30, 4, autoStart, autoStart);

    private static LiveTimer RunningSession(int cycleProgress = 1, bool autoStart = false) =>
        LiveTimer.Restore(
            Account, Settings(autoStart), TimerStatus.Running(TimerPhase.Session, cycleProgress, 1500, Nine.AddMinutes(25)));

    [Fact]
    public void A_new_timer_has_no_events() => Assert.Empty(LiveTimer.Create(Account, Settings()).DomainEvents);

    [Fact]
    public void Restore_rejects_cycleProgress_beyond_the_cycle_length() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LiveTimer.Restore(Account, Settings(), TimerStatus.Pending(TimerPhase.Session, 5, 1500)));

    [Fact]
    public void Time_up_raises_PhaseCompleted_when_the_phase_ended()
    {
        var timer = RunningSession();

        timer.AdvanceTo(Nine.AddMinutes(40));

        Assert.Equal([new PhaseCompleted(Account, TimerPhase.Session, 1, Nine.AddMinutes(25))], timer.DomainEvents);
    }

    [Fact]
    public void Catch_up_raises_PhaseCompleted_for_each_phase()
    {
        var timer = RunningSession(autoStart: true);

        timer.AdvanceTo(Nine.AddMinutes(40));

        Assert.Equal(
            [
                new PhaseCompleted(Account, TimerPhase.Session, 1, Nine.AddMinutes(25)),
                new PhaseCompleted(Account, TimerPhase.ShortBreak, 1, Nine.AddMinutes(30)),
            ],
            timer.DomainEvents);
    }

    [Fact]
    public void A_Long_Break_ending_completes_the_cycle()
    {
        var timer = LiveTimer.Restore(
            Account, Settings(), TimerStatus.Running(TimerPhase.LongBreak, 4, 1800, Nine.AddMinutes(30)));

        timer.AdvanceTo(Nine.AddMinutes(30));

        Assert.Equal(
            [
                new PhaseCompleted(Account, TimerPhase.LongBreak, 4, Nine.AddMinutes(30)),
                new CycleCompleted(Account, Nine.AddMinutes(30)),
            ],
            timer.DomainEvents);
    }

    [Fact]
    public void Skip_raises_PhaseSkipped()
    {
        var timer = RunningSession(cycleProgress: 2);

        timer.Skip(Nine.AddMinutes(10));

        Assert.Equal([new PhaseSkipped(Account, TimerPhase.Session, 2, Nine.AddMinutes(10))], timer.DomainEvents);
    }

    [Fact]
    public void Skip_after_time_is_up_completes_the_phase_then_skips_the_next()
    {
        var timer = RunningSession();

        timer.Skip(Nine.AddMinutes(27));

        Assert.Equal(
            [
                new PhaseCompleted(Account, TimerPhase.Session, 1, Nine.AddMinutes(25)),
                new PhaseSkipped(Account, TimerPhase.ShortBreak, 1, Nine.AddMinutes(27)),
            ],
            timer.DomainEvents);
    }

    [Fact]
    public void Skipping_a_Long_Break_completes_the_cycle()
    {
        var timer = LiveTimer.Restore(Account, Settings(), TimerStatus.Pending(TimerPhase.LongBreak, 4, 1800));

        timer.Skip(Nine);

        Assert.Equal(
            [new PhaseSkipped(Account, TimerPhase.LongBreak, 4, Nine), new CycleCompleted(Account, Nine)],
            timer.DomainEvents);
    }

    [Fact]
    public void Next_on_a_Long_Break_completes_the_cycle()
    {
        var timer = LiveTimer.Restore(Account, Settings(), TimerStatus.Paused(TimerPhase.LongBreak, 4, 600));

        timer.Next(Nine);

        Assert.Equal([new CycleCompleted(Account, Nine)], timer.DomainEvents);
    }

    [Fact]
    public void Other_commands_raise_no_events()
    {
        var timer = RunningSession(cycleProgress: 2);

        timer.Stop(Nine.AddMinutes(5));
        timer.Start(Nine.AddMinutes(6));
        timer.Next(Nine.AddMinutes(7));
        timer.Previous(Nine.AddMinutes(8));
        timer.RestartCycle();

        Assert.Empty(timer.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_empties_the_list()
    {
        var timer = RunningSession();
        timer.Skip(Nine);

        timer.ClearDomainEvents();

        Assert.Empty(timer.DomainEvents);
    }

    [Fact]
    public void Timers_are_equal_by_account()
    {
        var first = LiveTimer.Create(Account, Settings());
        var sameAccount = LiveTimer.Restore(Account, Settings(), TimerStatus.Pending(TimerPhase.LongBreak, 4, 1800));
        var otherAccount = LiveTimer.Create(new AccountId(Guid.NewGuid()), Settings());

        Assert.Equal(first, sameAccount);
        Assert.NotEqual(first, otherAccount);
    }

    [Fact]
    public void An_account_id_cant_be_empty() => Assert.Throws<ArgumentException>(() => new AccountId(Guid.Empty));
}
