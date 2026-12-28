using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.Errors;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record TimerStatus
{
    private TimerStatus(
        TimerPhase phase,
        TimerState state,
        CycleProgress cycleProgress,
        RemainingTime remainingTime,
        DateTimeOffset? willCompleteAt)
    {
        Phase = phase;
        State = state;
        CycleProgress = cycleProgress;
        RemainingTime = remainingTime;
        WillCompleteAt = willCompleteAt;
    }

    public TimerPhase Phase { get; }

    public TimerState State { get; }

    public CycleProgress CycleProgress { get; }

    public RemainingTime RemainingTime { get; }

    public DateTimeOffset? WillCompleteAt { get; }

    public static Result<TimerStatus> Create(
        TimerPhase phase,
        TimerState state,
        CycleProgress cycleProgress,
        RemainingTime remainingTime,
        DateTimeOffset? willCompleteAt) =>
        (state == TimerState.Running) == willCompleteAt.HasValue
            ? new TimerStatus(phase, state, cycleProgress, remainingTime, willCompleteAt)
            : TimerErrors.WillCompleteAtMismatch;

    internal TimerStatus At(CycleProgress cycleProgress) =>
        new(Phase, State, cycleProgress, RemainingTime, WillCompleteAt);

    internal static TimerStatus Pending(TimerPhase phase, CycleProgress cycleProgress, RemainingTime remainingTime) =>
        new(phase, TimerState.Pending, cycleProgress, remainingTime, null);

    internal static TimerStatus Paused(TimerPhase phase, CycleProgress cycleProgress, RemainingTime remainingTime) =>
        new(phase, TimerState.Paused, cycleProgress, remainingTime, null);

    internal static TimerStatus Running(
        TimerPhase phase,
        CycleProgress cycleProgress,
        RemainingTime remainingTime,
        DateTimeOffset willCompleteAt) =>
        new(phase, TimerState.Running, cycleProgress, remainingTime, willCompleteAt);
}
