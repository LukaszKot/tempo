using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.Timer.Domain.Aggregates;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

internal static class Given
{
    public static readonly DateTimeOffset Nine = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    public static AccountId Account() => AccountId.Create(Guid.NewGuid()).Value;

    public static TimerSettings Settings(int cycleLength = 4, bool autoStart = false) =>
        TimerSettings.Create(25, 5, 30, cycleLength, autoStart, autoStart).Value;

    public static TimerStatus Pending(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        TimerStatus.Create(phase, TimerState.Pending, cycleProgress, remainingSeconds, null).Value;

    public static TimerStatus Paused(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        TimerStatus.Create(phase, TimerState.Paused, cycleProgress, remainingSeconds, null).Value;

    public static TimerStatus Running(TimerPhase phase, int cycleProgress, int remainingSeconds, DateTimeOffset willCompleteAt) =>
        TimerStatus.Create(phase, TimerState.Running, cycleProgress, remainingSeconds, willCompleteAt).Value;

    public static LiveTimer Timer(AccountId account, TimerSettings settings, TimerStatus status) =>
        LiveTimer.Restore(account, settings, status).Value;
}
