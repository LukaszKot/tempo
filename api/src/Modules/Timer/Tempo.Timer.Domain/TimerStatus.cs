using Tempo.SharedKernel.Results;

namespace Tempo.Timer.Domain;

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
        DateTimeOffset? willCompleteAt) => throw new NotImplementedException();

    internal static TimerStatus Pending(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        new(phase, TimerState.Pending, cycleProgress, remainingSeconds, null);

    internal static TimerStatus Paused(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        new(phase, TimerState.Paused, cycleProgress, remainingSeconds, null);

    internal static TimerStatus Running(TimerPhase phase, int cycleProgress, int remainingSeconds, DateTimeOffset willCompleteAt) =>
        new(phase, TimerState.Running, cycleProgress, remainingSeconds, willCompleteAt);
}
