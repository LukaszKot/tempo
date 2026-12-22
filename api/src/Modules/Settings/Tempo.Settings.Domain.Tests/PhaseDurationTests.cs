using Tempo.Settings.Domain.Errors;
using Tempo.Settings.Domain.ValueObjects;

namespace Tempo.Settings.Domain.Tests;

public class PhaseDurationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(91)]
    public void A_duration_outside_1_to_90_minutes_fails(int minutes) =>
        Assert.Equal(SettingsErrors.PhaseDurationOutOfRange, PhaseDuration.Create(minutes).Error);

    [Theory]
    [InlineData(1)]
    [InlineData(90)]
    public void A_duration_at_the_limits_succeeds(int minutes) =>
        Assert.Equal(minutes, PhaseDuration.Create(minutes).Value.Minutes);
}
