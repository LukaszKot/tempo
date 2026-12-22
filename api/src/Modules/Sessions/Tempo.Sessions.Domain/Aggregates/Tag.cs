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

    public static Result<Tag> Create(AccountId accountId, string? title, string? color, int order)
    {
        var tagTitle = TagTitle.Create(title);
        if (tagTitle.IsFailure)
        {
            return tagTitle.Error;
        }

        var tagColor = TagColor.Create(color);
        if (tagColor.IsFailure)
        {
            return tagColor.Error;
        }

        return new Tag(TagId.New(), accountId, tagTitle.Value, tagColor.Value, order);
    }

    public static Result<IReadOnlyList<Tag>> Defaults(AccountId accountId)
    {
        List<Tag> tags = [];
        foreach (var (title, color, order) in new[] { ("Work", "#1E88E5", 0), ("Personal", "#43A047", 1), ("Study", "#FB8C00", 2) })
        {
            var tag = Create(accountId, title, color, order);
            if (tag.IsFailure)
            {
                return tag.Error;
            }

            tags.Add(tag.Value);
        }

        return tags;
    }
}
