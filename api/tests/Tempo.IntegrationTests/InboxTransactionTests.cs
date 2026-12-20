using System.Text.Json;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Messaging;
using Tempo.Messaging.Dispatch;
using Tempo.Messaging.Inbox;
using Tempo.Messaging.Tests.TestModule;

namespace Tempo.IntegrationTests;

public class InboxTransactionTests(SqlServerFixture sqlServer) : IClassFixture<SqlServerFixture>
{
    private static readonly Guid AccountId = Guid.NewGuid();

    [Fact]
    public async Task A_duplicate_message_runs_the_handler_once()
    {
        await using var services = await MessagingDatabase.CreateAsync(sqlServer, configureServices: s => s
            .AddIntegrationEventHandler<WidgetCreatedEvent, RecordingHandler, TestDbContext>());
        var message = Message();

        await DispatchAsync(services, message);
        await DispatchAsync(services, message);

        Assert.Single(await services.QueryAsync(c => c.HandledEvents.ToListAsync()));
        Assert.Single(await services.QueryAsync(c => c.Set<InboxMessage>().ToListAsync()));
    }

    [Fact]
    public async Task A_failed_handler_commits_nothing_it_saved()
    {
        await using var services = await MessagingDatabase.CreateAsync(sqlServer, configureServices: s => s
            .AddIntegrationEventHandler<WidgetCreatedEvent, SavingThenFailingHandler, TestDbContext>());

        Assert.Equal(DispatchOutcome.Abandoned, await DispatchAsync(services, Message()));

        Assert.Empty(await services.QueryAsync(c => c.HandledEvents.ToListAsync()));
        Assert.Empty(await services.QueryAsync(c => c.Set<InboxMessage>().ToListAsync()));
    }

    [Fact]
    public async Task A_redelivery_runs_only_the_handler_that_failed()
    {
        await using var services = await MessagingDatabase.CreateAsync(sqlServer, configureServices: s => s
            .AddSingleton<FlakySwitch>()
            .AddIntegrationEventHandler<WidgetCreatedEvent, RecordingHandler, TestDbContext>()
            .AddIntegrationEventHandler<WidgetCreatedEvent, FlakyHandler, TestDbContext>());
        var message = Message();

        Assert.Equal(DispatchOutcome.Abandoned, await DispatchAsync(services, message));
        Assert.Equal(DispatchOutcome.Completed, await DispatchAsync(services, message));

        Assert.Equal(
            [nameof(FlakyHandler), nameof(RecordingHandler)],
            (await services.QueryAsync(c => c.HandledEvents.ToListAsync())).Select(h => h.Handler).Order());
    }

    private static IncomingMessage Message() =>
        new(
            Guid.NewGuid().ToString(),
            WidgetCreatedEvent.EventType,
            AccountId.ToString(),
            JsonSerializer.Serialize(new WidgetCreatedEvent(Guid.NewGuid(), AccountId), JsonSerializerOptions.Web));

    private static Task<DispatchOutcome> DispatchAsync(IServiceProvider services, IncomingMessage message) =>
        services.GetRequiredService<IntegrationEventDispatcher>().DispatchAsync(message, TestContext.Current.CancellationToken);
}
