using Microsoft.EntityFrameworkCore;

using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

namespace Tempo.Messaging.Dispatch;

internal sealed class IntegrationEventHandlerRegistration<TEvent, THandler, TContext> : IntegrationEventHandlerRegistration
    where TEvent : IIntegrationEvent<TEvent>
    where THandler : IIntegrationEventHandler<TEvent>
    where TContext : DbContext
{
    internal override string EventType => TEvent.EventType;

    internal override string HandlerName { get; } = typeof(THandler).FullName!;

    internal override object? Read(string payload) => throw new NotImplementedException();

    internal override Task<Result> HandleAsync(
        IServiceProvider services,
        Guid messageId,
        object integrationEvent,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
