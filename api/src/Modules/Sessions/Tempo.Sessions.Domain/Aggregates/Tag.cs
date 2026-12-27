using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.Aggregates;

public sealed class Tag : AggregateRoot<TagId>
{
    private Tag(TagId id, AccountId accountId, TagTitle title, TagColor color, int order)
        : base(id)
    {
        AccountId = accountId;
        Title = title;
        Color = color;
        Order = order;
    }

    public AccountId AccountId { get; private set; }

    public TagTitle Title { get; private set; }

    public TagColor Color { get; private set; }

    public int Order { get; private set; }

    public TagPreset? Preset { get; private set; }

    public bool IsDeleted { get; private set; }

    public EditTime UpdatedAt { get; private set; } = EditTime.Epoch;

    public static Result<Tag> Create(AccountId accountId, string? title, string? color, int order) =>
        Create(TagId.New(), accountId, title, color, order, preset: null, EditTime.Epoch);

    public static Result<IReadOnlyList<Tag>> Defaults(AccountId accountId)
    {
        var work = Create(accountId, "Work", "#1E88E5", 0);
        var personal = Create(accountId, "Personal", "#43A047", 1);
        var study = Create(accountId, "Study", "#FB8C00", 2);

        return Result.Combine(work, personal, study)
            .OnSuccess(() => (IReadOnlyList<Tag>)[work.Value, personal.Value, study.Value]);
    }

    public static Result<Tag> Create(
        TagId id, AccountId accountId, string? title, string? color, int order, TagPreset? preset, EditTime editedAt)
    {
        var tagTitle = TagTitle.Create(title);
        var tagColor = TagColor.Create(color);

        return Result.Combine(tagTitle, tagColor)
            .OnSuccess(() => new Tag(id, accountId, tagTitle.Value, tagColor.Value, order)
            {
                Preset = preset,
                UpdatedAt = editedAt,
            });
    }

    public Result Edit(string? title, string? color, int order, TagPreset? preset, EditTime editedAt)
    {
        var tagTitle = TagTitle.Create(title);
        var tagColor = TagColor.Create(color);

        return Result.Combine(tagTitle, tagColor)
            .OnSuccess(() =>
            {
                if (editedAt.IsOlderThan(UpdatedAt))
                {
                    return;
                }

                Title = tagTitle.Value;
                Color = tagColor.Value;
                Order = order;
                Preset = preset;
                IsDeleted = false;
                UpdatedAt = editedAt;
            });
    }

    public void Delete(EditTime editedAt)
    {
        if (editedAt.IsOlderThan(UpdatedAt))
        {
            return;
        }

        IsDeleted = true;
        UpdatedAt = editedAt;
    }
}
