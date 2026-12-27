using Mediator;

using Microsoft.EntityFrameworkCore;

using Tempo.Settings.Contracts;
using Tempo.Settings.Domain.Aggregates;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Application.Queries;

public sealed class GetSettingsHandler(ISettingsDbContext db, AccountContext account)
    : IQueryHandler<GetSettingsQuery, Result<SettingsRecord>>
{
    public async ValueTask<Result<SettingsRecord>> Handle(GetSettingsQuery query, CancellationToken cancellationToken)
    {
        var settings = await db.Settings.AsNoTracking().SingleOrDefaultAsync(cancellationToken);

        return settings is null
            ? AccountSettings.CreateDefault(account.Id).OnSuccess(defaults => defaults.ToRecord())
            : settings.ToRecord();
    }
}
