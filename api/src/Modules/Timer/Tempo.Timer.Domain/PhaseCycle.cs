namespace Tempo.Timer.Domain;

// The phase order: Session n, then a Long Break if n = N, otherwise a Short Break.
// cycleProgress is the Session number n; a break carries the n of the Session before it.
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

    // Session 1 has no earlier phase, so Previous stays on it.
    public static (TimerPhase Phase, int CycleProgress) Previous(TimerPhase phase, int cycleProgress) =>
        phase switch
        {
            TimerPhase.Session when cycleProgress > 1 => (TimerPhase.ShortBreak, cycleProgress - 1),
            TimerPhase.Session => (TimerPhase.Session, 1),
            _ => (TimerPhase.Session, cycleProgress),
        };
}
