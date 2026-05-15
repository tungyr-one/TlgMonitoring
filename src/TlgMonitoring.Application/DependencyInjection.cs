using Microsoft.Extensions.DependencyInjection;
using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Application.Services;

namespace TlgMonitoring.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IKeywordMatcher, KeywordMatcher>();
        // scoped because works with db
        services.AddScoped<IMonitoringService, MonitoringService>();

        return services;
    }
}
