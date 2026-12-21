using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed record TagTitle
{
    private TagTitle(string value) => Value = value;

    public string Value { get; }

    public static Result<TagTitle> Create(string? value) =>
        string.IsNullOrWhiteSpace(value) ? SessionsErrors.EmptyTagTitle : new TagTitle(value.Trim());
}
