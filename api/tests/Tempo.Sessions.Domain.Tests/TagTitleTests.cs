using Tempo.Sessions.Domain.Errors;
using Tempo.Sessions.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class TagTitleTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void A_blank_title_fails(string? value) =>
        Assert.Equal(SessionsErrors.EmptyTagTitle, TagTitle.Create(value).Error);

    [Fact]
    public void A_title_is_trimmed() =>
        Assert.Equal("Deep work", TagTitle.Create("  Deep work ").Value.Value);
}
