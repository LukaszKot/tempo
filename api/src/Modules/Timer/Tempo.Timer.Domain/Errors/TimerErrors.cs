using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Errors;

public static class TimerErrors
{
    public static readonly Error SessionMinutesOutOfRange = new(
        "timer.settings.sessionMinutes",
        $"A Session lasts {TimerSettings.MinMinutes} to {TimerSettings.MaxMinutes} minutes.");

    public static readonly Error ShortBreakMinutesOutOfRange = new(
        "timer.settings.shortBreakMinutes",
        $"A Short Break lasts {TimerSettings.MinMinutes} to {TimerSettings.MaxMinutes} minutes.");

    public static readonly Error LongBreakMinutesOutOfRange = new(
        "timer.settings.longBreakMinutes",
        $"A Long Break lasts {TimerSettings.MinMinutes} to {TimerSettings.MaxMinutes} minutes.");

    public static readonly Error CycleLengthOutOfRange = new(
        "timer.settings.cycleLength",
        $"A cycle has {TimerSettings.MinCycleLength} to {TimerSettings.MaxCycleLength} Sessions.");

    public static readonly Error CycleProgressOutOfRange = new(
        "timer.status.cycleProgress",
        "The Session number starts at 1.");

    public static readonly Error RemainingSecondsOutOfRange = new(
        "timer.status.remainingSeconds",
        "The remaining time is at least 1 second.");

    public static readonly Error WillCompleteAtMismatch = new(
        "timer.status.willCompleteAt",
        "willCompleteAt is set if and only if the timer is running.");

    public static readonly Error CycleProgressBeyondCycleLength = new(
        "timer.cycleProgressBeyondCycleLength",
        "The Session number can't exceed the cycle length.");
}
