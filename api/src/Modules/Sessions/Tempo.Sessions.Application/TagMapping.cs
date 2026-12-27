using Tempo.Sessions.Contracts;
using Tempo.Sessions.Domain.Aggregates;
using Tempo.Sessions.Domain.ValueObjects;

namespace Tempo.Sessions.Application;

internal static class TagMapping
{
    public static TagRecord ToRecord(this Tag tag) => new(
        tag.Id.Value,
        tag.Title.Value,
        tag.Color.Value,
        tag.Order,
        tag.Preset?.ToRecord(),
        tag.UpdatedAt.UnixMilliseconds,
        tag.IsDeleted);

    private static TagPresetRecord ToRecord(this TagPreset preset) => new(
        preset.SessionDuration.Minutes,
        preset.ShortBreakDuration.Minutes,
        preset.LongBreakDuration.Minutes,
        preset.CycleLength.Value,
        preset.AutoStartBreaks,
        preset.AutoStartSessions);
}
