using System.Text.Json;
using Microsoft.Extensions.Options;

namespace TlgMonitoring.Infrastructure.Persistence.Json;

public sealed class JsonDataStore(IOptions<JsonStorageOptions> options)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly SemaphoreSlim _gate = new(1, 1);

    private string FilePath => Path.Combine(options.Value.DataDirectory, "monitoring-data.json");

    public async Task<JsonDataSet> ReadAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (!File.Exists(FilePath))
            {
                return new JsonDataSet();
            }

            await using var stream = File.OpenRead(FilePath);
            return await JsonSerializer.DeserializeAsync<JsonDataSet>(stream, SerializerOptions, cancellationToken)
                ?? new JsonDataSet();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task WriteAsync(JsonDataSet dataSet, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            Directory.CreateDirectory(options.Value.DataDirectory);

            await using var stream = File.Create(FilePath);
            await JsonSerializer.SerializeAsync(stream, dataSet, SerializerOptions, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }
}
