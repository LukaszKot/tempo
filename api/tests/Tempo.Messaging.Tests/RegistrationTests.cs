using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Messaging.Tests.TestModule;

namespace Tempo.Messaging.Tests;

public class RegistrationTests
{
    [Fact]
    public void Services_validate_without_Service_Bus_configured()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddTempoMessaging(new ConfigurationBuilder().Build())
            .AddOutbox<TestDbContext, WidgetEventMapper>()
            .AddIntegrationEventHandler<WidgetCreatedEvent, RecordingHandler, TestDbContext>()
            .AddDbContext<TestDbContext>((provider, options) => options
                .UseInMemoryDatabase(nameof(RegistrationTests))
                .UseOutbox<TestDbContext>(provider));

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        Assert.NotNull(provider);
    }
}
