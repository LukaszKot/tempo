using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class RemainingTimeTests
{
    private static readonly DateTimeOffset End = Given.Nine.AddMinutes(25);

    [Fact]
    public void The_remaining_time_is_at_least_1_second() =>
        Assert.Equal("timer.remainingTime", RemainingTime.Create(0).Error.Code);

    [Fact]
    public void A_full_phase_has_its_whole_duration_left() =>
        Assert.Equal(Given.Seconds(1500), RemainingTime.Of(Given.Minutes(25)));

    [Theory]
    [InlineData(600, 600)]
    [InlineData(0.001, 1)]
    [InlineData(299.75, 300)]
    public void The_time_until_the_end_rounds_up(double secondsBeforeEnd, int expected) =>
        Assert.Equal(Given.Seconds(expected), RemainingTime.Until(End, End.AddSeconds(-secondsBeforeEnd)));

    [Fact]
    public void An_ended_phase_has_no_remaining_time() =>
        Assert.Throws<InvalidOperationException>(() => RemainingTime.Until(End, End));
}
