using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.SharedKernel.Accounts;

public sealed class AccountContext
{
    public AccountId? Current { get; private set; }

    public AccountId Id => Current ?? throw new InvalidOperationException("No account is set for this scope.");

    public void Set(AccountId accountId) => Current = accountId;
}
