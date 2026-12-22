using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Domain.ValueObjects;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Domain.Tests;

public class ThreadTests
{
    private static readonly AccountId AccountId = AccountId.Create(Guid.NewGuid()).Value;

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void A_thread_outside_positions_1_to_9_is_not_created(int position) =>
        Assert.Equal(SessionsErrors.ThreadPositionOutOfRange, Thread.Create(AccountId, position, null).Error);

    [Fact]
    public void A_valid_thread_keeps_its_position_and_name()
    {
        var thread = Thread.Create(AccountId, 2, "Spare time").Value;

        Assert.Equal((AccountId, 2, "Spare time", false), (thread.AccountId, thread.Position.Value, thread.Name, thread.IsArchived));
    }
}
