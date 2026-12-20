namespace Tempo.Messaging.Dispatch;

public sealed class IntegrationEventDispatcher
{
    public Task<DispatchOutcome> DispatchAsync(IncomingMessage message, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
