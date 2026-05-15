using TlgMonitoring.Application.Abstractions;
using TlgMonitoring.Domain.Entities;

namespace TlgMonitoring.Infrastructure.Persistence.Json;

public sealed class JsonAlertRepository(JsonDataStore store) : IAlertRepository
{
    public async Task AddAsync(Alert alert, CancellationToken cancellationToken)
    {
        var data = await store.ReadAsync(cancellationToken);

        data.Alerts.Add(alert);

        await store.WriteAsync(data, cancellationToken);
    }
}
