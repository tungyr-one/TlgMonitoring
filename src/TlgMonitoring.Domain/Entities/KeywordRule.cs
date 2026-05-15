namespace TlgMonitoring.Domain.Entities;

public sealed record KeywordRule
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Keyword { get; init; } = string.Empty;

    public bool IsEnabled { get; init; } = true;

    public bool CaseSensitive { get; init; }

    public bool WholeWord { get; init; }

    public long? ChatId { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
