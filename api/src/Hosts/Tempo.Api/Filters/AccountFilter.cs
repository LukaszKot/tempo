using System.Security.Claims;

using Mediator;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using Tempo.Accounts.Contracts;
using Tempo.Accounts.Infrastructure.Persistence;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Api.Filters;

internal sealed class AccountFilter(AccountContext account, ISender sender, AccountsDbContext accounts) : IAsyncActionFilter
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
        try
        {
            await sender.Send(
                new ProvisionAccountCommand(user.FindFirstValue("email"), user.FindFirstValue("name")),
                context.HttpContext.RequestAborted);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            accounts.ChangeTracker.Clear();
        }

        await next();
    }
}
