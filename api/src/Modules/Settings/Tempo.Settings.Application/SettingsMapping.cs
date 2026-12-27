using Tempo.Settings.Contracts;
using Tempo.Settings.Domain.Aggregates;

namespace Tempo.Settings.Application;

internal static class SettingsMapping
{
    public static SettingsRecord ToRecord(this AccountSettings settings) => new(
        settings.SessionDuration.Minutes,
        settings.ShortBreakDuration.Minutes,
        settings.LongBreakDuration.Minutes,
        settings.CycleLength.Value,
        settings.AutoStartBreaks,
        settings.AutoStartSessions,
        Name(settings.SessionCompleteSound.Sound),
        settings.SessionCompleteSound.Volume,
        Name(settings.BreakCompleteSound.Sound),
        settings.BreakCompleteSound.Volume,
        Name(settings.Appearance),
        settings.UpdatedAt.UnixMilliseconds);

    private static string Name(Enum choice) => choice.ToString().ToLowerInvariant();
}
