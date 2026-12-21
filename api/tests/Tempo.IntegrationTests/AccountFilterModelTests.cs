using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Messaging;

namespace Tempo.IntegrationTests;

public class AccountFilterModelTests
{
    [Fact]
    public void Every_module_entity_has_the_account_filter()
    {
        using var services = ModuleServices.Create("Server=unused");
        using var scope = services.CreateScope();

        var entityTypes = ModuleServices.DbContexts
            .Select(type => (DbContext)scope.ServiceProvider.GetRequiredService(type))
            .SelectMany(context => context.Model.GetEntityTypes())
            .Where(entityType => entityType.ClrType.Assembly != typeof(MessagingModelBuilderExtensions).Assembly)
            .ToList();

        Assert.NotEmpty(entityTypes);
        Assert.All(entityTypes, entityType => Assert.NotNull(entityType.FindDeclaredQueryFilter("Account")));
    }
}
