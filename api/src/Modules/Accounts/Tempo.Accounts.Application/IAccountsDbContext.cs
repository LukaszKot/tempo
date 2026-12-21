using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Domain.Aggregates;
using Tempo.SharedKernel.Persistence;

namespace Tempo.Accounts.Application;

public interface IAccountsDbContext : IUnitOfWork
{
    DbSet<Account> Accounts { get; }
}
