using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class PhaseDurationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(91)]
    public void A_duration_outside_1_to_90_minutes_fails(int minutes) =>
        Assert.Equal("timer.phaseDuration", PhaseDuration.Create(minutes).Error.Code);

    [Theory]
    [InlineData(1, 60)]
    [InlineData(90, 5400)]
    public void A_duration_knows_its_seconds(int minutes, int seconds)
    {
        var duration = PhaseDuration.Create(minutes).Value;

        Assert.Equal((minutes, seconds), (duration.Minutes, duration.Seconds));
    }
}
