using Mediator;

using Microsoft.EntityFrameworkCore;

using Tempo.Sessions.Contracts;
using Tempo.Sessions.Domain.Aggregates;
using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Application.Commands;

public sealed class PushTagChangesHandler(ISessionsDbContext db, AccountContext account)
    : ICommandHandler<PushTagChangesCommand, Result>
{
    public async ValueTask<Result> Handle(PushTagChangesCommand command, CancellationToken cancellationToken)
    {
        var results = new List<Result>();
        foreach (var record in command.Tags)
        {
            results.Add(await ApplyAsync(record, cancellationToken));
        }

        return Result.Combine([.. results]);
    }

    private async Task<Result> ApplyAsync(TagRecord record, CancellationToken cancellationToken)
    {
        var id = TagId.Create(record.Id);
        var editedAt = EditTime.Create(record.UpdatedAt);
        var preset = PresetOf(record);
        var valid = Result.Combine(id, editedAt, preset);
        if (valid.IsFailure)
        {
            return valid;
        }

        var tag = await db.Tags.FindAsync([id.Value], cancellationToken);
        if (tag is null)
        {
            return Tag.Create(id.Value, account.Id, record.Title, record.Color, record.Order, preset.Value, editedAt.Value)
                .OnSuccess(created =>
                {
                    db.Tags.Add(created);
                    DeleteIfDeleted(created);
                });
        }

        if (!record.Deleted)
        {
            return tag.Edit(record.Title, record.Color, record.Order, preset.Value, editedAt.Value);
        }

        tag.Delete(editedAt.Value);
        return Result.Success();

        void DeleteIfDeleted(Tag created)
        {
            if (record.Deleted)
            {
                created.Delete(editedAt.Value);
            }
        }
    }

    private static Result<TagPreset?> PresetOf(TagRecord record) =>
        record.Preset is not { } preset
            ? (TagPreset?)null
            : TagPreset.Create(
                    preset.SessionMinutes,
                    preset.ShortBreakMinutes,
                    preset.LongBreakMinutes,
                    preset.CycleLength,
                    preset.AutoStartBreaks,
                    preset.AutoStartSessions)
                .OnSuccess(value => (TagPreset?)value);
}
