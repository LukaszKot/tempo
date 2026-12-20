using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Messaging;

public interface IIntegrationEventHandler<in TEvent>
    where TEvent : IIntegrationEvent
{
    Task<Result> HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken);
}
