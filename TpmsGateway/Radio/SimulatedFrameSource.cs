using System.Runtime.CompilerServices;
using TpmsGateway.Protocol;

namespace TpmsGateway.Radio;

/// <summary>
/// Имитирует датчики давления на водонапорной башне.
/// Каждый датчик стоит на своей высоте относительно уровня воды: P = ρ·g·h.
/// Температура воды меняется медленно, около 10 °C.
/// </summary>
public sealed class SimulatedFrameSource(TimeSpan interval, IReadOnlyList<double> heightsM) : IFrameSource
{
    private const double BarPerMeter = 1000 * 9.81 / 100_000; // ρ·g/1e5 ≈ 0.0981 бар на метр

    public async IAsyncEnumerable<RawFrame> ReadFramesAsync([EnumeratorCancellation] CancellationToken ct)
    {
        int tick = 0;
        while (!ct.IsCancellationRequested)
        {
            for (int i = 0; i < heightsM.Count; i++)
            {
                double pressureBar = heightsM[i] * BarPerMeter + 0.01 * Math.Sin(tick / 5.0 + i);
                int adc = (int)Math.Round(pressureBar * 100) + 97;
                int waterTemp = (int)Math.Round(10 + 2 * Math.Sin(tick / 30.0));
                ushort sensorId = (ushort)(0x0A00 + i);

                var bytes = TpmsFrameBuilder.Build(sensorId, wheelIndex: i, adc, waterTemp, status: 0x02);
                yield return new RawFrame(bytes, DateTimeOffset.Now);
            }

            tick++;
            await Task.Delay(interval, ct);
        }
    }
}
