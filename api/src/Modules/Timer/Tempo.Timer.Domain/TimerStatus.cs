namespace Tempo.Timer.Domain;

// The live timer (TimerStatus in the spec). Rules: ADR-0004.
// Every action first applies the phase ends up to `now`, then acts.
public sealed record TimerStatus(
    TimerPhase Phase,
    TimerState State,
    int CycleProgress,
    int RemainingSeconds,
    DateTimeOffset? WillCompleteAt)
{
    public static TimerStatus Initial(TimerSettings settings) => Pending(settings, TimerPhase.Session, 1);

    public TimerStatus Start(TimerSettings settings, DateTimeOffset now)
    {
        var current = AdvanceTo(settings, now);

        return current.State == TimerState.Running
            ? current
            : current with { State = TimerState.Running, WillCompleteAt = now.AddSeconds(current.RemainingSeconds) };
    }

    public TimerStatus Stop(TimerSettings settings, DateTimeOffset now)
    {
        var current = AdvanceTo(settings, now);

        return current.State == TimerState.Running
            ? current with { State = TimerState.Paused, WillCompleteAt = null }
            : current;
    }

    public TimerStatus Skip(TimerSettings settings, DateTimeOffset now)
    {
        var current = AdvanceTo(settings, now);
        var (phase, cycleProgress) = PhaseCycle.Next(current.Phase, current.CycleProgress, settings.CycleLength);

        return Enter(settings, phase, cycleProgress, now);
    }

    public TimerStatus Next(TimerSettings settings, DateTimeOffset now)
    {
        var current = AdvanceTo(settings, now);
        var (phase, cycleProgress) = PhaseCycle.Next(current.Phase, current.CycleProgress, settings.CycleLength);

        return Pending(settings, phase, cycleProgress);
    }

    public TimerStatus Previous(TimerSettings settings, DateTimeOffset now)
    {
        var current = AdvanceTo(settings, now);
        var (phase, cycleProgress) = PhaseCycle.Previous(current.Phase, current.CycleProgress);

        return Pending(settings, phase, cycleProgress);
    }

    public static TimerStatus RestartCycle(TimerSettings settings) => Initial(settings);

    // Ends every phase whose time is up by `now`. An auto-started phase starts when the previous one
    // ended, not when this runs, so the timer stays on wall-clock time after sleep.
    public TimerStatus AdvanceTo(TimerSettings settings, DateTimeOffset now)
    {
        var current = this;
        while (current is { State: TimerState.Running, WillCompleteAt: { } end } && end <= now)
        {
            var (phase, cycleProgress) = PhaseCycle.Next(current.Phase, current.CycleProgress, settings.CycleLength);
            current = Enter(settings, phase, cycleProgress, end);
        }

        return current is { State: TimerState.Running, WillCompleteAt: { } willCompleteAt }
            ? current with { RemainingSeconds = (int)Math.Ceiling((willCompleteAt - now).TotalSeconds) }
            : current;
    }

    private static TimerStatus Enter(TimerSettings settings, TimerPhase phase, int cycleProgress, DateTimeOffset startAt)
    {
        if (!settings.AutoStarts(phase))
        {
            return Pending(settings, phase, cycleProgress);
        }

        var duration = settings.DurationSeconds(phase);
        return new TimerStatus(phase, TimerState.Running, cycleProgress, duration, startAt.AddSeconds(duration));
    }

    private static TimerStatus Pending(TimerSettings settings, TimerPhase phase, int cycleProgress) =>
        new(phase, TimerState.Pending, cycleProgress, settings.DurationSeconds(phase), null);
}
