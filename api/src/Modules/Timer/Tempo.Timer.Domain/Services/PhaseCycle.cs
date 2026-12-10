using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Services;

internal static class PhaseCycle
{
    public static (TimerPhase Phase, int CycleProgress) Next(TimerPhase phase, int cycleProgress, int cycleLength) =>
        phase switch
        {
            TimerPhase.Session when cycleProgress >= cycleLength => (TimerPhase.LongBreak, cycleProgress),
            TimerPhase.Session => (TimerPhase.ShortBreak, cycleProgress),
            TimerPhase.ShortBreak => (TimerPhase.Session, cycleProgress + 1),
            _ => (TimerPhase.Session, 1),
        };

    public static (TimerPhase Phase, int CycleProgress) Previous(TimerPhase phase, int cycleProgress) =>
        phase switch
        {
            TimerPhase.Session when cycleProgress > 1 => (TimerPhase.ShortBreak, cycleProgress - 1),
            TimerPhase.Session => (TimerPhase.Session, 1),
            _ => (TimerPhase.Session, cycleProgress),
        };
}
