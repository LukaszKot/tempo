using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record TagColor
{
    private TagColor(string value) => Value = value;

    public string Value { get; }

    public static Result<TagColor> Create(string? value) => throw new NotImplementedException();
}
