using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Messaging.Dispatch;

namespace Tempo.Api.Tests;

public class MessagingRegistrationTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void The_API_dispatches_integration_events() =>
        Assert.NotNull(factory.Services.GetService<IntegrationEventDispatcher>());
}
