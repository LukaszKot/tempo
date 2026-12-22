using Tempo.Accounts.Contracts;
using Tempo.Accounts.Domain.Events;
using Tempo.Accounts.Infrastructure.Persistence;
using Tempo.Messaging.Outbox;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Messaging;

namespace Tempo.Accounts.Infrastructure;

internal sealed class AccountEventMapper : IIntegrationEventMapper<AccountsDbContext>
{
    public IEnumerable<IIntegrationEvent> Map(IDomainEvent domainEvent) => domainEvent switch
    {
        AccountCreated created => [new AccountCreatedEvent(created.AccountId.Value, created.OccurredAt)],
        _ => [],
    };
}
