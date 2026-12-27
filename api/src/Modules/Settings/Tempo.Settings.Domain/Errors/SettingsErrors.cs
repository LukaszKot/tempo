using Tempo.Settings.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.Errors;

public static class SettingsErrors
{
    public static readonly Error PhaseDurationOutOfRange = new(
        "settings.phaseDuration",
        $"A phase lasts {PhaseDuration.MinMinutes} to {PhaseDuration.MaxMinutes} minutes.");

    public static readonly Error CycleLengthOutOfRange = new(
        "settings.cycleLength",
        $"A cycle has {CycleLength.Min} to {CycleLength.Max} Sessions.");

    public static readonly Error UnknownSound = new(
        "settings.sound",
        $"A sound is one of: {string.Join(", ", Enum.GetNames<Sound>())}.");

    public static readonly Error VolumeOutOfRange = new(
        "settings.volume",
        $"A volume is {PhaseEndSound.MinVolume} to {PhaseEndSound.MaxVolume}.");

    public static readonly Error UnknownAppearance = new(
        "settings.appearance",
        $"An appearance is one of: {string.Join(", ", Enum.GetNames<Appearance>())}.");
}
