using Azure.Messaging.ServiceBus;

namespace Tempo.IntegrationTests;

public class ApiServiceBusConsumerTests(ApiWithServiceBusFixture fixture) : IClassFixture<ApiWithServiceBusFixture>
{
    private const string ProbeType = "tempo.probe";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task The_API_consumes_the_integration_events_queue()
    {
        await using var client = new ServiceBusClient(fixture.ServiceBusConnectionString);
        await using var sender = client.CreateSender(ServiceBusFixture.QueueName);
        var messageId = Guid.NewGuid().ToString();

        await sender.SendMessageAsync(
            new ServiceBusMessage("{}") { MessageId = messageId, Subject = ProbeType },
            TestContext.Current.CancellationToken);

        await EventuallyAsync(async () => (await fixture.ApiLogsAsync()).Contains(messageId, StringComparison.Ordinal));
        await using var receiver = client.CreateReceiver(ServiceBusFixture.QueueName);
        await EventuallyAsync(async () =>
            await receiver.PeekMessageAsync(cancellationToken: TestContext.Current.CancellationToken) is null);
    }

    private static async Task EventuallyAsync(Func<Task<bool>> probe)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(Timeout);
        while (!await probe())
        {
            await Task.Delay(TimeSpan.FromMilliseconds(500), timeout.Token);
        }
    }
}
