using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Accounts.Infrastructure.Persistence;
using Tempo.Sessions.Infrastructure.Persistence;
using Tempo.Settings.Infrastructure.Persistence;
using Tempo.Timer.Infrastructure.Persistence;

namespace Tempo.Migrations;

// Applies every module's migrations, in order (ADR-0003).
public static class DatabaseMigrator
{
    public static async Task MigrateAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        await scope.ServiceProvider.GetRequiredService<TimerDbContext>().Database.MigrateAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<AccountsDbContext>().Database.MigrateAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<SettingsDbContext>().Database.MigrateAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<SessionsDbContext>().Database.MigrateAsync(cancellationToken);
    }
}
