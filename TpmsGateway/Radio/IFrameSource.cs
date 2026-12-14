namespace TpmsGateway.Radio;

public readonly record struct RawFrame(byte[] Bytes, DateTimeOffset Timestamp);

/// <summary>Источник кадров: SI4432 через MCU, RTL-SDR-декодер, симулятор и т.п.</summary>
public interface IFrameSource
{
    IAsyncEnumerable<RawFrame> ReadFramesAsync(CancellationToken ct);
}
