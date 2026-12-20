using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

namespace Tempo.Messaging.Tests.TestModule;

public sealed class RecordingHandler(TestDbContext context, AccountContext account)
    : IIntegrationEventHandler<WidgetCreatedEvent>
{
    public Task<Result> HandleAsync(WidgetCreatedEvent integrationEvent, CancellationToken cancellationToken) =>
        Record(context, account, nameof(RecordingHandler), integrationEvent);

    internal static Task<Result> Record(TestDbContext context, AccountContext account, string handler, WidgetCreatedEvent integrationEvent)
    {
        context.HandledEvents.Add(new HandledEvent(Guid.NewGuid(), handler, integrationEvent.WidgetId, account.Current?.Value));
        return Task.FromResult(Result.Success());
    }
}

public sealed class SecondRecordingHandler(TestDbContext context, AccountContext account)
    : IIntegrationEventHandler<WidgetCreatedEvent>
{
    public Task<Result> HandleAsync(WidgetCreatedEvent integrationEvent, CancellationToken cancellationToken) =>
        RecordingHandler.Record(context, account, nameof(SecondRecordingHandler), integrationEvent);
}

public sealed class FailingHandler : IIntegrationEventHandler<WidgetCreatedEvent>
{
    public static readonly Error Failure = new("test.failed", "The handler failed.");

    public Task<Result> HandleAsync(WidgetCreatedEvent integrationEvent, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Failure(Failure));
}

public sealed class ThrowingHandler : IIntegrationEventHandler<WidgetCreatedEvent>
{
    public Task<Result> HandleAsync(WidgetCreatedEvent integrationEvent, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("The handler threw.");
}

public sealed class FlakySwitch
{
    public bool FailNext { get; set; } = true;
}

public sealed class FlakyHandler(TestDbContext context, AccountContext account, FlakySwitch flaky)
    : IIntegrationEventHandler<WidgetCreatedEvent>
{
    public Task<Result> HandleAsync(WidgetCreatedEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (flaky.FailNext)
        {
            flaky.FailNext = false;
            return Task.FromResult(Result.Failure(FailingHandler.Failure));
        }

        return RecordingHandler.Record(context, account, nameof(FlakyHandler), integrationEvent);
    }
}

public sealed class SavingThenFailingHandler(TestDbContext context, AccountContext account)
    : IIntegrationEventHandler<WidgetCreatedEvent>
{
    public async Task<Result> HandleAsync(WidgetCreatedEvent integrationEvent, CancellationToken cancellationToken)
    {
        await RecordingHandler.Record(context, account, nameof(SavingThenFailingHandler), integrationEvent);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Failure(FailingHandler.Failure);
    }
}
