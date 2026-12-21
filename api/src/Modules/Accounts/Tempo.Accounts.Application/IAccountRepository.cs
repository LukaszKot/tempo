using Tempo.Accounts.Domain.Aggregates;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Application;

public interface IAccountRepository
{
    Task<bool> ExistsAsync(AccountId id, CancellationToken cancellationToken);

    Task AddAsync(Account account, CancellationToken cancellationToken);
}
