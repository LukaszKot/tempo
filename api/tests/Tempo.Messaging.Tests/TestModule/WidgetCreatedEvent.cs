using Tempo.SharedKernel.Messaging;

namespace Tempo.Messaging.Tests.TestModule;

public sealed record WidgetCreatedEvent(Guid WidgetId, Guid OwnerId) : IIntegrationEvent<WidgetCreatedEvent>
{
    public static string EventType => "test.widget-created";

    Guid? IIntegrationEvent.AccountId => OwnerId;
}
