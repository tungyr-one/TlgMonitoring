using TlgMonitoring.Domain.ValueObjects;

namespace TlgMonitoring.Application.Abstractions;

public interface IMonitoringService
{
    Task ProcessAsync(MessageEvent message, CancellationToken cancellationToken);
}
