using Tempo.SharedKernel;

namespace Tempo.Timer.Domain;

// The live timer of one account: the aggregate root for every timer command (ADR-0004).
// Every command first applies the phase ends up to `now`, then acts.
public sealed class LiveTimer : AggregateRoot<AccountId>
{
    private LiveTimer(AccountId id, TimerSettings settings, TimerStatus status)
        : base(id)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(status.CycleProgress, settings.CycleLength, nameof(status));

        Settings = settings;
        Status = status;
    }

    // The effective settings, after any tag preset.
    public TimerSettings Settings { get; }

    public TimerStatus Status { get; private set; }

    public static LiveTimer Create(AccountId id, TimerSettings settings) =>
        new(id, settings, TimerStatus.Pending(TimerPhase.Session, 1, settings.DurationSeconds(TimerPhase.Session)));

    public static LiveTimer Restore(AccountId id, TimerSettings settings, TimerStatus status) =>
        new(id, settings, status);

    public void Start(DateTimeOffset now)
    {
        AdvanceTo(now);

        if (Status.State != TimerState.Running)
        {
            Status = TimerStatus.Running(
                Status.Phase, Status.CycleProgress, Status.RemainingSeconds, now.AddSeconds(Status.RemainingSeconds));
        }
    }

    public void Stop(DateTimeOffset now)
    {
        AdvanceTo(now);

        if (Status.State == TimerState.Running)
        {
            Status = TimerStatus.Paused(Status.Phase, Status.CycleProgress, Status.RemainingSeconds);
        }
    }

    public void Skip(DateTimeOffset now)
    {
        AdvanceTo(now);

        Raise(new PhaseSkipped(Id, Status.Phase, Status.CycleProgress, now));
        CompleteCycleAfterLongBreak(now);
        var (phase, cycleProgress) = PhaseCycle.Next(Status.Phase, Status.CycleProgress, Settings.CycleLength);
        Status = Enter(phase, cycleProgress, now);
    }

    public void Next(DateTimeOffset now)
    {
        AdvanceTo(now);

        CompleteCycleAfterLongBreak(now);
        var (phase, cycleProgress) = PhaseCycle.Next(Status.Phase, Status.CycleProgress, Settings.CycleLength);
        Status = PendingStatus(phase, cycleProgress);
    }

    public void Previous(DateTimeOffset now)
    {
        AdvanceTo(now);

        var (phase, cycleProgress) = PhaseCycle.Previous(Status.Phase, Status.CycleProgress);
        Status = PendingStatus(phase, cycleProgress);
    }

    public void RestartCycle() => Status = PendingStatus(TimerPhase.Session, 1);

    // Ends every phase whose time is up by `now`. An auto-started phase starts when the previous one
    // ended, not when this runs, so the timer stays on wall-clock time after sleep.
    public void AdvanceTo(DateTimeOffset now)
    {
        while (Status is { State: TimerState.Running, WillCompleteAt: { } end } && end <= now)
        {
            Raise(new PhaseCompleted(Id, Status.Phase, Status.CycleProgress, end));
            CompleteCycleAfterLongBreak(end);
            var (phase, cycleProgress) = PhaseCycle.Next(Status.Phase, Status.CycleProgress, Settings.CycleLength);
            Status = Enter(phase, cycleProgress, end);
        }

        if (Status is { State: TimerState.Running, WillCompleteAt: { } willCompleteAt })
        {
            var remainingSeconds = (int)Math.Ceiling((willCompleteAt - now).TotalSeconds);
            Status = TimerStatus.Running(Status.Phase, Status.CycleProgress, remainingSeconds, willCompleteAt);
        }
    }

    private void CompleteCycleAfterLongBreak(DateTimeOffset at)
    {
        if (Status.Phase == TimerPhase.LongBreak)
        {
            Raise(new CycleCompleted(Id, at));
        }
    }

    private TimerStatus Enter(TimerPhase phase, int cycleProgress, DateTimeOffset startAt)
    {
        if (!Settings.AutoStarts(phase))
        {
            return PendingStatus(phase, cycleProgress);
        }

        var duration = Settings.DurationSeconds(phase);
        return TimerStatus.Running(phase, cycleProgress, duration, startAt.AddSeconds(duration));
    }

    private TimerStatus PendingStatus(TimerPhase phase, int cycleProgress) =>
        TimerStatus.Pending(phase, cycleProgress, Settings.DurationSeconds(phase));
}
