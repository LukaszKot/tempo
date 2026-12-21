using System.Security.Claims;

using Tempo.Accounts.Application;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

internal static class AccountEndpointFilter
{
    public static async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        if (!Guid.TryParse(http.User.FindFirstValue("oid"), out var oid) || AccountId.Create(oid) is not { IsSuccess: true } accountId)
        {
            return Results.Unauthorized();
        }

        http.RequestServices.GetRequiredService<AccountContext>().Set(accountId.Value);
        await http.RequestServices.GetRequiredService<ProvisionAccount>().HandleAsync(
            accountId.Value,
            http.User.FindFirstValue("email"),
            http.User.FindFirstValue("name"),
            http.RequestAborted);

        return await next(context);
    }
}
