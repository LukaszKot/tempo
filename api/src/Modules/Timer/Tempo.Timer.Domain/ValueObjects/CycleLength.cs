using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.Errors;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record CycleLength
{
    public const int Min = 1;
    public const int Max = 10;

    private CycleLength(int value) => Value = value;

    public int Value { get; }

    public static Result<CycleLength> Create(int value) =>
        value is >= Min and <= Max ? new CycleLength(value) : TimerErrors.CycleLengthOutOfRange;
}
