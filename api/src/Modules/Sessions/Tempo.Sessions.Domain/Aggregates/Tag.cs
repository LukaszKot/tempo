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

    public static Result<Tag> Create(AccountId accountId, string? title, string? color, int order) =>
        TagTitle.Create(title).OnSuccess(tagTitle =>
            TagColor.Create(color).OnSuccess(tagColor =>
                new Tag(TagId.New(), accountId, tagTitle, tagColor, order)));

    public static Result<IReadOnlyList<Tag>> Defaults(AccountId accountId) =>
        Create(accountId, "Work", "#1E88E5", 0).OnSuccess(work =>
            Create(accountId, "Personal", "#43A047", 1).OnSuccess(personal =>
                Create(accountId, "Study", "#FB8C00", 2).OnSuccess(study =>
                    (IReadOnlyList<Tag>)[work, personal, study])));
}
