using Microsoft.EntityFrameworkCore;

namespace Tempo.Timer.Infrastructure.Persistence;

// Each module owns a DbContext, a schema and its own migrations history table
// (ADR-0003).
public sealed class TimerDbContext(DbContextOptions<TimerDbContext> options) : DbContext(options)
{
    public const string Schema = "timer";

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.HasDefaultSchema(Schema);
}
