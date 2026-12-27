using System.Buffers.Binary;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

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

    public async Task<ulong> NextVersionAsync(CancellationToken cancellationToken)
    {
        var version = await Database
            .SqlQuery<byte[]>($"SELECT MIN_ACTIVE_ROWVERSION() AS [Value]")
            .SingleAsync(cancellationToken);

        return BinaryPrimitives.ReadUInt64BigEndian(version);
    }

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
            tag.ComplexProperty(t => t.Preset, preset =>
            {
                preset.Property(p => p.SessionDuration).HasColumnName("PresetSessionMinutes").HasConversion(Minutes());
                preset.Property(p => p.ShortBreakDuration).HasColumnName("PresetShortBreakMinutes").HasConversion(Minutes());
                preset.Property(p => p.LongBreakDuration).HasColumnName("PresetLongBreakMinutes").HasConversion(Minutes());
                preset.Property(p => p.CycleLength)
                    .HasColumnName("PresetCycleLength")
                    .HasConversion(length => length.Value, value => CycleLength.Create(value).Value);
                preset.Property(p => p.AutoStartBreaks).HasColumnName("PresetAutoStartBreaks");
                preset.Property(p => p.AutoStartSessions).HasColumnName("PresetAutoStartSessions");
            });
            tag.Property(t => t.UpdatedAt)
                .HasConversion(time => time.UnixMilliseconds, value => EditTime.Create(value).Value);
            tag.Property<ulong>(ISessionsDbContext.Version).HasConversion<byte[]>().IsRowVersion();
            tag.HasIndex(t => t.AccountId);
            tag.HasQueryFilter("Account", t => t.AccountId == CurrentAccountId);
            tag.Ignore(t => t.DomainEvents);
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

    private static ValueConverter<PhaseDuration, int> Minutes() =>
        new(duration => duration.Minutes, minutes => PhaseDuration.Create(minutes).Value);
}
