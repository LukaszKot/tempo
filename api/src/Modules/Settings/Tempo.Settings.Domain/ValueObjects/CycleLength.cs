using Tempo.Settings.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.ValueObjects;

public sealed record CycleLength
{
    public const int Min = 1;
    public const int Max = 10;

    private CycleLength(int value) => Value = value;

    public int Value { get; }

    public static Result<CycleLength> Create(int value) =>
        value is >= Min and <= Max ? new CycleLength(value) : SettingsErrors.CycleLengthOutOfRange;
}
