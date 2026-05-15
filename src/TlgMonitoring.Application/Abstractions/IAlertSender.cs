using TlgMonitoring.Domain.Entities;
using TlgMonitoring.Domain.ValueObjects;

namespace TlgMonitoring.Application.Abstractions;

public interface IAlertSender
{
    Task SendAsync(Alert alert, MessageEvent message, CancellationToken cancellationToken);
}
