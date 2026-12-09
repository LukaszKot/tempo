namespace Tempo.SharedKernel;

// The signed-in account: its Entra External ID object id (ADR-0001, ADR-0005).
public sealed record AccountId
{
    public AccountId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("An account id can't be empty.", nameof(value));
        }

        Value = value;
    }

    public Guid Value { get; }

    public override string ToString() => Value.ToString();
}
