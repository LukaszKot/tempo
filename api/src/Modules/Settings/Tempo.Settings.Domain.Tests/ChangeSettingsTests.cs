using Tempo.Settings.Domain.Aggregates;
using Tempo.Settings.Domain.Errors;
using Tempo.Settings.Domain.ValueObjects;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.Tests;

public class ChangeSettingsTests
{
    private readonly AccountSettings _settings = AccountSettings.CreateDefault(AccountId.Create(Guid.NewGuid()).Value).Value;

    public static TheoryData<SettingsEdit, Error> InvalidEdits => new()
    {
        { new SettingsEdit { SessionMinutes = 91 }, SettingsErrors.PhaseDurationOutOfRange },
        { new SettingsEdit { ShortBreakMinutes = 0 }, SettingsErrors.PhaseDurationOutOfRange },
        { new SettingsEdit { LongBreakMinutes = 91 }, SettingsErrors.PhaseDurationOutOfRange },
        { new SettingsEdit { CycleLength = 11 }, SettingsErrors.CycleLengthOutOfRange },
        { new SettingsEdit { SessionCompleteVolume = 101 }, SettingsErrors.VolumeOutOfRange },
        { new SettingsEdit { BreakCompleteSound = "gong" }, SettingsErrors.UnknownSound },
        { new SettingsEdit { BreakCompleteSound = "1" }, SettingsErrors.UnknownSound },
        { new SettingsEdit { Appearance = "sepia" }, SettingsErrors.UnknownAppearance },
    };

    [Fact]
    public void New_settings_have_the_default_sounds_and_appearance_and_lose_to_any_edit()
    {
        Assert.Equal((Sound.Bell, 70), (_settings.SessionCompleteSound.Sound, _settings.SessionCompleteSound.Volume));
        Assert.Equal((Sound.Chime, 70), (_settings.BreakCompleteSound.Sound, _settings.BreakCompleteSound.Volume));
        Assert.Equal(Appearance.System, _settings.Appearance);
        Assert.Equal(EditTime.Epoch, _settings.UpdatedAt);
    }

    [Fact]
    public void An_edit_changes_every_setting_it_gives()
    {
        var result = _settings.Change(
            new SettingsEdit
            {
                SessionMinutes = 50,
                ShortBreakMinutes = 10,
                LongBreakMinutes = 20,
                CycleLength = 3,
                AutoStartBreaks = true,
                AutoStartSessions = true,
                SessionCompleteSound = "digital",
                SessionCompleteVolume = 10,
                BreakCompleteSound = "none",
                BreakCompleteVolume = 20,
                Appearance = "dark",
            },
            At(5));

        Assert.True(result.IsSuccess);
        Assert.Equal(
            (50, 10, 20, 3, true, true),
            (_settings.SessionDuration.Minutes,
                _settings.ShortBreakDuration.Minutes,
                _settings.LongBreakDuration.Minutes,
                _settings.CycleLength.Value,
                _settings.AutoStartBreaks,
                _settings.AutoStartSessions));
        Assert.Equal(PhaseEndSound.Create(Sound.Digital, 10).Value, _settings.SessionCompleteSound);
        Assert.Equal(PhaseEndSound.Create(Sound.None, 20).Value, _settings.BreakCompleteSound);
        Assert.Equal(Appearance.Dark, _settings.Appearance);
        Assert.Equal(At(5), _settings.UpdatedAt);
    }

    [Fact]
    public void Settings_left_out_of_an_edit_stay_unchanged()
    {
        _settings.Change(new SettingsEdit { SessionMinutes = 50, SessionCompleteSound = "marimba" }, At(1));
        _settings.Change(new SettingsEdit { SessionCompleteVolume = 5 }, At(2));

        Assert.Equal(50, _settings.SessionDuration.Minutes);
        Assert.Equal(PhaseEndSound.Create(Sound.Marimba, 5).Value, _settings.SessionCompleteSound);
        Assert.Equal(4, _settings.CycleLength.Value);
        Assert.False(_settings.TimerSync);
        Assert.False(_settings.ProgressiveCycle);
    }

    [Fact]
    public void An_edit_older_than_the_last_one_changes_nothing()
    {
        _settings.Change(new SettingsEdit { SessionMinutes = 50 }, At(2));

        var result = _settings.Change(new SettingsEdit { SessionMinutes = 15 }, At(1));

        Assert.True(result.IsSuccess);
        Assert.Equal((50, At(2)), (_settings.SessionDuration.Minutes, _settings.UpdatedAt));
    }

    [Fact]
    public void An_edit_made_at_the_same_time_as_the_last_one_wins()
    {
        _settings.Change(new SettingsEdit { SessionMinutes = 50 }, At(2));
        _settings.Change(new SettingsEdit { SessionMinutes = 15 }, At(2));

        Assert.Equal(15, _settings.SessionDuration.Minutes);
    }

    [Theory]
    [MemberData(nameof(InvalidEdits))]
    public void An_invalid_edit_fails_and_changes_nothing(SettingsEdit edit, Error error)
    {
        var result = _settings.Change(edit with { AutoStartBreaks = true }, At(1));

        Assert.Equal(error, result.Error);
        Assert.False(_settings.AutoStartBreaks);
        Assert.Equal(EditTime.Epoch, _settings.UpdatedAt);
    }

    private static EditTime At(long milliseconds) => EditTime.Create(milliseconds).Value;
}
