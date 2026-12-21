using System.Linq.Expressions;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.IntegrationTests;

public abstract class IsolationCase(string name, int rowsPerAccount)
{
    public int RowsPerAccount => rowsPerAccount;

    public abstract Task<IReadOnlyList<object>> RowsAsync(IServiceProvider services);

    public abstract AccountId OwnerOf(object row);

    public abstract Task<bool> CanFindAsync(IServiceProvider services, object row);

    public abstract Task<int> DeleteAsync(IServiceProvider services, object row);

    public override string ToString() => name;
}

public sealed class IsolationCase<TContext, TEntity>(
    string name,
    int rowsPerAccount,
    Func<TEntity, AccountId> owner,
    Func<TEntity, Expression<Func<TEntity, bool>>> sameRow) : IsolationCase(name, rowsPerAccount)
    where TContext : DbContext
    where TEntity : class
{
    public override async Task<IReadOnlyList<object>> RowsAsync(IServiceProvider services) =>
        await Set(services).ToListAsync(TestContext.Current.CancellationToken);

    public override AccountId OwnerOf(object row) => owner((TEntity)row);

    public override Task<bool> CanFindAsync(IServiceProvider services, object row) =>
        Set(services).AnyAsync(sameRow((TEntity)row), TestContext.Current.CancellationToken);

    public override Task<int> DeleteAsync(IServiceProvider services, object row) =>
        Set(services).Where(sameRow((TEntity)row)).ExecuteDeleteAsync(TestContext.Current.CancellationToken);

    private static DbSet<TEntity> Set(IServiceProvider services) =>
        services.GetRequiredService<TContext>().Set<TEntity>();
}
