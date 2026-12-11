using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Errors;

public static class TimerErrors
{
    public static readonly Error PhaseDurationOutOfRange = new(
        "timer.phaseDuration",
        $"A phase lasts {PhaseDuration.MinMinutes} to {PhaseDuration.MaxMinutes} minutes.");

    public static readonly Error CycleLengthOutOfRange = new(
        "timer.cycleLength",
        $"A cycle has {CycleLength.Min} to {CycleLength.Max} Sessions.");

    public static readonly Error CycleProgressOutOfRange = new(
        "timer.cycleProgress",
        "The Session number starts at 1.");

    public static readonly Error RemainingTimeOutOfRange = new(
        "timer.remainingTime",
        "The remaining time is at least 1 second.");

    public static readonly Error WillCompleteAtMismatch = new(
        "timer.status.willCompleteAt",
        "willCompleteAt is set if and only if the timer is running.");

    public static readonly Error CycleProgressBeyondCycleLength = new(
        "timer.cycleProgressBeyondCycleLength",
        "The Session number can't exceed the cycle length.");
}
