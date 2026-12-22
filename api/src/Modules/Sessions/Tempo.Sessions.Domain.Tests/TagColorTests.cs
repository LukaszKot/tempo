using Tempo.Sessions.Domain.Errors;
using Tempo.Sessions.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class TagColorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1E88E5")]
    [InlineData("#1E88E")]
    [InlineData("#1E88E5F")]
    [InlineData("#GGGGGG")]
    [InlineData("red")]
    public void A_colour_that_is_not_hash_RRGGBB_fails(string? value) =>
        Assert.Equal(SessionsErrors.InvalidTagColor, TagColor.Create(value).Error);

    [Theory]
    [InlineData("#1E88E5", "#1E88E5")]
    [InlineData("#fb8c00", "#FB8C00")]
    public void A_colour_is_stored_in_upper_case(string value, string expected) =>
        Assert.Equal(expected, TagColor.Create(value).Value.Value);
}
