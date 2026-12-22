using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Contracts;
using Tempo.Sessions.Domain.Aggregates;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Application;

public sealed class CreateDefaultTagsAndThread(ISessionsDbContext db, AccountContext account)
    : IIntegrationEventHandler<AccountCreatedEvent>
{
    public async Task<Result> HandleAsync(AccountCreatedEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (await db.Threads.AnyAsync(cancellationToken))
        {
            return Result.Success();
        }

        var tags = Tag.Defaults(account.Id);
        var thread = Thread.Default(account.Id);

        return Result.Combine(tags, thread)
            .OnSuccess(() =>
            {
                db.Tags.AddRange(tags.Value);
                db.Threads.Add(thread.Value);
            });
    }
}
