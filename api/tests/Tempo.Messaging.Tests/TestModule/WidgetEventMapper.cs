using Tempo.Messaging.Outbox;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Messaging;

namespace Tempo.Messaging.Tests.TestModule;

public sealed class WidgetEventMapper : IIntegrationEventMapper<TestDbContext>
{
    public IEnumerable<IIntegrationEvent> Map(IDomainEvent domainEvent) => domainEvent switch
    {
        WidgetCreated created => [new WidgetCreatedEvent(created.WidgetId, created.AccountId)],
        _ => [],
    };
}
