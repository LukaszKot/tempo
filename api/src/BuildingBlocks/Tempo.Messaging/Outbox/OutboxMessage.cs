using System.Text.Json;

using Tempo.SharedKernel.Messaging;

namespace Tempo.Messaging.Outbox;

public sealed class OutboxMessage
{
    private OutboxMessage(Guid id, string type, string payload, Guid? accountId, DateTimeOffset occurredAt)
    {
        Id = id;
        Type = type;
        Payload = payload;
        AccountId = accountId;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; private set; }

    public string Type { get; private set; }

    public string Payload { get; private set; }

    public Guid? AccountId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? SentAt { get; private set; }

    public int Attempts { get; private set; }

    internal static OutboxMessage From(IIntegrationEvent integrationEvent, DateTimeOffset occurredAt)
    {
        var eventType = integrationEvent.GetType();

        return new OutboxMessage(
            Guid.CreateVersion7(occurredAt),
            IntegrationEventTypes.NameOf(eventType),
            JsonSerializer.Serialize(integrationEvent, eventType, IntegrationEventTypes.JsonOptions),
            integrationEvent.AccountId,
            occurredAt);
    }

    internal void MarkSent(DateTimeOffset sentAt)
    {
        Attempts++;
        SentAt = sentAt;
    }

    internal void RecordFailedAttempt() => Attempts++;
}
