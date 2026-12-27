using Mediator;

using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Contracts;

public sealed record PushTagChangesCommand(IReadOnlyList<TagRecord> Tags) : ICommand<Result>;
