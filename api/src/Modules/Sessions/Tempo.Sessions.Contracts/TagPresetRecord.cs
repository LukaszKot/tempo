namespace Tempo.Sessions.Contracts;

public sealed record TagPresetRecord(
    int SessionMinutes,
    int ShortBreakMinutes,
    int LongBreakMinutes,
    int CycleLength,
    bool AutoStartBreaks,
    bool AutoStartSessions);
