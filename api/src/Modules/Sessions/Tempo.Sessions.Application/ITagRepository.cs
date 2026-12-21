using Tempo.Sessions.Domain.Aggregates;

namespace Tempo.Sessions.Application;

public interface ITagRepository
{
    void Add(Tag tag);
}
