using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;

using Microsoft.Data.SqlClient;

using Testcontainers.MsSql;

namespace Tempo.IntegrationTests;

// SQL Server and the migrations image built from its Dockerfile, on one
// Docker network, so the image runs exactly as caj-tempo-migrate does in
// Azure (ADR-0003).
public sealed class SqlServerFixture : IAsyncLifetime
{
    private const string SqlServerAlias = "sql";

    private readonly INetwork network;
    private readonly MsSqlContainer sqlServer;

    public SqlServerFixture()
    {
        network = new NetworkBuilder().Build();
        sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithNetwork(network)
            .WithNetworkAliases(SqlServerAlias)
            .Build();
        // The Dockerfile's build context is api/.
        MigrationsImage = new ImageFromDockerfileBuilder()
            .WithDockerfileDirectory(CommonDirectoryPath.GetGitDirectory(), "api")
            .WithDockerfile("src/Hosts/Tempo.Migrations/Dockerfile")
            .Build();
    }

    public INetwork Network => network;

    public IFutureDockerImage MigrationsImage { get; }

    // For the tests, from the host.
    public string ConnectionString => sqlServer.GetConnectionString();

    // For a container on the network.
    public string NetworkConnectionString(string database) =>
        new SqlConnectionStringBuilder(sqlServer.GetConnectionString())
        {
            DataSource = $"{SqlServerAlias},{MsSqlBuilder.MsSqlPort}",
            InitialCatalog = database,
        }.ConnectionString;

    public async Task<string> CreateMigratedDatabaseAsync(string name)
    {
        await using (var connection = new SqlConnection(ConnectionString))
        {
            await connection.OpenAsync();
            await using var command = new SqlCommand($"CREATE DATABASE [{name}];", connection);
            await command.ExecuteNonQueryAsync();
        }

        await using var migrations = new ContainerBuilder(MigrationsImage)
            .WithNetwork(network)
            .WithEnvironment("ConnectionStrings__Tempo", NetworkConnectionString(name))
            .Build();
        await migrations.StartAsync();
        if (await migrations.GetExitCodeAsync() != 0)
        {
            var (stdout, stderr) = await migrations.GetLogsAsync();
            throw new InvalidOperationException($"The migrations image failed.\n{stdout}\n{stderr}");
        }

        return new SqlConnectionStringBuilder(ConnectionString) { InitialCatalog = name }.ConnectionString;
    }

    public async ValueTask InitializeAsync()
    {
        await network.CreateAsync();
        await Task.WhenAll(sqlServer.StartAsync(), MigrationsImage.CreateAsync());
    }

    public async ValueTask DisposeAsync()
    {
        await sqlServer.DisposeAsync();
        await MigrationsImage.DisposeAsync();
        await network.DisposeAsync();
    }
}
