using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record TagId
{
    private TagId(Guid value) => Value = value;

    public Guid Value { get; }

    public static TagId New() => throw new NotImplementedException();

    public static Result<TagId> Create(Guid value) => throw new NotImplementedException();
}
