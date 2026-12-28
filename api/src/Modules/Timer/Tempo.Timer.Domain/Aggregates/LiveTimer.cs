using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.Errors;
using Tempo.Timer.Domain.Events;
using Tempo.Timer.Domain.Services;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Aggregates;

public sealed class LiveTimer : AggregateRoot<AccountId>
{
    private LiveTimer(AccountId id, TimerSettings settings, TimerStatus status)
        : base(id)
    {
        Settings = settings;
        Status = status;
    }

    public TimerSettings Settings { get; }

    public TimerStatus Status { get; private set; }

    public static LiveTimer Create(AccountId id, TimerSettings settings) =>
        new(id, settings, TimerStatus.Pending(TimerPhase.Session, CycleProgress.First, RemainingTime.Of(settings.SessionDuration)));

    public static Result<LiveTimer> Restore(AccountId id, TimerSettings settings, TimerStatus status) =>
        status.CycleProgress.Exceeds(settings.CycleLength)
            ? TimerErrors.CycleProgressBeyondCycleLength
            : new LiveTimer(id, settings, status);

    public void Start(DateTimeOffset now)
    {
        AdvanceTo(now);

        if (Status.State != TimerState.Running)
        {
            Status = TimerStatus.Running(
                Status.Phase, Status.CycleProgress, Status.RemainingTime, now.AddSeconds(Status.RemainingTime.Seconds));
        }
    }

    public void Stop(DateTimeOffset now)
    {
        AdvanceTo(now);

        if (Status.State == TimerState.Running)
        {
            Status = TimerStatus.Paused(Status.Phase, Status.CycleProgress, Status.RemainingTime);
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

    public void RestartCycle() => Status = PendingStatus(TimerPhase.Session, CycleProgress.First);

    public void SetRemaining(PhaseDuration duration, DateTimeOffset now)
    {
    }

    public void ChangeSettings(TimerSettings settings, DateTimeOffset now)
    {
    }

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
            Status = TimerStatus.Running(
                Status.Phase, Status.CycleProgress, RemainingTime.Until(willCompleteAt, now), willCompleteAt);
        }
    }

    private void CompleteCycleAfterLongBreak(DateTimeOffset at)
    {
        if (Status.Phase == TimerPhase.LongBreak)
        {
            Raise(new CycleCompleted(Id, at));
        }
    }

    private TimerStatus Enter(TimerPhase phase, CycleProgress cycleProgress, DateTimeOffset startAt)
    {
        if (!Settings.AutoStarts(phase))
        {
            return PendingStatus(phase, cycleProgress);
        }

        var duration = Settings.DurationOf(phase);
        return TimerStatus.Running(phase, cycleProgress, RemainingTime.Of(duration), startAt.AddSeconds(duration.Seconds));
    }

    private TimerStatus PendingStatus(TimerPhase phase, CycleProgress cycleProgress) =>
        TimerStatus.Pending(phase, cycleProgress, RemainingTime.Of(Settings.DurationOf(phase)));
}
