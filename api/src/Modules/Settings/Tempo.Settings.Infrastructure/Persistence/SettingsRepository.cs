using Microsoft.EntityFrameworkCore;

using Tempo.Settings.Application;
using Tempo.Settings.Domain.Aggregates;

namespace Tempo.Settings.Infrastructure.Persistence;

internal sealed class SettingsRepository(SettingsDbContext context) : ISettingsRepository
{
    public Task<bool> ExistsAsync(CancellationToken cancellationToken) => context.Settings.AnyAsync(cancellationToken);

    public void Add(AccountSettings settings) => context.Settings.Add(settings);
}
