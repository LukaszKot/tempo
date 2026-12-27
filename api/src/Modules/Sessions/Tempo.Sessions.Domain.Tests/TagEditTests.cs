using Tempo.Sessions.Domain.Aggregates;
using Tempo.Sessions.Domain.Errors;
using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class TagEditTests
{
    private static readonly AccountId AccountId = AccountId.Create(Guid.NewGuid()).Value;
    private static readonly TagId Id = TagId.New();

    [Fact]
    public void A_tag_made_by_a_client_keeps_its_id_preset_and_edit_time()
    {
        var preset = Preset();

        var tag = Tag.Create(Id, AccountId, "Reading", "#ABCDEF", 3, preset, At(5)).Value;

        Assert.Equal((Id, AccountId, preset, At(5), false), (tag.Id, tag.AccountId, tag.Preset, tag.UpdatedAt, tag.IsDeleted));
    }

    [Fact]
    public void Default_tags_lose_to_any_edit() =>
        Assert.All(Tag.Defaults(AccountId).Value, tag => Assert.Equal((EditTime.Epoch, null, false), (tag.UpdatedAt, tag.Preset, tag.IsDeleted)));

    [Fact]
    public void An_edit_replaces_title_colour_order_and_preset()
    {
        var tag = Reading();

        var result = tag.Edit(" Writing ", "#123456", 7, Preset(), At(6));

        Assert.True(result.IsSuccess);
        Assert.Equal(("Writing", "#123456", 7, Preset(), At(6)), (tag.Title.Value, tag.Color.Value, tag.Order, tag.Preset, tag.UpdatedAt));
    }

    [Fact]
    public void An_edit_without_a_preset_clears_it()
    {
        var tag = Reading();
        tag.Edit("Reading", "#ABCDEF", 3, Preset(), At(6));

        tag.Edit("Reading", "#ABCDEF", 3, null, At(7));

        Assert.Equal((null, At(7)), (tag.Preset, tag.UpdatedAt));
    }

    [Fact]
    public void An_edit_or_delete_older_than_the_last_change_does_nothing()
    {
        var tag = Reading();

        Assert.True(tag.Edit("Old", "#123456", 0, null, At(4)).IsSuccess);
        tag.Delete(At(4));

        Assert.Equal(("Reading", false, At(5)), (tag.Title.Value, tag.IsDeleted, tag.UpdatedAt));
    }

    [Fact]
    public void An_edit_made_at_the_same_time_as_the_last_one_wins()
    {
        var tag = Reading();

        tag.Edit("Writing", "#ABCDEF", 3, null, At(5));

        Assert.Equal("Writing", tag.Title.Value);
    }

    [Fact]
    public void An_invalid_edit_fails_and_changes_nothing()
    {
        var tag = Reading();

        Assert.Equal(SessionsErrors.EmptyTagTitle, tag.Edit(" ", "#123456", 0, null, At(6)).Error);
        Assert.Equal(SessionsErrors.InvalidTagColor, tag.Edit("Writing", "blue", 0, null, At(6)).Error);
        Assert.Equal(("Reading", "#ABCDEF", 3, At(5)), (tag.Title.Value, tag.Color.Value, tag.Order, tag.UpdatedAt));
    }

    [Fact]
    public void A_deleted_tag_is_kept_and_a_newer_edit_brings_it_back()
    {
        var tag = Reading();

        tag.Delete(At(6));
        Assert.Equal((true, At(6)), (tag.IsDeleted, tag.UpdatedAt));

        tag.Edit("Reading", "#ABCDEF", 3, null, At(7));
        Assert.False(tag.IsDeleted);
    }

    private static Tag Reading() => Tag.Create(Id, AccountId, "Reading", "#ABCDEF", 3, null, At(5)).Value;

    private static TagPreset Preset() => TagPreset.Create(50, 10, 20, 3, true, false).Value;

    private static EditTime At(long milliseconds) => EditTime.Create(milliseconds).Value;
}
