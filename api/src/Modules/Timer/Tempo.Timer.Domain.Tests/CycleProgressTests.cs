using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class CycleProgressTests
{
    private static CycleLength Length(int value) => CycleLength.Create(value).Value;

    [Fact]
    public void The_Session_number_starts_at_1() =>
        Assert.Equal("timer.cycleProgress", CycleProgress.Create(0).Error.Code);

    [Fact]
    public void First_is_Session_1()
    {
        Assert.Equal(Given.Progress(1), CycleProgress.First);
        Assert.True(CycleProgress.First.IsFirst);
        Assert.False(Given.Progress(2).IsFirst);
    }

    [Fact]
    public void Next_and_Previous_step_by_one()
    {
        Assert.Equal(Given.Progress(3), Given.Progress(2).Next());
        Assert.Equal(Given.Progress(1), Given.Progress(2).Previous());
    }

    [Fact]
    public void Session_1_has_no_previous_Session() =>
        Assert.Throws<InvalidOperationException>(() => CycleProgress.First.Previous());

    [Theory]
    [InlineData(3, 4, false, false)]
    [InlineData(4, 4, true, false)]
    [InlineData(5, 4, true, true)]
    public void Progress_compares_with_the_cycle_length(int progress, int length, bool completes, bool exceeds) =>
        Assert.Equal(
            (completes, exceeds),
            (Given.Progress(progress).Completes(Length(length)), Given.Progress(progress).Exceeds(Length(length))));
}
