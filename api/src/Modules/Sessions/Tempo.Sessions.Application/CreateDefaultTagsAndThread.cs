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
        if (tags.IsFailure)
        {
            return tags;
        }

        var thread = Thread.Default(account.Id);
        if (thread.IsFailure)
        {
            return thread;
        }

        db.Tags.AddRange(tags.Value);
        db.Threads.Add(thread.Value);

        return Result.Success();
    }
}
