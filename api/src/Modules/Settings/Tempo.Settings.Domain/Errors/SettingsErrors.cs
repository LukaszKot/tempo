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
}
