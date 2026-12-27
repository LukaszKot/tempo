using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

using Tempo.Messaging;
using Tempo.Settings.Application;
using Tempo.Settings.Domain.Aggregates;
using Tempo.Settings.Domain.ValueObjects;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Settings.Infrastructure.Persistence;

public sealed class SettingsDbContext(DbContextOptions<SettingsDbContext> options, AccountContext accountContext)
    : DbContext(options), ISettingsDbContext
{
    public const string Schema = "settings";

    public DbSet<AccountSettings> Settings => Set<AccountSettings>();

    private AccountId CurrentAccountId => accountContext.Id;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<AccountSettings>(settings =>
        {
            settings.ToTable("AccountSettings");
            settings.HasKey(s => s.Id);
            settings.Property(s => s.Id)
                .HasColumnName("AccountId")
                .HasConversion(id => id.Value, value => AccountId.Create(value).Value)
                .ValueGeneratedNever();
            settings.Property(s => s.SessionDuration).HasColumnName("SessionMinutes").HasConversion(Minutes());
            settings.Property(s => s.ShortBreakDuration).HasColumnName("ShortBreakMinutes").HasConversion(Minutes());
            settings.Property(s => s.LongBreakDuration).HasColumnName("LongBreakMinutes").HasConversion(Minutes());
            settings.Property(s => s.CycleLength)
                .HasConversion(length => length.Value, value => CycleLength.Create(value).Value);
            settings.HasQueryFilter("Account", s => s.Id == CurrentAccountId);
            settings.Ignore(s => s.DomainEvents);
            settings.Ignore(s => s.SessionCompleteSound);
            settings.Ignore(s => s.BreakCompleteSound);
            settings.Ignore(s => s.Appearance);
            settings.Ignore(s => s.UpdatedAt);
        });
        modelBuilder.ApplyInbox();
    }

    private static ValueConverter<PhaseDuration, int> Minutes() =>
        new(duration => duration.Minutes, minutes => PhaseDuration.Create(minutes).Value);
}
