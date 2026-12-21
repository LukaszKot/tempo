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

        db.Tags.AddRange(Tag.Defaults(account.Id));
        db.Threads.Add(Thread.Default(account.Id));

        return Result.Success();
    }
}
