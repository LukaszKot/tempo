using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Timer.Infrastructure.Persistence;

namespace Tempo.Migrations;

// Applies every module's migrations, in order (ADR-0003).
public static class DatabaseMigrator
{
    public static async Task MigrateAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        await scope.ServiceProvider.GetRequiredService<TimerDbContext>().Database.MigrateAsync(cancellationToken);
    }
}
