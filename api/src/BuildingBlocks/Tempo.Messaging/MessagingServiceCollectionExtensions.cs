using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Tempo.Messaging.Dispatch;
using Tempo.Messaging.Outbox;
using Tempo.Messaging.ServiceBus;
using Tempo.SharedKernel.Accounts;
using Tempo.SharedKernel.Messaging;

namespace Tempo.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddTempoMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        AddDispatch(services);

        var options = configuration.GetSection(ServiceBusOptions.Section).Get<ServiceBusOptions>();
        if (options is not { IsConfigured: true })
        {
            return services;
        }

        services.AddSingleton(options);
        services.AddSingleton(_ => options.CreateClient());
        services.AddSingleton<IMessageSender, ServiceBusMessageSender>();
        services.AddHostedService<ServiceBusConsumer>();

        return services;
    }

    public static IServiceCollection AddOutbox<TContext, TMapper>(this IServiceCollection services)
        where TContext : DbContext
        where TMapper : class, IIntegrationEventMapper<TContext>
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IIntegrationEventMapper<TContext>, TMapper>();
        services.AddSingleton<OutboxSignal<TContext>>();
        services.AddSingleton<OutboxInterceptor<TContext>>();
        services.AddSingleton<OutboxPublisher<TContext>>();
        services.AddHostedService<OutboxPublisherService<TContext>>();

        return services;
    }

    public static IServiceCollection AddIntegrationEventHandler<TEvent, THandler, TContext>(this IServiceCollection services)
        where TEvent : IIntegrationEvent<TEvent>
        where THandler : class, IIntegrationEventHandler<TEvent>
        where TContext : DbContext
    {
        AddDispatch(services);
        services.TryAddScoped<THandler>();
        services.AddSingleton<IntegrationEventHandlerRegistration, IntegrationEventHandlerRegistration<TEvent, THandler, TContext>>();

        return services;
    }

    public static DbContextOptionsBuilder UseOutbox<TContext>(this DbContextOptionsBuilder options, IServiceProvider services)
        where TContext : DbContext =>
        options.AddInterceptors(services.GetRequiredService<OutboxInterceptor<TContext>>());

    private static void AddDispatch(IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<AccountContext>();
        services.TryAddSingleton<IntegrationEventDispatcher>();
    }
}
