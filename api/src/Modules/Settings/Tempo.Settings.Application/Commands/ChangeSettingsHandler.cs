using Mediator;

using Microsoft.EntityFrameworkCore;

using Tempo.Settings.Contracts;
using Tempo.Settings.Domain.Aggregates;
using Tempo.Settings.Domain.ValueObjects;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Application.Commands;

public sealed class ChangeSettingsHandler(ISettingsDbContext db, AccountContext account)
    : ICommandHandler<ChangeSettingsCommand, Result<SettingsRecord>>
{
    public async ValueTask<Result<SettingsRecord>> Handle(ChangeSettingsCommand command, CancellationToken cancellationToken)
    {
        var editedAt = EditTime.Create(command.UpdatedAt);
        var stored = await db.Settings.SingleOrDefaultAsync(cancellationToken);
        var settings = stored ?? AccountSettings.CreateDefault(account.Id);

        return editedAt
            .OnSuccess(at => settings.OnSuccess(current => Change(current, command, at)))
            .OnSuccess(changed =>
            {
                if (stored is null)
                {
                    db.Settings.Add(changed);
                }
            })
            .OnSuccess(changed => changed.ToRecord());
    }

    private static Result<AccountSettings> Change(AccountSettings settings, ChangeSettingsCommand command, EditTime editedAt)
    {
        var edit = new SettingsEdit
        {
            SessionMinutes = command.SessionMinutes,
            ShortBreakMinutes = command.ShortBreakMinutes,
            LongBreakMinutes = command.LongBreakMinutes,
            CycleLength = command.CycleLength,
            AutoStartBreaks = command.AutoStartBreaks,
            AutoStartSessions = command.AutoStartSessions,
            SessionCompleteSound = command.SessionCompleteSound,
            SessionCompleteVolume = command.SessionCompleteVolume,
            BreakCompleteSound = command.BreakCompleteSound,
            BreakCompleteVolume = command.BreakCompleteVolume,
            Appearance = command.Appearance,
        };

        return settings.Change(edit, editedAt).OnSuccess(() => settings);
    }
}
