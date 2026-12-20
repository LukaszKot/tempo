using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Messaging.Tests.TestModule;

namespace Tempo.Messaging.Tests;

internal static class InMemoryTestModule
{
    public static ServiceProvider Create(Action<IServiceCollection>? configure = null)
    {
        var databaseName = Guid.NewGuid().ToString();

        return TestModuleServices.Create(
            options => options
                .UseInMemoryDatabase(databaseName)
                .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning)),
            configure);
    }
}
