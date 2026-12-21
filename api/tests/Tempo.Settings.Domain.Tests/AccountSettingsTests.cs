using Tempo.Settings.Domain.Aggregates;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Settings.Domain.Tests;

public class AccountSettingsTests
{
    [Fact]
    public void The_defaults_are_the_specs()
    {
        var accountId = AccountId.Create(Guid.NewGuid()).Value;

        var settings = AccountSettings.CreateDefault(accountId);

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
}
