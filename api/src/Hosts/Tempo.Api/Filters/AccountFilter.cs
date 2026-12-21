using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

using Tempo.Accounts.Application;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Api.Filters;

internal sealed class AccountFilter(AccountContext account, ProvisionAccount provisionAccount) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = context.HttpContext.User;
        if (!Guid.TryParse(user.FindFirstValue("oid"), out var oid) || AccountId.Create(oid) is not { IsSuccess: true } accountId)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        account.Set(accountId.Value);
        await provisionAccount.HandleAsync(
            accountId.Value,
            user.FindFirstValue("email"),
            user.FindFirstValue("name"),
            context.HttpContext.RequestAborted);

        await next();
    }
}
