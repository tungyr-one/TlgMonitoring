using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Infrastructure.Persistence.Json;

public sealed class JsonChatRepository(JsonDataStore store) : IChatRepository
{
    public async Task<MonitoredChat?> GetByIdAsync(long chatId, CancellationToken cancellationToken)
    {
        var data = await store.ReadAsync(cancellationToken);
        return data.Chats.FirstOrDefault(chat => chat.ChatId == chatId);
    }
}
