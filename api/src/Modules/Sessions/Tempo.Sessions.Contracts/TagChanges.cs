namespace Tempo.Sessions.Contracts;

public sealed record TagChanges(string Cursor, IReadOnlyList<TagRecord> Tags);
