using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Application.Abstractions;

public interface IAlertRepository
{
    Task AddAsync(Alert alert, CancellationToken cancellationToken);
}
