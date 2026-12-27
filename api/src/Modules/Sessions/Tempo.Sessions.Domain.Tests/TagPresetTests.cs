using Tempo.Sessions.Domain.Errors;
using Tempo.Sessions.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Tests;

public class TagPresetTests
{
    [Fact]
    public void A_preset_keeps_its_durations_cycle_and_auto_start()
    {
        var preset = TagPreset.Create(50, 10, 20, 3, true, false).Value;

        Assert.Equal(
            (50, 10, 20, 3, true, false),
            (preset.SessionDuration.Minutes,
                preset.ShortBreakDuration.Minutes,
                preset.LongBreakDuration.Minutes,
                preset.CycleLength.Value,
                preset.AutoStartBreaks,
                preset.AutoStartSessions));
    }

    [Theory]
    [InlineData(0, 5, 30)]
    [InlineData(25, 91, 30)]
    [InlineData(25, 5, 0)]
    public void A_preset_with_a_duration_outside_1_to_90_minutes_is_not_created(int session, int shortBreak, int longBreak) =>
        Assert.Equal(
            SessionsErrors.PhaseDurationOutOfRange,
            TagPreset.Create(session, shortBreak, longBreak, 4, false, false).Error);

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void A_preset_with_a_cycle_outside_1_to_10_is_not_created(int cycle) =>
        Assert.Equal(SessionsErrors.CycleLengthOutOfRange, TagPreset.Create(25, 5, 30, cycle, false, false).Error);
}
