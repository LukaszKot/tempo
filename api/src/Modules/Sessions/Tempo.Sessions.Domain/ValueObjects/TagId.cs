using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record TagId
{
    private TagId(Guid value) => Value = value;

    public Guid Value { get; }

    public static TagId New() => new(Guid.CreateVersion7());

    public static Result<TagId> Create(Guid value) => value == Guid.Empty ? SessionsErrors.EmptyTagId : new TagId(value);
}
