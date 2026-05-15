namespace TlgMonitoring.Infrastructure.Configuration;

public sealed class BotOptions
{
    public const string SectionName = "Bot";

    public string Token { get; init; } = string.Empty;

    public long[] AlertRecipientChatIds { get; init; } = [];

    public string StorageProvider { get; init; } = "Json";

    public string DataDirectory { get; init; } = "data";
}
