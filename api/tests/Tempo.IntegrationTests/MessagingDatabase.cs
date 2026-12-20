using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Messaging.Tests.TestModule;

namespace Tempo.IntegrationTests;

internal static class MessagingDatabase
{
    public static async Task<ServiceProvider> CreateAsync(
        SqlServerFixture sqlServer,
        Action<DbContextOptionsBuilder>? configureOptions = null,
        Action<IServiceCollection>? configureServices = null)
    {
        var name = $"messaging_{Guid.NewGuid():N}";
        await using (var connection = new SqlConnection(sqlServer.ConnectionString))
        {
            await connection.OpenAsync(TestContext.Current.CancellationToken);
            await using var command = new SqlCommand($"CREATE DATABASE [{name}];", connection);
            await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }

        var connectionString = new SqlConnectionStringBuilder(sqlServer.ConnectionString) { InitialCatalog = name }.ConnectionString;
        var services = TestModuleServices.Create(
            options =>
            {
                options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
                configureOptions?.Invoke(options);
            },
            configureServices);
        await services.QueryAsync(context => context.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken));

        return services;
    }
}
