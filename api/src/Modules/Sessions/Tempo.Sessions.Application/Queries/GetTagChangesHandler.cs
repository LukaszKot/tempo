using System.Globalization;

using Mediator;

using Microsoft.EntityFrameworkCore;

using Tempo.Sessions.Contracts;
using Tempo.Sessions.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Application.Queries;

public sealed class GetTagChangesHandler(ISessionsDbContext db) : IQueryHandler<GetTagChangesQuery, Result<TagChanges>>
{
    public async ValueTask<Result<TagChanges>> Handle(GetTagChangesQuery query, CancellationToken cancellationToken)
    {
        var since = 0UL;
        if (query.Since is not null && !ulong.TryParse(query.Since, NumberStyles.None, CultureInfo.InvariantCulture, out since))
        {
            return SessionsErrors.InvalidCursor;
        }

        var next = await db.NextVersionAsync(cancellationToken);
        var tags = await db.Tags
            .AsNoTracking()
            .Where(tag => EF.Property<ulong>(tag, ISessionsDbContext.Version) >= since
                && EF.Property<ulong>(tag, ISessionsDbContext.Version) < next)
            .ToListAsync(cancellationToken);

        return new TagChanges(next.ToString(CultureInfo.InvariantCulture), [.. tags.Select(tag => tag.ToRecord())]);
    }
}
