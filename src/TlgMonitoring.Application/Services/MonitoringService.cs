using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Domain.Entities;
using TlgMonitoring.Domain.ValueObjects;

namespace TlgMonitoring.Application.Services;

public sealed class MonitoringService(
    IChatRepository chats,
    IKeywordRuleRepository keywordRules,
    IKeywordMatcher keywordMatcher,
    IAlertRepository alerts,
    IAlertSender alertSender) : IMonitoringService
{
    public async Task ProcessAsync(MessageEvent message, CancellationToken cancellationToken)
    {
        MonitoredChat? chat = await chats.GetByIdAsync(message.ChatId, cancellationToken);

        if (chat is null || !chat.IsEnabled)
        {
            return;
        }

        IReadOnlyCollection<KeywordRule>? activeRules = await keywordRules.GetActiveForChatAsync(message.ChatId, cancellationToken);
        IReadOnlyCollection<Models.KeywordMatch>? matches = keywordMatcher.Match(message.Text, activeRules);

        foreach (Models.KeywordMatch match in matches)
        {
            Alert alert = new()
            {
                ChatId = message.ChatId,
                MessageId = message.MessageId,
                KeywordRuleId = match.Rule.Id,
                MatchedKeyword = match.MatchedKeyword,
                MessageTextSnippet = CreateSnippet(message.Text)
            };

            await alerts.AddAsync(alert, cancellationToken);
            await alertSender.SendAsync(alert, message, cancellationToken);
        }
    }

    private static string CreateSnippet(string text)
    {
        const int maxLength = 240;

        if (text.Length <= maxLength)
        {
            return text;
        }

        return string.Concat(text.AsSpan(0, maxLength - 3), "...");
    }
}
