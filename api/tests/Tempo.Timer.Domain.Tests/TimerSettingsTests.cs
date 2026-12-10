using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class TimerSettingsTests
{
    [Theory]
    [InlineData(0, 5, 30, 4, "timer.settings.sessionMinutes")]
    [InlineData(91, 5, 30, 4, "timer.settings.sessionMinutes")]
    [InlineData(25, 0, 30, 4, "timer.settings.shortBreakMinutes")]
    [InlineData(25, 91, 30, 4, "timer.settings.shortBreakMinutes")]
    [InlineData(25, 5, 0, 4, "timer.settings.longBreakMinutes")]
    [InlineData(25, 5, 91, 4, "timer.settings.longBreakMinutes")]
    [InlineData(25, 5, 30, 0, "timer.settings.cycleLength")]
    [InlineData(25, 5, 30, 11, "timer.settings.cycleLength")]
    public void Settings_out_of_range_fail(int session, int shortBreak, int longBreak, int cycleLength, string code)
    {
        var result = TimerSettings.Create(session, shortBreak, longBreak, cycleLength, false, false);

        Assert.True(result.IsFailure);
        Assert.Equal(code, result.Error.Code);
    }

    [Theory]
    [InlineData(1, 1, 1, 1)]
    [InlineData(90, 90, 90, 10)]
    public void Settings_at_the_limits_succeed(int session, int shortBreak, int longBreak, int cycleLength)
    {
        var result = TimerSettings.Create(session, shortBreak, longBreak, cycleLength, true, false);

        Assert.Equal(
            (session, shortBreak, longBreak, cycleLength, true, false),
            (result.Value.SessionMinutes, result.Value.ShortBreakMinutes, result.Value.LongBreakMinutes,
                result.Value.CycleLength, result.Value.AutoStartBreaks, result.Value.AutoStartSessions));
    }
}
