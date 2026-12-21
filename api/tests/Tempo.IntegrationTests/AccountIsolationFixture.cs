using Microsoft.Extensions.DependencyInjection;

using Tempo.Accounts.Application;
using Tempo.Accounts.Contracts;
using Tempo.Sessions.Application;
using Tempo.Sessions.Infrastructure.Persistence;
using Tempo.Settings.Application;
using Tempo.Settings.Infrastructure.Persistence;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.IntegrationTests;

public sealed class AccountIsolationFixture : IAsyncLifetime
{
    private readonly SqlServerFixture _sqlServer = new();
    private ServiceProvider? _services;

    public AccountId Ada { get; } = AccountId.Create(Guid.NewGuid()).Value;

    public AccountId Grace { get; } = AccountId.Create(Guid.NewGuid()).Value;

    public async Task<T> AsAccountAsync<T>(AccountId? account, Func<IServiceProvider, Task<T>> action)
    {
        await using var scope = _services!.CreateAsyncScope();
        if (account is not null)
        {
            scope.ServiceProvider.GetRequiredService<AccountContext>().Set(account);
        }

        return await action(scope.ServiceProvider);
    }

    public async Task HandleAccountCreatedAsync(AccountId account)
    {
        var accountCreated = new AccountCreatedEvent(account.Value, DateTimeOffset.UtcNow);

        await AsAccountAsync(account, async services =>
        {
            await services.GetRequiredService<CreateDefaultSettings>().HandleAsync(accountCreated, TestContext.Current.CancellationToken);
            return await services.GetRequiredService<SettingsDbContext>().SaveChangesAsync(TestContext.Current.CancellationToken);
        });
        await AsAccountAsync(account, async services =>
        {
            await services.GetRequiredService<CreateDefaultTagsAndThread>().HandleAsync(accountCreated, TestContext.Current.CancellationToken);
            return await services.GetRequiredService<SessionsDbContext>().SaveChangesAsync(TestContext.Current.CancellationToken);
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _sqlServer.InitializeAsync();
        _services = ModuleServices.Create(await _sqlServer.CreateMigratedDatabaseAsync("isolation"));

        foreach (var account in new[] { Ada, Grace })
        {
            await AsAccountAsync(account, async services =>
            {
                await services.GetRequiredService<ProvisionAccount>().HandleAsync(account, null, null, CancellationToken.None);
                return 0;
            });
            await HandleAccountCreatedAsync(account);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_services is not null)
        {
            await _services.DisposeAsync();
        }

        await _sqlServer.DisposeAsync();
    }
}
