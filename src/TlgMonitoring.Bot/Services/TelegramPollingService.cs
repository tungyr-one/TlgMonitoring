using Microsoft.Extensions.Options;
using TlgMonitoring.Infrastructure.Configuration;

namespace TlgMonitoring.Bot.Services;

public sealed class TelegramPollingService(
    IOptions<BotOptions> options,
    ILogger<TelegramPollingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(options.Value.Token))
        {
            logger.LogWarning("Telegram bot token is not configured. Set Bot:Token before enabling polling.");
            return;
        }

        logger.LogInformation("Telegram polling service is ready. Telegram.Bot receive loop will be added next.");

        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }
}
