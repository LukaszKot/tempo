using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;

namespace Tempo.Api.Controllers;

[ApiController]
[Route("api/v1/me")]
public sealed class MeController : ControllerBase
{
    [HttpGet]
    public Me Get() => new(
        User.FindFirstValue("oid")!,
        User.FindFirstValue("name"),
        User.FindFirstValue("email"));

    public sealed record Me(string Id, string? Name, string? Email);
}
