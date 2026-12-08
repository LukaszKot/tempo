namespace Tempo.Timer.Domain;

// The live timer (TimerStatus in the spec). Rules: ADR-0004.
public sealed record TimerStatus(
    TimerPhase Phase,
    TimerState State,
    int CycleProgress,
    int RemainingSeconds,
    DateTimeOffset? WillCompleteAt)
{
    public static TimerStatus Initial(TimerSettings settings) => throw new NotImplementedException();

    public TimerStatus Start(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();

    public TimerStatus Stop(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();

    public TimerStatus Skip(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();

    public TimerStatus Next(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();

    public TimerStatus Previous(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();

    public TimerStatus RestartCycle(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();

    public TimerStatus AdvanceTo(TimerSettings settings, DateTimeOffset now) => throw new NotImplementedException();
}
