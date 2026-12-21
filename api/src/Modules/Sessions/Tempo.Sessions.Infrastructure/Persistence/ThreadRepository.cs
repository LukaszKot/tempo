using Microsoft.EntityFrameworkCore;

using Tempo.Sessions.Application;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Infrastructure.Persistence;

internal sealed class ThreadRepository(SessionsDbContext context) : IThreadRepository
{
    public Task<bool> AnyAsync(CancellationToken cancellationToken) => context.Threads.AnyAsync(cancellationToken);

    public void Add(Thread thread) => context.Threads.Add(thread);
}
