using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Infrastructure.Persistence.Json;

public sealed record JsonDataSet
{
    public List<MonitoredChat> Chats { get; init; } = [];

    public List<KeywordRule> KeywordRules { get; init; } = [];

    public List<Alert> Alerts { get; init; } = [];
}
