using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Tempo.Accounts.Contracts;
using Tempo.Messaging;
using Tempo.Settings.Application;
using Tempo.Settings.Infrastructure.Persistence;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Persistence;

namespace Tempo.Settings.Infrastructure;

public static class SettingsModule
{
    public static IServiceCollection AddSettingsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddScoped<AccountContext>();
        services.AddDbContext<SettingsDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("Tempo"),
            sql => sql
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, SettingsDbContext.Schema)
                .EnableRetryOnFailure()));
        services.AddScoped<ISettingsDbContext>(provider => provider.GetRequiredService<SettingsDbContext>());
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<SettingsDbContext>());
        services.AddIntegrationEventHandler<AccountCreatedEvent, CreateDefaultSettings, SettingsDbContext>();

        return services;
    }
}
