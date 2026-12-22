using Tempo.Sessions.Domain.Errors;
using Tempo.Sessions.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class IdTests
{
    [Fact]
    public void An_empty_tag_id_fails() =>
        Assert.Equal(SessionsErrors.EmptyTagId, TagId.Create(Guid.Empty).Error);

    [Fact]
    public void An_empty_thread_id_fails() =>
        Assert.Equal(SessionsErrors.EmptyThreadId, ThreadId.Create(Guid.Empty).Error);

    [Fact]
    public void New_ids_are_unique()
    {
        Assert.NotEqual(TagId.New(), TagId.New());
        Assert.NotEqual(ThreadId.New(), ThreadId.New());
    }
}
