using Tempo.SharedKernel.Results;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record CycleProgress
{
    public static readonly CycleProgress First = new(1);

    private CycleProgress(int value) => Value = value;

    public int Value { get; }

    public bool IsFirst => Value == 1;

    public static Result<CycleProgress> Create(int value) => throw new NotImplementedException();

    public bool Completes(CycleLength cycleLength) => Value >= cycleLength.Value;

    public bool Exceeds(CycleLength cycleLength) => Value > cycleLength.Value;

    public CycleProgress Next() => new(Value + 1);

    public CycleProgress Previous() =>
        IsFirst ? throw new InvalidOperationException("Session 1 has no previous Session.") : new(Value - 1);
}
