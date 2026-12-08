namespace Tempo.Timer.Domain;

public sealed record TimerSettings
{
    public TimerSettings(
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
}
