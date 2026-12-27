using Microsoft.EntityFrameworkCore;

using Tempo.Messaging;
using Tempo.Sessions.Application;
using Tempo.Sessions.Domain.Aggregates;
using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Infrastructure.Persistence;

public sealed class SessionsDbContext(DbContextOptions<SessionsDbContext> options, AccountContext accountContext)
    : DbContext(options), ISessionsDbContext
{
    public const string Schema = "sessions";

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<Thread> Threads => Set<Thread>();

    private AccountId CurrentAccountId => accountContext.Id;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Tag>(tag =>
        {
            tag.ToTable("Tags");
            tag.HasKey(t => t.Id);
            tag.Property(t => t.Id)
                .HasConversion(id => id.Value, value => TagId.Create(value).Value)
                .ValueGeneratedNever();
            tag.Property(t => t.AccountId).HasConversion(id => id.Value, value => AccountId.Create(value).Value);
            tag.Property(t => t.Title).HasConversion(title => title.Value, value => TagTitle.Create(value).Value);
            tag.Property(t => t.Color)
                .HasMaxLength(7)
                .HasConversion(color => color.Value, value => TagColor.Create(value).Value);
            tag.HasIndex(t => t.AccountId);
            tag.HasQueryFilter("Account", t => t.AccountId == CurrentAccountId);
            tag.Ignore(t => t.DomainEvents);
            tag.Ignore(t => t.Preset);
            tag.Ignore(t => t.IsDeleted);
            tag.Ignore(t => t.UpdatedAt);
        });
        modelBuilder.Entity<Thread>(thread =>
        {
            thread.ToTable("Threads");
            thread.HasKey(t => t.Id);
            thread.Property(t => t.Id)
                .HasConversion(id => id.Value, value => ThreadId.Create(value).Value)
                .ValueGeneratedNever();
            thread.Property(t => t.AccountId).HasConversion(id => id.Value, value => AccountId.Create(value).Value);
            thread.Property(t => t.Position)
                .HasConversion(position => position.Value, value => ThreadPosition.Create(value).Value);
            thread.HasIndex(t => new { t.AccountId, t.Position }).IsUnique();
            thread.HasQueryFilter("Account", t => t.AccountId == CurrentAccountId);
            thread.Ignore(t => t.DomainEvents);
        });
        modelBuilder.ApplyInbox();
    }
}
