using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class TimerSettingsTests
{
    private static readonly TimerSettings Settings = new(
        Given.Minutes(50), Given.Minutes(10), Given.Minutes(15), CycleLength.Create(2).Value, true, false);

    [Theory]
    [InlineData(TimerPhase.Session, 50)]
    [InlineData(TimerPhase.ShortBreak, 10)]
    [InlineData(TimerPhase.LongBreak, 15)]
    public void Each_phase_has_its_own_duration(TimerPhase phase, int minutes) =>
        Assert.Equal(Given.Minutes(minutes), Settings.DurationOf(phase));

    [Theory]
    [InlineData(TimerPhase.Session, false)]
    [InlineData(TimerPhase.ShortBreak, true)]
    [InlineData(TimerPhase.LongBreak, true)]
    public void Breaks_and_Sessions_auto_start_separately(TimerPhase phase, bool autoStarts) =>
        Assert.Equal(autoStarts, Settings.AutoStarts(phase));
}
