using Tempo.Accounts.Contracts;
using Tempo.Settings.Domain.Aggregates;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Messaging;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Application;

public sealed class CreateDefaultSettings(ISettingsRepository settings, AccountContext account)
    : IIntegrationEventHandler<AccountCreatedEvent>
{
    public async Task<Result> HandleAsync(AccountCreatedEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (!await settings.ExistsAsync(cancellationToken))
        {
            settings.Add(AccountSettings.CreateDefault(account.Id));
        }

        return Result.Success();
    }
}
