namespace TlgMonitoring.Domain.Entities;

public sealed record Alert
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public long ChatId { get; init; }

    public int MessageId { get; init; }

    public Guid KeywordRuleId { get; init; }

    public string MatchedKeyword { get; init; } = string.Empty;

    public string MessageTextSnippet { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
