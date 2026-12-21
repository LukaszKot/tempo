using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record ThreadPosition
{
    public const int Min = 1;
    public const int Max = 9;

    private ThreadPosition(int value) => Value = value;

    public int Value { get; }

    public static Result<ThreadPosition> Create(int value) =>
        value is >= Min and <= Max ? new ThreadPosition(value) : SessionsErrors.ThreadPositionOutOfRange;
}
