using Tempo.Sessions.Domain.Errors;
using Tempo.Sessions.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class ThreadPositionTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void A_position_outside_1_to_9_fails(int value) =>
        Assert.Equal(SessionsErrors.ThreadPositionOutOfRange, ThreadPosition.Create(value).Error);

    [Theory]
    [InlineData(1)]
    [InlineData(9)]
    public void A_position_at_the_limits_succeeds(int value) =>
        Assert.Equal(value, ThreadPosition.Create(value).Value.Value);
}
