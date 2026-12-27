using Mediator;

using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Contracts;

public sealed record GetTagChangesQuery(string? Since) : IQuery<Result<TagChanges>>;
