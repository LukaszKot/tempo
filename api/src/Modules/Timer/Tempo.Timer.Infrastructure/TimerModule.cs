using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Tempo.Timer.Infrastructure;

public static class TimerModule
{
    public static IServiceCollection AddTimerModule(this IServiceCollection services, IConfiguration configuration) =>
        services;
}
