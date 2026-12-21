using System.Text.RegularExpressions;

using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.ValueObjects;

public sealed partial record TagColor
{
    private TagColor(string value) => Value = value;

    public string Value { get; }

    public static Result<TagColor> Create(string? value) =>
        value is not null && HexColor().IsMatch(value) ? new TagColor(value.ToUpperInvariant()) : SessionsErrors.InvalidTagColor;

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexColor();
}
