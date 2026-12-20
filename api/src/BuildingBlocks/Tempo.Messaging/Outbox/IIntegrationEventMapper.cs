using Microsoft.EntityFrameworkCore;

using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Messaging;

namespace Tempo.Messaging.Outbox;

public interface IIntegrationEventMapper<TContext>
    where TContext : DbContext
{
    IEnumerable<IIntegrationEvent> Map(IDomainEvent domainEvent);
}
