using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Application;
using Tempo.Accounts.Domain.Aggregates;
using Tempo.Messaging;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Infrastructure.Persistence;

public sealed class AccountsDbContext(DbContextOptions<AccountsDbContext> options, AccountContext accountContext)
    : DbContext(options), IAccountsDbContext
{
    public const string Schema = "accounts";

    public DbSet<Account> Accounts => Set<Account>();

    private AccountId CurrentAccountId => accountContext.Id;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Account>(account =>
        {
            account.ToTable("Accounts");
            account.HasKey(a => a.Id);
            account.Property(a => a.Id)
                .HasConversion(id => id.Value, value => AccountId.Create(value).Value)
                .ValueGeneratedNever();
            account.Property(a => a.Email).HasMaxLength(320);
            account.Property(a => a.DisplayName).HasMaxLength(256);
            account.HasQueryFilter("Account", a => a.Id == CurrentAccountId);
            account.Ignore(a => a.DomainEvents);
        });
        modelBuilder.ApplyOutbox();
    }
}
