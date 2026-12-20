using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Tempo.Messaging.Outbox;

internal sealed partial class OutboxPublisherService<TContext>(
    IServiceProvider services,
    OutboxSignal<TContext> signal,
    ILogger<OutboxPublisherService<TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    private static readonly TimeSpan SweepInterval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (services.GetService<IMessageSender>() is null)
        {
            LogNotConfigured(typeof(TContext).Name);
            return;
        }

        var publisher = ActivatorUtilities.CreateInstance<OutboxPublisher<TContext>>(services);
        while (!stoppingToken.IsCancellationRequested)
        {
            var sent = 0;
            try
            {
                sent = await publisher.PublishPendingAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogRunFailed(exception, typeof(TContext).Name);
            }

            if (sent < OutboxPublisher<TContext>.BatchSize)
            {
                await signal.WaitAsync(SweepInterval, stoppingToken);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Service Bus isn't configured, so the {Context} outbox isn't published.")]
    private partial void LogNotConfigured(string context);

    [LoggerMessage(Level = LogLevel.Error, Message = "Publishing the {Context} outbox failed; it is retried on the next run.")]
    private partial void LogRunFailed(Exception exception, string context);
}
