using Tempo.SharedKernel.Results;

namespace Tempo.Timer.Domain;

public sealed record TimerSettings
{
    public const int MinMinutes = 1;
    public const int MaxMinutes = 90;
    public const int MinCycleLength = 1;
    public const int MaxCycleLength = 10;

    private TimerSettings(
        int sessionMinutes,
        int shortBreakMinutes,
        int longBreakMinutes,
        int cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions)
    {
        SessionMinutes = sessionMinutes;
        ShortBreakMinutes = shortBreakMinutes;
        LongBreakMinutes = longBreakMinutes;
        CycleLength = cycleLength;
        AutoStartBreaks = autoStartBreaks;
        AutoStartSessions = autoStartSessions;
    }

    public int SessionMinutes { get; }

    public int ShortBreakMinutes { get; }

    public int LongBreakMinutes { get; }

    public int CycleLength { get; }

    public bool AutoStartBreaks { get; }

    public bool AutoStartSessions { get; }

    public static Result<TimerSettings> Create(
        int sessionMinutes,
        int shortBreakMinutes,
        int longBreakMinutes,
        int cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions) => throw new NotImplementedException();

    public int DurationSeconds(TimerPhase phase) => 60 * phase switch
    {
        TimerPhase.Session => SessionMinutes,
        TimerPhase.ShortBreak => ShortBreakMinutes,
        _ => LongBreakMinutes,
    };

    public bool AutoStarts(TimerPhase phase) => phase == TimerPhase.Session ? AutoStartSessions : AutoStartBreaks;
}
