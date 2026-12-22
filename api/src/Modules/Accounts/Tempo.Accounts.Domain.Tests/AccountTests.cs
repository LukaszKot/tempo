using Tempo.Accounts.Domain.Aggregates;
using Tempo.Accounts.Domain.Events;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Domain.Tests;

public class AccountTests
{
    private static readonly AccountId Id = AccountId.Create(Guid.NewGuid()).Value;
    private static readonly DateTimeOffset Now = new(2026, 12, 21, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_keeps_the_id_email_and_display_name()
    {
        var account = Account.Create(Id, "ada@example.test", "Ada Lovelace", Now);

        Assert.Equal(Id, account.Id);
        Assert.Equal("ada@example.test", account.Email);
        Assert.Equal("Ada Lovelace", account.DisplayName);
    }

    [Fact]
    public void Create_allows_no_email_or_display_name()
    {
        var account = Account.Create(Id, null, null, Now);

        Assert.Null(account.Email);
        Assert.Null(account.DisplayName);
    }

    [Fact]
    public void Create_raises_AccountCreated() =>
        Assert.Equal(
            new AccountCreated(Id, Now),
            Assert.Single(Account.Create(Id, null, null, Now).DomainEvents));
}
