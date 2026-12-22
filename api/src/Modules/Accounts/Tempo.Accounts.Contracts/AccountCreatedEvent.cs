using Tempo.SharedKernel.Messaging;

namespace Tempo.Accounts.Contracts;

public sealed record AccountCreatedEvent(Guid AccountId, DateTimeOffset OccurredAt) : IIntegrationEvent<AccountCreatedEvent>
{
    public static string EventType => "accounts.account-created";

    Guid? IIntegrationEvent.AccountId => AccountId;
}
