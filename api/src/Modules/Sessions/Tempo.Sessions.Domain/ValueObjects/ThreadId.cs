using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record ThreadId
{
    private ThreadId(Guid value) => Value = value;

    public Guid Value { get; }

    public static ThreadId New() => throw new NotImplementedException();

    public static Result<ThreadId> Create(Guid value) => throw new NotImplementedException();
}
