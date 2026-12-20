using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;

using Testcontainers.MsSql;
using Testcontainers.ServiceBus;

namespace Tempo.IntegrationTests;

public sealed class ApiWithServiceBusFixture : IAsyncLifetime
{
    private const string ServiceBusAlias = "servicebus";
    private const string SqlServerAlias = "sql";
    private const int ApiPort = 8080;

    private readonly INetwork _network;
    private readonly MsSqlContainer _sqlServer;
    private readonly ServiceBusContainer _serviceBus;
    private readonly IFutureDockerImage _apiImage;
    private IContainer? _api;

    public ApiWithServiceBusFixture()
    {
        _network = new NetworkBuilder().Build();
        _sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithNetwork(_network)
            .WithNetworkAliases(SqlServerAlias)
            .Build();
        _serviceBus = new ServiceBusBuilder("mcr.microsoft.com/azure-messaging/servicebus-emulator:2.0.1")
            .WithAcceptLicenseAgreement(true)
            .WithConfig(Path.Combine(AppContext.BaseDirectory, "servicebus-config.json"))
            .WithMsSqlContainer(_network, _sqlServer, SqlServerAlias, MsSqlBuilder.DefaultPassword)
            .WithNetworkAliases(ServiceBusAlias)
            .Build();
        _apiImage = new ImageFromDockerfileBuilder()
            .WithDockerfileDirectory(CommonDirectoryPath.GetGitDirectory(), "api")
            .WithDockerfile("src/Hosts/Tempo.Api/Dockerfile")
            .Build();
    }

    public string ServiceBusConnectionString => _serviceBus.GetConnectionString();

    public async Task<string> ApiLogsAsync()
    {
        var (stdout, _) = await _api!.GetLogsAsync(ct: TestContext.Current.CancellationToken);

        return stdout;
    }

    public async ValueTask InitializeAsync()
    {
        await _network.CreateAsync();
        await Task.WhenAll(_serviceBus.StartAsync(), _apiImage.CreateAsync());

        _api = new ContainerBuilder(_apiImage)
            .WithNetwork(_network)
            .WithPortBinding(ApiPort, true)
            .WithEnvironment(
                "ServiceBus__ConnectionString",
                $"Endpoint=sb://{ServiceBusAlias};SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;")
            .WithEnvironment("ServiceBus__QueueName", ServiceBusFixture.QueueName)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r =>
                r.ForPort(ApiPort).ForPath("/health")))
            .Build();
        await _api.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_api is not null)
        {
            await _api.DisposeAsync();
        }

        await _serviceBus.DisposeAsync();
        await _sqlServer.DisposeAsync();
        await _apiImage.DisposeAsync();
        await _network.DisposeAsync();
    }
}
