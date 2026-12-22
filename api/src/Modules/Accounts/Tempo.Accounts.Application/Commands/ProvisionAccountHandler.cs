using Mediator;

using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Contracts;
using Tempo.Accounts.Domain.Aggregates;
using Tempo.SharedKernel.Accounts;

namespace Tempo.Accounts.Application.Commands;

public sealed class ProvisionAccountHandler(IAccountsDbContext db, AccountContext account, TimeProvider timeProvider)
    : ICommandHandler<ProvisionAccountCommand>
{
    public async ValueTask<Unit> Handle(ProvisionAccountCommand command, CancellationToken cancellationToken)
    {
        if (!await db.Accounts.AnyAsync(cancellationToken))
        {
            db.Accounts.Add(Account.Create(account.Id, command.Email, command.DisplayName, timeProvider.GetUtcNow()));
        }

        return Unit.Value;
    }
}
