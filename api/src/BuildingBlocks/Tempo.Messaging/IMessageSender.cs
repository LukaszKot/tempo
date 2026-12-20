using Tempo.Messaging.Outbox;

namespace Tempo.Messaging;

public interface IMessageSender
{
    Task SendAsync(OutboxMessage message, CancellationToken cancellationToken);
}
