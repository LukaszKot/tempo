using Tempo.Sessions.Application;
using Tempo.Sessions.Domain.Aggregates;

namespace Tempo.Sessions.Infrastructure.Persistence;

internal sealed class TagRepository(SessionsDbContext context) : ITagRepository
{
    public void Add(Tag tag) => context.Tags.Add(tag);
}
