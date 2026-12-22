using Microsoft.EntityFrameworkCore;

using Tempo.Settings.Domain.Aggregates;
using Tempo.SharedKernel.Persistence;

namespace Tempo.Settings.Application;

public interface ISettingsDbContext : IUnitOfWork
{
    DbSet<AccountSettings> Settings { get; }
}
