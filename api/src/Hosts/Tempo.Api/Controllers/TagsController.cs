using Mediator;

using Microsoft.AspNetCore.Mvc;

using Tempo.Sessions.Contracts;

namespace Tempo.Api.Controllers;

[ApiController]
[Route("api/v1/tags/changes")]
public sealed class TagsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TagChanges>> Get(string? since, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTagChangesQuery(since), cancellationToken);

        return result.IsSuccess ? result.Value : this.Refused(result.Error);
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Post(PushTagChangesCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);

        return result.IsSuccess ? NoContent() : this.Refused(result.Error);
    }
}
