using Tempo.Settings.Domain.Errors;
using Tempo.Settings.Domain.ValueObjects;

namespace Tempo.Settings.Domain.Tests;

public class PhaseEndSoundTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void A_volume_from_0_to_100_is_kept(int volume)
    {
        var sound = PhaseEndSound.Create(Sound.Marimba, volume).Value;

        Assert.Equal((Sound.Marimba, volume), (sound.Sound, sound.Volume));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void A_volume_outside_0_to_100_is_not_created(int volume) =>
        Assert.Equal(SettingsErrors.VolumeOutOfRange, PhaseEndSound.Create(Sound.Bell, volume).Error);
}
