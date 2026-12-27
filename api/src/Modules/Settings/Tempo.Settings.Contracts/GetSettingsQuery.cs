using Mediator;

using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Contracts;

public sealed record GetSettingsQuery : IQuery<Result<SettingsRecord>>;
