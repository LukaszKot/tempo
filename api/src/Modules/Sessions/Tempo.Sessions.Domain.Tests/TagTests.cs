using Tempo.Sessions.Domain.Aggregates;
using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class TagTests
{
    private static readonly AccountId AccountId = AccountId.Create(Guid.NewGuid()).Value;

    [Fact]
    public void A_tag_with_a_blank_title_is_not_created() =>
        Assert.Equal(SessionsErrors.EmptyTagTitle, Tag.Create(AccountId, " ", "#1E88E5", 0).Error);

    [Fact]
    public void A_tag_with_an_invalid_colour_is_not_created() =>
        Assert.Equal(SessionsErrors.InvalidTagColor, Tag.Create(AccountId, "Work", "blue", 0).Error);

    [Fact]
    public void A_valid_tag_keeps_its_account_title_colour_and_order()
    {
        var tag = Tag.Create(AccountId, " Reading ", "#abcdef", 3).Value;

        Assert.Equal((AccountId, "Reading", "#ABCDEF", 3), (tag.AccountId, tag.Title.Value, tag.Color.Value, tag.Order));
    }
}
