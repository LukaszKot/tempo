using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.Timer.Domain.Aggregates;
using Tempo.Timer.Domain.Events;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class LiveTimerTests
{
    private static readonly AccountId Account = Given.Account();
    private static readonly DateTimeOffset Nine = Given.Nine;

    private static TimerSettings Settings(bool autoStart = false) => Given.Settings(autoStart: autoStart);

    private static LiveTimer RunningSession(int cycleProgress = 1, bool autoStart = false) =>
        Given.Timer(
            Account, Settings(autoStart), Given.Running(TimerPhase.Session, cycleProgress, 1500, Nine.AddMinutes(25)));

    [Fact]
    public void A_new_timer_has_no_events() => Assert.Empty(LiveTimer.Create(Account, Settings()).DomainEvents);

    [Fact]
    public void Restore_fails_when_cycleProgress_exceeds_the_cycle_length()
    {
        var result = LiveTimer.Restore(Account, Settings(), Given.Pending(TimerPhase.Session, 5, 1500));

        Assert.True(result.IsFailure);
        Assert.Equal("timer.cycleProgressBeyondCycleLength", result.Error.Code);
    }

    [Fact]
    public void Time_up_raises_PhaseCompleted_when_the_phase_ended()
    {
        var timer = RunningSession();

        timer.AdvanceTo(Nine.AddMinutes(40));

        Assert.Equal([new PhaseCompleted(Account, TimerPhase.Session, Given.Progress(1), Nine.AddMinutes(25))], timer.DomainEvents);
    }

    [Fact]
    public void Catch_up_raises_PhaseCompleted_for_each_phase()
    {
        var timer = RunningSession(autoStart: true);

        timer.AdvanceTo(Nine.AddMinutes(40));

        Assert.Equal(
            [
                new PhaseCompleted(Account, TimerPhase.Session, Given.Progress(1), Nine.AddMinutes(25)),
                new PhaseCompleted(Account, TimerPhase.ShortBreak, Given.Progress(1), Nine.AddMinutes(30)),
            ],
            timer.DomainEvents);
    }

    [Fact]
    public void A_Long_Break_ending_completes_the_cycle()
    {
        var timer = Given.Timer(
            Account, Settings(), Given.Running(TimerPhase.LongBreak, 4, 1800, Nine.AddMinutes(30)));

        timer.AdvanceTo(Nine.AddMinutes(30));

        Assert.Equal(
            [
                new PhaseCompleted(Account, TimerPhase.LongBreak, Given.Progress(4), Nine.AddMinutes(30)),
                new CycleCompleted(Account, Nine.AddMinutes(30)),
            ],
            timer.DomainEvents);
    }

    [Fact]
    public void Skip_raises_PhaseSkipped()
    {
        var timer = RunningSession(cycleProgress: 2);

        timer.Skip(Nine.AddMinutes(10));

        Assert.Equal([new PhaseSkipped(Account, TimerPhase.Session, Given.Progress(2), Nine.AddMinutes(10))], timer.DomainEvents);
    }

    [Fact]
    public void Skip_after_time_is_up_completes_the_phase_then_skips_the_next()
    {
        var timer = RunningSession();

        timer.Skip(Nine.AddMinutes(27));

        Assert.Equal(
            [
                new PhaseCompleted(Account, TimerPhase.Session, Given.Progress(1), Nine.AddMinutes(25)),
                new PhaseSkipped(Account, TimerPhase.ShortBreak, Given.Progress(1), Nine.AddMinutes(27)),
            ],
            timer.DomainEvents);
    }

    [Fact]
    public void Skipping_a_Long_Break_completes_the_cycle()
    {
        var timer = Given.Timer(Account, Settings(), Given.Pending(TimerPhase.LongBreak, 4, 1800));

        timer.Skip(Nine);

        Assert.Equal(
            [new PhaseSkipped(Account, TimerPhase.LongBreak, Given.Progress(4), Nine), new CycleCompleted(Account, Nine)],
            timer.DomainEvents);
    }

    [Fact]
    public void Next_on_a_Long_Break_completes_the_cycle()
    {
        var timer = Given.Timer(Account, Settings(), Given.Paused(TimerPhase.LongBreak, 4, 600));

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
    public void ChangeSettings_replaces_the_settings()
    {
        var timer = RunningSession();
        var settings = Given.Settings(cycleLength: 2, autoStart: true);

        timer.ChangeSettings(settings, Nine.AddMinutes(5));

        Assert.Equal(settings, timer.Settings);
        Assert.Empty(timer.DomainEvents);
    }

    [Fact]
    public void SetRemaining_keeps_the_settings_and_raises_no_events_of_its_own()
    {
        var timer = RunningSession();

        timer.SetRemaining(Given.Minutes(40), Nine.AddMinutes(5));

        Assert.Equal(Settings(), timer.Settings);
        Assert.Equal(Nine.AddMinutes(45), timer.Status.WillCompleteAt);
        Assert.Empty(timer.DomainEvents);
    }

    [Fact]
    public void Live_edits_after_time_is_up_complete_the_phase_first()
    {
        var completed = new PhaseCompleted(Account, TimerPhase.Session, Given.Progress(1), Nine.AddMinutes(25));
        var edited = RunningSession();
        var changed = RunningSession();

        edited.SetRemaining(Given.Minutes(10), Nine.AddMinutes(27));
        changed.ChangeSettings(Given.Settings(cycleLength: 2), Nine.AddMinutes(27));

        Assert.Equal([completed], edited.DomainEvents);
        Assert.Equal([completed], changed.DomainEvents);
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
        var sameAccount = Given.Timer(Account, Settings(), Given.Pending(TimerPhase.LongBreak, 4, 1800));
        var otherAccount = LiveTimer.Create(Given.Account(), Settings());

        Assert.Equal(first, sameAccount);
        Assert.NotEqual(first, otherAccount);
    }
}
