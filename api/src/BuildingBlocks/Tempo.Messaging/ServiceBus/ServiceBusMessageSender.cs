using Azure.Messaging.ServiceBus;

using Tempo.Messaging.Outbox;

namespace Tempo.Messaging.ServiceBus;

internal sealed class ServiceBusMessageSender(ServiceBusClient client, ServiceBusOptions options)
    : IMessageSender, IAsyncDisposable
{
    private readonly ServiceBusSender _sender = client.CreateSender(options.QueueName);

    public Task SendAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        var serviceBusMessage = new ServiceBusMessage(BinaryData.FromString(message.Payload))
        {
            MessageId = message.Id.ToString(),
            Subject = message.Type,
            ContentType = ServiceBusProperties.JsonContentType,
        };
        if (message.AccountId is { } accountId)
        {
            serviceBusMessage.ApplicationProperties[ServiceBusProperties.AccountId] = accountId.ToString();
        }

        return _sender.SendMessageAsync(serviceBusMessage, cancellationToken);
    }

    public ValueTask DisposeAsync() => _sender.DisposeAsync();
}
