using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Application;

public sealed class ProvisionAccount
{
    public Task HandleAsync(AccountId id, string? email, string? displayName, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
