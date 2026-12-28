using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Services;

internal static class PhaseCycle
{
    public static (TimerPhase Phase, CycleProgress CycleProgress) Next(
        TimerPhase phase,
        CycleProgress cycleProgress,
        CycleLength cycleLength) =>
        phase switch
        {
            TimerPhase.Session when cycleProgress.Completes(cycleLength) => (TimerPhase.LongBreak, cycleProgress),
            TimerPhase.Session => (TimerPhase.ShortBreak, cycleProgress),
            TimerPhase.ShortBreak => (TimerPhase.Session, cycleProgress.Next().CappedAt(cycleLength)),
            _ => (TimerPhase.Session, CycleProgress.First),
        };

    public static (TimerPhase Phase, CycleProgress CycleProgress) Previous(TimerPhase phase, CycleProgress cycleProgress) =>
        phase switch
        {
            TimerPhase.Session when !cycleProgress.IsFirst => (TimerPhase.ShortBreak, cycleProgress.Previous()),
            TimerPhase.Session => (TimerPhase.Session, CycleProgress.First),
            _ => (TimerPhase.Session, cycleProgress),
        };
}
