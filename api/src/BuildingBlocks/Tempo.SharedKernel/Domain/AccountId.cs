using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Domain;

public sealed record AccountId
{
    private AccountId(Guid value) => Value = value;

    public Guid Value { get; }

    public static Result<AccountId> Create(Guid value) => throw new NotImplementedException();

    public override string ToString() => Value.ToString();
}
