namespace Tempo.Settings.Contracts;

public sealed record SettingsRecord(
    int SessionMinutes,
    int ShortBreakMinutes,
    int LongBreakMinutes,
    int CycleLength,
    bool AutoStartBreaks,
    bool AutoStartSessions,
    string SessionCompleteSound,
    int SessionCompleteVolume,
    string BreakCompleteSound,
    int BreakCompleteVolume,
    string Appearance,
    long UpdatedAt);
