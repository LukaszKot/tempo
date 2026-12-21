using System.Collections.Concurrent;

using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Application;

public sealed class ProvisionedAccounts
{
    private readonly ConcurrentDictionary<AccountId, byte> _ids = new();

    public bool Contains(AccountId id) => _ids.ContainsKey(id);

    public void Add(AccountId id) => _ids.TryAdd(id, 0);
}
