using Mediator;

using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Contracts;

public sealed record ChangeSettingsCommand(
    long UpdatedAt,
    int? SessionMinutes = null,
    int? ShortBreakMinutes = null,
    int? LongBreakMinutes = null,
    int? CycleLength = null,
    bool? AutoStartBreaks = null,
    bool? AutoStartSessions = null,
    string? SessionCompleteSound = null,
    int? SessionCompleteVolume = null,
    string? BreakCompleteSound = null,
    int? BreakCompleteVolume = null,
    string? Appearance = null) : ICommand<Result<SettingsRecord>>;
