using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Infrastructure.Configuration;
using TlgMonitoring.Infrastructure.Persistence.Json;
using TlgMonitoring.Infrastructure.Telegram;

namespace TlgMonitoring.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IConfigureOptions<JsonStorageOptions>, ConfigureJsonStorageOptions>();
        services.AddSingleton<JsonDataStore>();
        services.AddScoped<IChatRepository, JsonChatRepository>();
        services.AddScoped<IKeywordRuleRepository, JsonKeywordRuleRepository>();
        services.AddScoped<IAlertRepository, JsonAlertRepository>();
        services.AddScoped<IAlertSender, TelegramAlertSender>();

        return services;
    }

    private sealed class ConfigureJsonStorageOptions(IOptions<BotOptions> botOptions)
        : IConfigureOptions<JsonStorageOptions>
    {
        public void Configure(JsonStorageOptions options)
        {
            options.DataDirectory = botOptions.Value.DataDirectory;
        }
    }
}
