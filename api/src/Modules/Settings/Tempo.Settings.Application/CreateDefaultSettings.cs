using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Contracts;
using Tempo.Settings.Domain.Aggregates;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Application;

public sealed class CreateDefaultSettings(ISettingsDbContext db, AccountContext account)
    : IIntegrationEventHandler<AccountCreatedEvent>
{
    public async Task<Result> HandleAsync(AccountCreatedEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (await db.Settings.AnyAsync(cancellationToken))
        {
            return Result.Success();
        }

        var settings = AccountSettings.CreateDefault(account.Id);
        if (settings.IsFailure)
        {
            return settings;
        }

        db.Settings.Add(settings.Value);

        return Result.Success();
    }
}
