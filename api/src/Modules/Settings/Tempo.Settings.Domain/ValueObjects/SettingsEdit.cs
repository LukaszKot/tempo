namespace Tempo.Settings.Domain.ValueObjects;

public sealed record SettingsEdit
{
    public int? SessionMinutes { get; init; }

    public int? ShortBreakMinutes { get; init; }

    public int? LongBreakMinutes { get; init; }

    public int? CycleLength { get; init; }

    public bool? AutoStartBreaks { get; init; }

    public bool? AutoStartSessions { get; init; }

    public string? SessionCompleteSound { get; init; }

    public int? SessionCompleteVolume { get; init; }

    public string? BreakCompleteSound { get; init; }

    public int? BreakCompleteVolume { get; init; }

    public string? Appearance { get; init; }
}
