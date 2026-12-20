using Microsoft.EntityFrameworkCore;

namespace Tempo.Messaging.Outbox;

public sealed class OutboxPublisher<TContext>
    where TContext : DbContext
{
    public const int BatchSize = 50;

    public Task<int> PublishPendingAsync(CancellationToken cancellationToken) => throw new NotImplementedException();
}
