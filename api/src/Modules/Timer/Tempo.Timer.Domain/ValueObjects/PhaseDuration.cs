using Tempo.SharedKernel.Results;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record PhaseDuration
{
    public const int MinMinutes = 1;
    public const int MaxMinutes = 90;

    private PhaseDuration(int minutes) => Minutes = minutes;

    public int Minutes { get; }

    public int Seconds => Minutes * 60;

    public static Result<PhaseDuration> Create(int minutes) => throw new NotImplementedException();
}
