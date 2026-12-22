using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Tempo.Accounts.Contracts;
using Tempo.Messaging;
using Tempo.Sessions.Application;
using Tempo.Sessions.Infrastructure.Persistence;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Persistence;

namespace Tempo.Sessions.Infrastructure;

public static class SessionsModule
{
    public static IServiceCollection AddSessionsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddScoped<AccountContext>();
        services.AddDbContext<SessionsDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("Tempo"),
            sql => sql
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, SessionsDbContext.Schema)
                .EnableRetryOnFailure()));
        services.AddScoped<ISessionsDbContext>(provider => provider.GetRequiredService<SessionsDbContext>());
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<SessionsDbContext>());
        services.AddIntegrationEventHandler<AccountCreatedEvent, CreateDefaultTagsAndThread, SessionsDbContext>();

        return services;
    }
}
