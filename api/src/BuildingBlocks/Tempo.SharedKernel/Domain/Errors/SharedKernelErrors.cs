using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Domain.Errors;

public static class SharedKernelErrors
{
    public static readonly Error EmptyAccountId = new("account.empty", "An account id can't be empty.");
}
