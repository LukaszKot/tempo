using DotNet.Testcontainers.Builders;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Settings.Domain.ValueObjects;
using Tempo.Settings.Infrastructure.Persistence;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.IntegrationTests;

// Runs the migrations image, as caj-tempo-migrate does (ADR-0003), against
// SQL Server in Docker. One fresh database per test.
public class DatabaseMigrationTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    [Fact]
    public async Task Migrate_grants_the_API_identity_read_and_write_only()
    {
        var connectionString = await CreateDatabaseAsync("with_api_user", "CREATE USER [id-tempo-api] WITHOUT LOGIN;");

        Assert.Equal(0, await RunMigrationsAsync(fixture.NetworkConnectionString("with_api_user")));

        Assert.True(await HasAppliedMigrationsAsync(connectionString));
        Assert.Equal(1, await ScalarAsync(connectionString, "SELECT IS_ROLEMEMBER(N'db_datareader', N'id-tempo-api')"));
        Assert.Equal(1, await ScalarAsync(connectionString, "SELECT IS_ROLEMEMBER(N'db_datawriter', N'id-tempo-api')"));
        Assert.Equal(0, await ScalarAsync(connectionString, "SELECT IS_ROLEMEMBER(N'db_owner', N'id-tempo-api')"));
    }

    // Local and test databases have no id-tempo-api user.
    [Fact]
    public async Task Migrate_applies_without_the_API_identity()
    {
        var connectionString = await CreateDatabaseAsync("without_api_user");

        Assert.Equal(0, await RunMigrationsAsync(fixture.NetworkConnectionString("without_api_user")));

        Assert.True(await HasAppliedMigrationsAsync(connectionString));
    }

    // CI runs the job before every rollout, mostly with nothing new to apply.
    [Fact]
    public async Task Migrate_twice_succeeds()
    {
        var connectionString = await CreateDatabaseAsync("twice", "CREATE USER [id-tempo-api] WITHOUT LOGIN;");

        Assert.Equal(0, await RunMigrationsAsync(fixture.NetworkConnectionString("twice")));
        var applied = await ScalarAsync(connectionString, "SELECT COUNT(*) FROM [timer].[__EFMigrationsHistory]");
        Assert.Equal(0, await RunMigrationsAsync(fixture.NetworkConnectionString("twice")));

        Assert.Equal(applied, await ScalarAsync(connectionString, "SELECT COUNT(*) FROM [timer].[__EFMigrationsHistory]"));
    }

    // CI stops the rollout on a failed execution, which needs a non-zero exit.
    [Fact]
    public async Task Migrate_exits_non_zero_when_it_cannot_migrate()
    {
        await CreateDatabaseAsync("wrong_password");
        var connectionString = new SqlConnectionStringBuilder(fixture.NetworkConnectionString("wrong_password"))
        {
            Password = "not-the-password",
        }.ConnectionString;

        Assert.NotEqual(0, await RunMigrationsAsync(connectionString));
    }

    [Fact]
    public async Task Migrate_gives_settings_created_before_sync_their_defaults()
    {
        var accountId = AccountId.Create(Guid.NewGuid()).Value;
        var connectionString = await CreateDatabaseAsync("before_sync");
        await using var services = ModuleServices.Create(connectionString);
        await using var scope = services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<AccountContext>().Set(accountId);
        var settings = scope.ServiceProvider.GetRequiredService<SettingsDbContext>();
        await settings.GetService<IMigrator>().MigrateAsync("20261221145111_InitialCreate", TestContext.Current.CancellationToken);
        await ExecuteAsync(
            connectionString,
            $"INSERT INTO settings.AccountSettings VALUES ('{accountId}', 50, 5, 30, 4, 0, 0, 0, 0)");

        Assert.Equal(0, await RunMigrationsAsync(fixture.NetworkConnectionString("before_sync")));

        var upgraded = await settings.Settings.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(50, upgraded.SessionDuration.Minutes);
        Assert.Equal(PhaseEndSound.SessionCompleteDefault, upgraded.SessionCompleteSound);
        Assert.Equal(PhaseEndSound.BreakCompleteDefault, upgraded.BreakCompleteSound);
        Assert.Equal(Appearance.System, upgraded.Appearance);
        Assert.Equal(EditTime.Epoch, upgraded.UpdatedAt);
    }

    private async Task<long> RunMigrationsAsync(string connectionString)
    {
        await using var migrations = new ContainerBuilder(fixture.MigrationsImage)
            .WithNetwork(fixture.Network)
            .WithEnvironment("ConnectionStrings__Tempo", connectionString)
            .Build();

        await migrations.StartAsync(TestContext.Current.CancellationToken);
        var exitCode = await migrations.GetExitCodeAsync(TestContext.Current.CancellationToken);

        // Shown when a test fails, so CI says why the image did.
        var (stdout, stderr) = await migrations.GetLogsAsync(ct: TestContext.Current.CancellationToken);
        TestContext.Current.TestOutputHelper?.WriteLine($"Exit code {exitCode}\n{stdout}\n{stderr}");

        return exitCode;
    }

    private async Task<string> CreateDatabaseAsync(string name, string? setup = null)
    {
        await ExecuteAsync(fixture.ConnectionString, $"CREATE DATABASE [{name}];");

        var connectionString = new SqlConnectionStringBuilder(fixture.ConnectionString) { InitialCatalog = name }.ConnectionString;
        if (setup is not null)
        {
            await ExecuteAsync(connectionString, setup);
        }

        return connectionString;
    }

    private static async Task<bool> HasAppliedMigrationsAsync(string connectionString) =>
        await ScalarAsync(connectionString, "SELECT COUNT(*) FROM [timer].[__EFMigrationsHistory]") > 0;

    private static async Task<int> ScalarAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);

        return Convert.ToInt32(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }
}
