using Microsoft.EntityFrameworkCore;

using Tempo.Sessions.Domain.Aggregates;
using Tempo.SharedKernel.Persistence;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Application;

public interface ISessionsDbContext : IUnitOfWork
{
    const string Version = "Version";

    DbSet<Tag> Tags { get; }

    DbSet<Thread> Threads { get; }

    Task<ulong> NextVersionAsync(CancellationToken cancellationToken);
}
