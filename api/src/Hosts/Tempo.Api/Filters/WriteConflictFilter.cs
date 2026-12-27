using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Tempo.Api.Filters;

internal sealed class WriteConflictFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is DbUpdateConcurrencyException
            or DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } })
        {
            context.Result = new ConflictResult();
            context.ExceptionHandled = true;
        }
    }
}
