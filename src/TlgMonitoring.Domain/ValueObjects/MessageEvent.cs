namespace TlgMonitoring.Domain.ValueObjects;

public sealed record MessageEvent
{
    public long ChatId { get; init; }

    public string? ChatTitle { get; init; }

    public int MessageId { get; init; }

    public long? SenderUserId { get; init; }

    public string? SenderDisplayName { get; init; }

    public string Text { get; init; } = string.Empty;

    public DateTimeOffset SentAt { get; init; }
}
