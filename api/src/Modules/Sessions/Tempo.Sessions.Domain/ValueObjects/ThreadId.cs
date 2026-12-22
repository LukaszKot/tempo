using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record ThreadId
{
    private ThreadId(Guid value) => Value = value;

    public Guid Value { get; }

    public static ThreadId New() => new(Guid.CreateVersion7());

    public static Result<ThreadId> Create(Guid value) => value == Guid.Empty ? SessionsErrors.EmptyThreadId : new ThreadId(value);
}
