using Tempo.Accounts.Contracts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Application;

public sealed class CreateDefaultTagsAndThread : IIntegrationEventHandler<AccountCreatedEvent>
{
    public Task<Result> HandleAsync(AccountCreatedEvent integrationEvent, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());
}
