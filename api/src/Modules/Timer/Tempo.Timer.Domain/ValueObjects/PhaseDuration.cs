using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.Errors;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record PhaseDuration
{
    public const int MinMinutes = 1;
    public const int MaxMinutes = 90;

    private PhaseDuration(int minutes) => Minutes = minutes;

    public int Minutes { get; }

    public int Seconds => Minutes * 60;

    public static Result<PhaseDuration> Create(int minutes) =>
        minutes is >= MinMinutes and <= MaxMinutes ? new PhaseDuration(minutes) : TimerErrors.PhaseDurationOutOfRange;
}
