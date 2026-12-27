namespace Tempo.Sessions.Contracts;

public sealed record TagRecord(
    Guid Id,
    string Title,
    string Color,
    int Order,
    TagPresetRecord? Preset,
    long UpdatedAt,
    bool Deleted);
