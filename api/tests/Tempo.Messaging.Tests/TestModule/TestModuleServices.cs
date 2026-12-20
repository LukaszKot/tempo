using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tempo.Messaging.Tests.TestModule;

public static class TestModuleServices
{
    public static ServiceProvider Create(
        Action<DbContextOptionsBuilder> useDatabase,
        Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOutbox<TestDbContext, WidgetEventMapper>();
        services.AddDbContext<TestDbContext>((provider, options) =>
        {
            useDatabase(options);
            options.UseOutbox<TestDbContext>(provider);
        });
        configure?.Invoke(services);

        return services.BuildServiceProvider();
    }

    public static async Task<Widget> SaveWidgetAsync(this IServiceProvider services, Guid accountId, DateTimeOffset occurredAt)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        var widget = Widget.Create(accountId, occurredAt);
        context.Widgets.Add(widget);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        return widget;
    }

    public static async Task<T> QueryAsync<T>(this IServiceProvider services, Func<TestDbContext, Task<T>> query)
    {
        await using var scope = services.CreateAsyncScope();

        return await query(scope.ServiceProvider.GetRequiredService<TestDbContext>());
    }
}
