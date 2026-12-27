using Microsoft.AspNetCore.Mvc;

using Tempo.SharedKernel.Results;

namespace Tempo.Api.Controllers;

internal static class ResultControllerExtensions
{
    public static ObjectResult Refused(this ControllerBase controller, Error error) => controller.Problem(
        detail: error.Message,
        statusCode: StatusCodes.Status400BadRequest,
        extensions: new Dictionary<string, object?> { ["code"] = error.Code });
}
