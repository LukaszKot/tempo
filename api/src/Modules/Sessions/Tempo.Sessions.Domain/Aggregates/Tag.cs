using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;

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

    public static IReadOnlyList<Tag> Defaults(AccountId accountId) =>
    [
        Create(accountId, "Work", "#1E88E5", 0),
        Create(accountId, "Personal", "#43A047", 1),
        Create(accountId, "Study", "#FB8C00", 2),
    ];

    private static Tag Create(AccountId accountId, string title, string color, int order) =>
        new(TagId.New(), accountId, TagTitle.Create(title).Value, TagColor.Create(color).Value, order);
}
