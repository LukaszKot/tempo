using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.SharedKernel.Accounts;

public sealed class AccountContext
{
    public AccountId? Current { get; private set; }

    public void Set(AccountId accountId) => Current = accountId;
}
