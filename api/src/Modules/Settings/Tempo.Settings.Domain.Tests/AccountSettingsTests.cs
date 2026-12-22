using Tempo.Settings.Domain.Aggregates;
using Tempo.Settings.Domain.Errors;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.Tests;

public class AccountSettingsTests
{
    [Fact]
    public void The_defaults_are_the_specs()
    {
        var accountId = AccountId.Create(Guid.NewGuid()).Value;

        var settings = AccountSettings.CreateDefault(accountId).Value;

        Assert.Equal(accountId, settings.Id);
        Assert.Equal(25, settings.SessionDuration.Minutes);
        Assert.Equal(5, settings.ShortBreakDuration.Minutes);
        Assert.Equal(30, settings.LongBreakDuration.Minutes);
        Assert.Equal(4, settings.CycleLength.Value);
        Assert.False(settings.AutoStartBreaks);
        Assert.False(settings.AutoStartSessions);
        Assert.False(settings.TimerSync);
        Assert.False(settings.ProgressiveCycle);
    }

    [Theory]
    [InlineData(0, 5, 30, 4)]
    [InlineData(25, 91, 30, 4)]
    [InlineData(25, 5, 0, 4)]
    public void Settings_with_a_duration_outside_1_to_90_minutes_are_not_created(int session, int shortBreak, int longBreak, int cycle) =>
        Assert.Equal(SettingsErrors.PhaseDurationOutOfRange, Create(session, shortBreak, longBreak, cycle).Error);

    [Fact]
    public void Settings_with_a_cycle_outside_1_to_10_are_not_created() =>
        Assert.Equal(SettingsErrors.CycleLengthOutOfRange, Create(25, 5, 30, 11).Error);

    private static Result<AccountSettings> Create(int session, int shortBreak, int longBreak, int cycle) =>
        AccountSettings.Create(AccountId.Create(Guid.NewGuid()).Value, session, shortBreak, longBreak, cycle, false, false, false, false);
}
