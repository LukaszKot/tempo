namespace Tempo.Timer.Domain.ValueObjects;

public sealed record TimerSettings(
    PhaseDuration SessionDuration,
    PhaseDuration ShortBreakDuration,
    PhaseDuration LongBreakDuration,
    CycleLength CycleLength,
    bool AutoStartBreaks,
    bool AutoStartSessions)
{
    public PhaseDuration DurationOf(TimerPhase phase) => phase switch
    {
        TimerPhase.Session => SessionDuration,
        TimerPhase.ShortBreak => ShortBreakDuration,
        _ => LongBreakDuration,
    };

    public bool AutoStarts(TimerPhase phase) => phase == TimerPhase.Session ? AutoStartSessions : AutoStartBreaks;
}
