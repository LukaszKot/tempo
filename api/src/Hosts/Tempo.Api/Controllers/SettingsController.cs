using Mediator;

using Microsoft.AspNetCore.Mvc;

using Tempo.Settings.Contracts;

namespace Tempo.Api.Controllers;

[ApiController]
[Route("api/v1/settings")]
public sealed class SettingsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SettingsRecord>> Get(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSettingsQuery(), cancellationToken);

        return result.IsSuccess ? result.Value : this.Refused(result.Error);
    }

    [HttpPut]
    [Consumes("application/json")]
    public async Task<ActionResult<SettingsRecord>> Put(ChangeSettingsCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);

        return result.IsSuccess ? result.Value : this.Refused(result.Error);
    }
}
