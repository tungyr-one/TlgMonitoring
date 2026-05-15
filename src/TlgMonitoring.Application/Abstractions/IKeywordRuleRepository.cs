using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Application.Abstractions;

public interface IKeywordRuleRepository
{
    Task<IReadOnlyCollection<KeywordRule>> GetActiveForChatAsync(long chatId, CancellationToken cancellationToken);
}
