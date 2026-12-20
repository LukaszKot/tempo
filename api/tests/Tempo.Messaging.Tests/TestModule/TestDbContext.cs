using Microsoft.EntityFrameworkCore;

namespace Tempo.Messaging.Tests.TestModule;

public sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<Widget> Widgets => Set<Widget>();

    public DbSet<HandledEvent> HandledEvents => Set<HandledEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("test");
        modelBuilder.Entity<Widget>(widget =>
        {
            widget.HasKey(w => w.Id);
            widget.Property(w => w.Id).ValueGeneratedNever();
            widget.Ignore(w => w.DomainEvents);
        });
        modelBuilder.Entity<HandledEvent>().HasKey(handled => handled.Id);
        modelBuilder.ApplyOutbox();
        modelBuilder.ApplyInbox();
    }
}

public sealed record HandledEvent(Guid Id, string Handler, Guid WidgetId, Guid? AccountId);
