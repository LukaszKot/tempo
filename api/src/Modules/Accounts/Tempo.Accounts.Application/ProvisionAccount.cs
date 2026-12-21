using Tempo.Accounts.Domain.Aggregates;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Application;

public sealed class ProvisionAccount(IAccountRepository accounts, ProvisionedAccounts provisioned, TimeProvider timeProvider)
{
    public async Task HandleAsync(AccountId id, string? email, string? displayName, CancellationToken cancellationToken)
    {
        if (provisioned.Contains(id))
        {
            return;
        }

        if (!await accounts.ExistsAsync(id, cancellationToken))
        {
            await accounts.AddAsync(Account.Create(id, email, displayName, timeProvider.GetUtcNow()), cancellationToken);
        }

        provisioned.Add(id);
    }
}
