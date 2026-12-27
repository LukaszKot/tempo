using Tempo.Sessions.Domain.Errors;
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
        bool autoStartSessions) => SessionsErrors.PhaseDurationOutOfRange;
}
