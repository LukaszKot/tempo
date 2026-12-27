using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Domain.Errors;

public static class SharedKernelErrors
{
    public static readonly Error EmptyAccountId = new("account.empty", "An account id can't be empty.");

    public static readonly Error InvalidEditTime = new("sync.updatedAt", "An edit time is in Unix milliseconds and can't be negative.");
}
