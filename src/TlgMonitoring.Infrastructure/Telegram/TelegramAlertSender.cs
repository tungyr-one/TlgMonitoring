using Microsoft.Extensions.Logging;
using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Domain.Entities;
using TlgMonitoring.Domain.ValueObjects;

namespace TlgMonitoring.Infrastructure.Telegram;

public sealed class TelegramAlertSender(ILogger<TelegramAlertSender> logger) : IAlertSender
{
    public Task SendAsync(Alert alert, MessageEvent message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Alert {AlertId}: keyword '{Keyword}' matched in chat {ChatId}, message {MessageId}",
            alert.Id,
            alert.MatchedKeyword,
            message.ChatId,
            message.MessageId);

        return Task.CompletedTask;
    }
}
