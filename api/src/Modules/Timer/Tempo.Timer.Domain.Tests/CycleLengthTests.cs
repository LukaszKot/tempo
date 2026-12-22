using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class CycleLengthTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void A_cycle_length_outside_1_to_10_fails(int value) =>
        Assert.Equal("timer.cycleLength", CycleLength.Create(value).Error.Code);

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void A_cycle_length_at_the_limits_succeeds(int value) =>
        Assert.Equal(value, CycleLength.Create(value).Value.Value);
}
