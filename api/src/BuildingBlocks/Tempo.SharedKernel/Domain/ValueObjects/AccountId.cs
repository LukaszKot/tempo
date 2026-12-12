using Tempo.SharedKernel.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Domain.ValueObjects;

public sealed record AccountId
{
    private AccountId(Guid value) => Value = value;

    public Guid Value { get; }

    public static Result<AccountId> Create(Guid value) =>
        value == Guid.Empty ? SharedKernelErrors.EmptyAccountId : new AccountId(value);

    public override string ToString() => Value.ToString();
}
