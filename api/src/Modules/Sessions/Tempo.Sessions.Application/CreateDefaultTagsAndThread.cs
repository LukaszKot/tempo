using Tempo.Accounts.Contracts;
using Tempo.Sessions.Domain.Aggregates;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.Sessions.Application;

public sealed class CreateDefaultTagsAndThread(ITagRepository tags, IThreadRepository threads, AccountContext account)
    : IIntegrationEventHandler<AccountCreatedEvent>
{
    public async Task<Result> HandleAsync(AccountCreatedEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (await threads.AnyAsync(cancellationToken))
        {
            return Result.Success();
        }

        foreach (var tag in Tag.Defaults(account.Id))
        {
            tags.Add(tag);
        }

        threads.Add(Thread.Default(account.Id));

        return Result.Success();
    }
}
