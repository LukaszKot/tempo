using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record TagPreset
{
    private TagPreset(
        PhaseDuration sessionDuration,
        PhaseDuration shortBreakDuration,
        PhaseDuration longBreakDuration,
        CycleLength cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions)
    {
        SessionDuration = sessionDuration;
        ShortBreakDuration = shortBreakDuration;
        LongBreakDuration = longBreakDuration;
        CycleLength = cycleLength;
        AutoStartBreaks = autoStartBreaks;
        AutoStartSessions = autoStartSessions;
    }

    public PhaseDuration SessionDuration { get; private init; }

    public PhaseDuration ShortBreakDuration { get; private init; }

    public PhaseDuration LongBreakDuration { get; private init; }

    public CycleLength CycleLength { get; private init; }

    public bool AutoStartBreaks { get; private init; }

    public bool AutoStartSessions { get; private init; }

    public static Result<TagPreset> Create(
        int sessionMinutes,
        int shortBreakMinutes,
        int longBreakMinutes,
        int cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions)
    {
        var session = PhaseDuration.Create(sessionMinutes);
        var shortBreak = PhaseDuration.Create(shortBreakMinutes);
        var longBreak = PhaseDuration.Create(longBreakMinutes);
        var cycle = CycleLength.Create(cycleLength);

        return Result.Combine(session, shortBreak, longBreak, cycle)
            .OnSuccess(() => new TagPreset(
                session.Value, shortBreak.Value, longBreak.Value, cycle.Value, autoStartBreaks, autoStartSessions));
    }
}
