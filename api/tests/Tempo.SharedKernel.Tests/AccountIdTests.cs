using Tempo.SharedKernel.Domain.Errors;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.SharedKernel.Tests;

public class AccountIdTests
{
    [Fact]
    public void An_empty_account_id_fails() =>
        Assert.Equal(SharedKernelErrors.EmptyAccountId, AccountId.Create(Guid.Empty).Error);

    [Fact]
    public void Account_ids_are_equal_by_value()
    {
        var value = Guid.NewGuid();

        Assert.Equal(AccountId.Create(value).Value, AccountId.Create(value).Value);
        Assert.Equal(value, AccountId.Create(value).Value.Value);
    }
}
