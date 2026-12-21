using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Application;
using Tempo.Accounts.Domain.Aggregates;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Infrastructure.Persistence;

internal sealed class AccountRepository(AccountsDbContext context) : IAccountRepository
{
    private const int DuplicateKey = 2627;

    public Task<bool> ExistsAsync(AccountId id, CancellationToken cancellationToken) =>
        context.Accounts.AnyAsync(account => account.Id == id, cancellationToken);

    public async Task AddAsync(Account account, CancellationToken cancellationToken)
    {
        context.Accounts.Add(account);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: DuplicateKey })
        {
            context.ChangeTracker.Clear();
        }
    }
}
