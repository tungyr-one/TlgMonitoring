using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Infrastructure.Persistence.Json;

public sealed class JsonKeywordRuleRepository(JsonDataStore store) : IKeywordRuleRepository
{
    public async Task<IReadOnlyCollection<KeywordRule>> GetActiveForChatAsync(long chatId, CancellationToken cancellationToken)
    {
        var data = await store.ReadAsync(cancellationToken);

        return data.KeywordRules
            .Where(rule => rule.IsEnabled && (rule.ChatId is null || rule.ChatId == chatId))
            .ToArray();
    }
}
