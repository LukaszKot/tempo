using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.SharedKernel.Tests;

public class AccountContextTests
{
    [Fact]
    public void Id_throws_until_an_account_is_set() =>
        Assert.Throws<InvalidOperationException>(() => new AccountContext().Id);

    [Fact]
    public void Id_is_the_account_that_was_set()
    {
        var accountId = AccountId.Create(Guid.NewGuid()).Value;
        var context = new AccountContext();

        context.Set(accountId);

        Assert.Equal(accountId, context.Id);
    }
}
