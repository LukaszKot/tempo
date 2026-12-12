using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.Timer.Domain.Aggregates;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

internal static class Given
{
    public static readonly DateTimeOffset Nine = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    public static AccountId Account() => AccountId.Create(Guid.NewGuid()).Value;

    public static PhaseDuration Minutes(int minutes) => PhaseDuration.Create(minutes).Value;

    public static CycleProgress Progress(int value) => CycleProgress.Create(value).Value;

    public static RemainingTime Seconds(int seconds) => RemainingTime.Create(seconds).Value;

    public static TimerSettings Settings(int cycleLength = 4, bool autoStart = false) =>
        new(Minutes(25), Minutes(5), Minutes(30), CycleLength.Create(cycleLength).Value, autoStart, autoStart);

    public static TimerStatus Pending(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        Status(phase, TimerState.Pending, cycleProgress, remainingSeconds, null);

    public static TimerStatus Paused(TimerPhase phase, int cycleProgress, int remainingSeconds) =>
        Status(phase, TimerState.Paused, cycleProgress, remainingSeconds, null);

    public static TimerStatus Running(TimerPhase phase, int cycleProgress, int remainingSeconds, DateTimeOffset willCompleteAt) =>
        Status(phase, TimerState.Running, cycleProgress, remainingSeconds, willCompleteAt);

    public static TimerStatus Status(
        TimerPhase phase,
        TimerState state,
        int cycleProgress,
        int remainingSeconds,
        DateTimeOffset? willCompleteAt) =>
        TimerStatus.Create(phase, state, Progress(cycleProgress), Seconds(remainingSeconds), willCompleteAt).Value;

    public static LiveTimer Timer(AccountId account, TimerSettings settings, TimerStatus status) =>
        LiveTimer.Restore(account, settings, status).Value;
}
