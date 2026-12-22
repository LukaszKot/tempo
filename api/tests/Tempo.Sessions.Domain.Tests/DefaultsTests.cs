using Tempo.Sessions.Domain.Aggregates;
using Tempo.SharedKernel.Domain.ValueObjects;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Domain.Tests;

public class DefaultsTests
{
    private static readonly AccountId AccountId = AccountId.Create(Guid.NewGuid()).Value;

    [Fact]
    public void The_default_tags_are_Work_Personal_and_Study()
    {
        var tags = Tag.Defaults(AccountId).Value;

        Assert.Equal(
            [("Work", "#1E88E5", 0), ("Personal", "#43A047", 1), ("Study", "#FB8C00", 2)],
            tags.Select(tag => (tag.Title.Value, tag.Color.Value, tag.Order)));
        Assert.All(tags, tag => Assert.Equal(AccountId, tag.AccountId));
        Assert.Equal(3, tags.Select(tag => tag.Id).Distinct().Count());
    }

    [Fact]
    public void The_default_thread_is_thread_1_unnamed_and_active()
    {
        var thread = Thread.Default(AccountId).Value;

        Assert.Equal(AccountId, thread.AccountId);
        Assert.Equal(1, thread.Position.Value);
        Assert.Null(thread.Name);
        Assert.False(thread.IsArchived);
    }
}
