using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Timer.Infrastructure.Persistence;

namespace Tempo.Timer.Infrastructure;

public static class TimerModule
{
    public static IServiceCollection AddTimerModule(this IServiceCollection services, IConfiguration configuration) =>
        services.AddDbContext<TimerDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("Tempo"),
            sql => sql
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, TimerDbContext.Schema)
                // A paused free-tier database refuses connections while it resumes.
                .EnableRetryOnFailure()));
}
