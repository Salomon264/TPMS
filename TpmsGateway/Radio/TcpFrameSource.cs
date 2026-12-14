using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace TpmsGateway.Radio;

/// <summary>
/// Подключается к TCP-серверу (например ESP32/MCU с SI4432 по Wi-Fi),
/// который присылает hex-строки кадров. При разрыве — переподключается.
/// </summary>
public sealed class TcpFrameSource(string host, int port) : IFrameSource
{
    public async IAsyncEnumerable<RawFrame> ReadFramesAsync([EnumeratorCancellation] CancellationToken ct)
    {
        using var client = new TcpClient();
        await client.ConnectAsync(host, port, ct);

        using var reader = new StreamReader(client.GetStream());

        await foreach (var frame in new HexLineFrameSource(reader).ReadFramesAsync(ct))
        {
            yield return frame;
        }
    }
}
