using Tempo.Accounts.Contracts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Application;

public sealed class CreateDefaultSettings : IIntegrationEventHandler<AccountCreatedEvent>
{
    public Task<Result> HandleAsync(AccountCreatedEvent integrationEvent, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());
}
