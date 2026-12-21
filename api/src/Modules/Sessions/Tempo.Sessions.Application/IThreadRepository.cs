using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Application;

public interface IThreadRepository
{
    Task<bool> AnyAsync(CancellationToken cancellationToken);

    void Add(Thread thread);
}
