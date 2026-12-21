using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Tempo.Accounts.Application;
using Tempo.Accounts.Infrastructure.Persistence;
using Tempo.Messaging;
using Tempo.SharedKernel.Accounts;

namespace Tempo.Accounts.Infrastructure;

public static class AccountsModule
{
    public static IServiceCollection AddAccountsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddScoped<AccountContext>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddOutbox<AccountsDbContext, AccountEventMapper>();
        services.AddDbContext<AccountsDbContext>((provider, options) => options
            .UseSqlServer(
                configuration.GetConnectionString("Tempo"),
                sql => sql
                    .MigrationsHistoryTable(HistoryRepository.DefaultTableName, AccountsDbContext.Schema)
                    .EnableRetryOnFailure())
            .UseOutbox<AccountsDbContext>(provider));
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ProvisionAccount>();
        services.AddSingleton<ProvisionedAccounts>();

        return services;
    }
}
