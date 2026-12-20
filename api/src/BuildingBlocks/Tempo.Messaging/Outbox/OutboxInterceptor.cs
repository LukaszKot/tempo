using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Tempo.Messaging.Outbox;

internal sealed class OutboxInterceptor<TContext> : SaveChangesInterceptor
    where TContext : DbContext;
