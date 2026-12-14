using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using TpmsGateway.Models;
using TpmsGateway.Options;

namespace TpmsGateway.Storage;

/// <summary>Последние значения по каждому датчику и кольцевой буфер недавних показаний.</summary>
public sealed class ReadingStore(IOptions<TpmsOptions> options)
{
    private readonly ConcurrentDictionary<string, TireReading> _latest = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentQueue<TireReading> _recent = new();
    private readonly int _capacity = options.Value.RecentCapacity;

    public void Add(TireReading reading)
    {
        _latest[reading.SensorId] = reading;
        _recent.Enqueue(reading);
        while (_recent.Count > _capacity && _recent.TryDequeue(out _)) { }
    }

    public IReadOnlyList<TireReading> Latest() =>
        _latest.Values.OrderBy(r => r.WheelIndex).ToList();

    public TireReading? GetLatest(string sensorId) =>
        _latest.TryGetValue(sensorId, out var reading) ? reading : null;

    /// <summary>Самые новые показания первыми.</summary>
    public IReadOnlyList<TireReading> Recent(int limit) =>
        _recent.Reverse().Take(limit).ToList();
}
