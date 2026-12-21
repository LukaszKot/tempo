using Tempo.Settings.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.ValueObjects;

public sealed record PhaseDuration
{
    public const int MinMinutes = 1;
    public const int MaxMinutes = 90;

    private PhaseDuration(int minutes) => Minutes = minutes;

    public int Minutes { get; }

    public static Result<PhaseDuration> Create(int minutes) =>
        minutes is >= MinMinutes and <= MaxMinutes ? new PhaseDuration(minutes) : SettingsErrors.PhaseDurationOutOfRange;
}
