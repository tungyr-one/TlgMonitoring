using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Application.Abstractions;

public interface IChatRepository
{
    Task<MonitoredChat?> GetByIdAsync(long chatId, CancellationToken cancellationToken);
}
