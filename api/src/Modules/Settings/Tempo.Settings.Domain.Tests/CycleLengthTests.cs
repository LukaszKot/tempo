using Tempo.Settings.Domain.Errors;
using Tempo.Settings.Domain.ValueObjects;

namespace Tempo.Settings.Domain.Tests;

public class CycleLengthTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void A_cycle_length_outside_1_to_10_fails(int value) =>
        Assert.Equal(SettingsErrors.CycleLengthOutOfRange, CycleLength.Create(value).Error);

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void A_cycle_length_at_the_limits_succeeds(int value) =>
        Assert.Equal(value, CycleLength.Create(value).Value.Value);
}
