using System.Runtime.CompilerServices;

namespace Tempo.Timer.Domain;

public sealed record TimerSettings
{
    public const int MinMinutes = 1;
    public const int MaxMinutes = 90;
    public const int MinCycleLength = 1;
    public const int MaxCycleLength = 10;

    public TimerSettings(
        int sessionMinutes,
        int shortBreakMinutes,
        int longBreakMinutes,
        int cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions)
    {
        SessionMinutes = InRange(sessionMinutes, MinMinutes, MaxMinutes);
        ShortBreakMinutes = InRange(shortBreakMinutes, MinMinutes, MaxMinutes);
        LongBreakMinutes = InRange(longBreakMinutes, MinMinutes, MaxMinutes);
        CycleLength = InRange(cycleLength, MinCycleLength, MaxCycleLength);
        AutoStartBreaks = autoStartBreaks;
        AutoStartSessions = autoStartSessions;
    }

    public int SessionMinutes { get; }

    public int ShortBreakMinutes { get; }

    public int LongBreakMinutes { get; }

    public int CycleLength { get; }

    public bool AutoStartBreaks { get; }

    public bool AutoStartSessions { get; }

    public int DurationSeconds(TimerPhase phase) => 60 * phase switch
    {
        TimerPhase.Session => SessionMinutes,
        TimerPhase.ShortBreak => ShortBreakMinutes,
        _ => LongBreakMinutes,
    };

    public bool AutoStarts(TimerPhase phase) => phase == TimerPhase.Session ? AutoStartSessions : AutoStartBreaks;

    private static int InRange(int value, int min, int max, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, min, name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, max, name);
        return value;
    }
}
