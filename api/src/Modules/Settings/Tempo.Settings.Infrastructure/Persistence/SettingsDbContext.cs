using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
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
            settings.ComplexProperty(s => s.SessionCompleteSound, sound => MapSound(sound, "SessionComplete"));
            settings.ComplexProperty(s => s.BreakCompleteSound, sound => MapSound(sound, "BreakComplete"));
            settings.Property(s => s.Appearance).HasConversion<string>().HasMaxLength(20);
            settings.Property(s => s.UpdatedAt)
                .HasConversion(time => time.UnixMilliseconds, value => EditTime.Create(value).Value);
            settings.Property<ulong>("Version").HasConversion<byte[]>().IsRowVersion();
            settings.HasQueryFilter("Account", s => s.Id == CurrentAccountId);
            settings.Ignore(s => s.DomainEvents);
        });
        modelBuilder.ApplyInbox();
    }

    private static void MapSound(ComplexPropertyBuilder<PhaseEndSound> sound, string prefix)
    {
        sound.Property(s => s.Sound).HasColumnName($"{prefix}Sound").HasConversion<string>().HasMaxLength(20);
        sound.Property(s => s.Volume).HasColumnName($"{prefix}Volume");
    }

    private static ValueConverter<PhaseDuration, int> Minutes() =>
        new(duration => duration.Minutes, minutes => PhaseDuration.Create(minutes).Value);
}
