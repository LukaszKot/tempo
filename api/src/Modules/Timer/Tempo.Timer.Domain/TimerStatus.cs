namespace Tempo.Timer.Domain;

// The live timer's state (TimerStatus in the spec), a value object. Invariants: ADR-0004.
public sealed record TimerStatus
{
    private TimerStatus(
        TimerPhase phase,
        TimerState state,
        int cycleProgress,
        int remainingSeconds,
        DateTimeOffset? willCompleteAt)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(cycleProgress, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(remainingSeconds, 1);
        if ((state == TimerState.Running) != willCompleteAt.HasValue)
        {
            throw new ArgumentException("willCompleteAt is set if and only if the timer is running.", nameof(willCompleteAt));
        }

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

    public static TimerStatus Create(
        TimerPhase phase,
        TimerState state,
        int cycleProgress,
        int remainingSeconds,
        DateTimeOffset? willCompleteAt) =>
        new(phase, state, cycleProgress, remainingSeconds, willCompleteAt);

    public static TimerStatus Pending(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        Create(phase, TimerState.Pending, cycleProgress, remainingSeconds, null);

    public static TimerStatus Paused(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        Create(phase, TimerState.Paused, cycleProgress, remainingSeconds, null);

    public static TimerStatus Running(TimerPhase phase, int cycleProgress, int remainingSeconds, DateTimeOffset willCompleteAt) =>
        Create(phase, TimerState.Running, cycleProgress, remainingSeconds, willCompleteAt);
}
