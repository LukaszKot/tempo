using Testcontainers.ServiceBus;

namespace Tempo.IntegrationTests;

public sealed class ServiceBusFixture : IAsyncLifetime
{
    public const string QueueName = "integration-events";

    private readonly ServiceBusContainer _serviceBus =
        new ServiceBusBuilder("mcr.microsoft.com/azure-messaging/servicebus-emulator:2.0.1")
            .WithAcceptLicenseAgreement(true)
            .WithConfig(Path.Combine(AppContext.BaseDirectory, "servicebus-config.json"))
            .Build();

    public string ConnectionString => _serviceBus.GetConnectionString();

    public async ValueTask InitializeAsync() => await _serviceBus.StartAsync();

    public ValueTask DisposeAsync() => _serviceBus.DisposeAsync();
}
