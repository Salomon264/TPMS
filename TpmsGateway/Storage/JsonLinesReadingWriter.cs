using System.Text.Json;
using Microsoft.Extensions.Options;
using TpmsGateway.Models;
using TpmsGateway.Options;

namespace TpmsGateway.Storage;

/// <summary>Дописывает показания в файл JSON Lines (одна JSON-запись на строку).</summary>
public sealed class JsonLinesReadingWriter(IOptions<TpmsOptions> options)
{
    private readonly string _path = Path.GetFullPath(options.Value.ReadingsPath);
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task AppendAsync(TireReading reading, CancellationToken ct)
    {
        var line = JsonSerializer.Serialize(reading, JsonDefaults.Options) + "\n";

        await _gate.WaitAsync(ct);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            await File.AppendAllTextAsync(_path, line, ct);
        }
        finally
        {
            _gate.Release();
        }
    }
}
