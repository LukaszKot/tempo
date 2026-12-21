using Tempo.Settings.Domain.Aggregates;

namespace Tempo.Settings.Application;

public interface ISettingsRepository
{
    Task<bool> ExistsAsync(CancellationToken cancellationToken);

    void Add(AccountSettings settings);
}
