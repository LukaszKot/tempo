using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Tempo.Messaging;
using Tempo.Messaging.Inbox;
using Tempo.Messaging.Outbox;
using Tempo.Messaging.Tests.TestModule;

namespace Tempo.IntegrationTests;

public class ServiceBusEndToEndTests(SqlServerFixture sqlServer, ServiceBusFixture serviceBus)
    : IClassFixture<SqlServerFixture>, IClassFixture<ServiceBusFixture>
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task A_saved_change_reaches_the_handler_through_Service_Bus_under_its_account()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ServiceBus:ConnectionString"] = serviceBus.ConnectionString,
                ["ServiceBus:QueueName"] = ServiceBusFixture.QueueName,
            })
            .Build();
        await using var services = await MessagingDatabase.CreateAsync(sqlServer, configureServices: s => s
            .AddTempoMessaging(configuration)
            .AddIntegrationEventHandler<WidgetCreatedEvent, RecordingHandler, TestDbContext>());
        var hostedServices = services.GetServices<IHostedService>().ToArray();
        foreach (var hostedService in hostedServices)
        {
            await hostedService.StartAsync(TestContext.Current.CancellationToken);
        }

        try
        {
            var accountId = Guid.NewGuid();
            var widget = await services.SaveWidgetAsync(accountId, DateTimeOffset.UtcNow);

            var handled = await EventuallyAsync(() => services.QueryAsync(c => c.HandledEvents.SingleOrDefaultAsync()));

            Assert.Equal(widget.Id, handled.WidgetId);
            Assert.Equal(accountId, handled.AccountId);
            await EventuallyAsync(() => services.QueryAsync(c => c.Set<OutboxMessage>().SingleOrDefaultAsync(message => message.SentAt != null)));
            Assert.Single(await services.QueryAsync(c => c.Set<InboxMessage>().ToListAsync()));
        }
        finally
        {
            foreach (var hostedService in hostedServices)
            {
                await hostedService.StopAsync(CancellationToken.None);
            }
        }
    }

    private static async Task<T> EventuallyAsync<T>(Func<Task<T?>> probe)
        where T : class
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(Timeout);
        while (true)
        {
            if (await probe() is { } value)
            {
                return value;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250), timeout.Token);
        }
    }
}
