using Tempo.SharedKernel.Domain;

namespace Tempo.Messaging.Tests.TestModule;

public sealed class Widget : AggregateRoot<Guid>
{
    private Widget(Guid id, Guid accountId)
        : base(id) => AccountId = accountId;

    public Guid AccountId { get; private set; }

    public static Widget Create(Guid accountId, DateTimeOffset occurredAt)
    {
        var widget = new Widget(Guid.NewGuid(), accountId);
        widget.Raise(new WidgetCreated(widget.Id, accountId, occurredAt));

        return widget;
    }

    public void Polish(DateTimeOffset occurredAt) => Raise(new WidgetPolished(Id, occurredAt));
}

public sealed record WidgetCreated(Guid WidgetId, Guid AccountId, DateTimeOffset OccurredAt) : IDomainEvent;

public sealed record WidgetPolished(Guid WidgetId, DateTimeOffset OccurredAt) : IDomainEvent;
