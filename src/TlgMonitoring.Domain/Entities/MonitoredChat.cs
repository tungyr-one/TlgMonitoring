using TlgMonitoring.Domain.Enums;

namespace TlgMonitoring.Domain.Entities;

public sealed record MonitoredChat
{
    public long ChatId { get; init; }

    public string? Title { get; init; }

    public MonitoredChatType Type { get; init; }

    public bool IsEnabled { get; init; } = true;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
