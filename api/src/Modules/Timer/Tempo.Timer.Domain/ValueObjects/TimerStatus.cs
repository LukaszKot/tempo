using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.Errors;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record TimerStatus
{
    private TimerStatus(
        TimerPhase phase,
        TimerState state,
        int cycleProgress,
        int remainingSeconds,
        DateTimeOffset? willCompleteAt)
    {
        Phase = phase;
        State = state;
        CycleProgress = cycleProgress;
        RemainingSeconds = remainingSeconds;
        WillCompleteAt = willCompleteAt;
    }

    public TimerPhase Phase { get; }

    public TimerState State { get; }

    public int CycleProgress { get; }

    public int RemainingSeconds { get; }

    public DateTimeOffset? WillCompleteAt { get; }

    public static Result<TimerStatus> Create(
        TimerPhase phase,
        TimerState state,
        int cycleProgress,
        int remainingSeconds,
        DateTimeOffset? willCompleteAt)
    {
        if (cycleProgress < 1)
        {
            return TimerErrors.CycleProgressOutOfRange;
        }

        if (remainingSeconds < 1)
        {
            return TimerErrors.RemainingSecondsOutOfRange;
        }

        if ((state == TimerState.Running) != willCompleteAt.HasValue)
        {
            return TimerErrors.WillCompleteAtMismatch;
        }

        return new TimerStatus(phase, state, cycleProgress, remainingSeconds, willCompleteAt);
    }

    internal static TimerStatus Pending(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        new(phase, TimerState.Pending, cycleProgress, remainingSeconds, null);

    internal static TimerStatus Paused(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        new(phase, TimerState.Paused, cycleProgress, remainingSeconds, null);

    internal static TimerStatus Running(TimerPhase phase, int cycleProgress, int remainingSeconds, DateTimeOffset willCompleteAt) =>
        new(phase, TimerState.Running, cycleProgress, remainingSeconds, willCompleteAt);
}
