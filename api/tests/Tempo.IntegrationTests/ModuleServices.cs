using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Accounts.Infrastructure;
using Tempo.Accounts.Infrastructure.Persistence;
using Tempo.Sessions.Infrastructure;
using Tempo.Sessions.Infrastructure.Persistence;
using Tempo.Settings.Infrastructure;
using Tempo.Settings.Infrastructure.Persistence;
using Tempo.Timer.Infrastructure;
using Tempo.Timer.Infrastructure.Persistence;

namespace Tempo.IntegrationTests;

public static class ModuleServices
{
    public static readonly Type[] DbContexts =
        [typeof(TimerDbContext), typeof(AccountsDbContext), typeof(SettingsDbContext), typeof(SessionsDbContext)];

    public static ServiceProvider Create(string connectionString)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Tempo"] = connectionString })
            .Build();

        return new ServiceCollection()
            .AddLogging()
            .AddTimerModule(configuration)
            .AddAccountsModule(configuration)
            .AddSettingsModule(configuration)
            .AddSessionsModule(configuration)
            .BuildServiceProvider();
    }
}
