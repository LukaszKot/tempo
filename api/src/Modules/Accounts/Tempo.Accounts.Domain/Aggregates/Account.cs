using Tempo.Accounts.Domain.Events;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Domain.Aggregates;

public sealed class Account : AggregateRoot<AccountId>
{
    private Account(AccountId id, string? email, string? displayName)
        : base(id)
    {
        Email = email;
        DisplayName = displayName;
    }

    public string? Email { get; private set; }

    public string? DisplayName { get; private set; }

    public static Account Create(AccountId id, string? email, string? displayName, DateTimeOffset now)
    {
        var account = new Account(id, email, displayName);
        account.Raise(new AccountCreated(id, now));

        return account;
    }
}
