using System.Runtime.CompilerServices;

namespace TpmsGateway.Radio;

/// <summary>
/// Читает строки с hex-кадрами (например "15B937740C833C18025C") из TextReader.
/// Пустые строки и строки с '#' пропускаются.
/// </summary>
public sealed class HexLineFrameSource(TextReader reader) : IFrameSource
{
    public async IAsyncEnumerable<RawFrame> ReadFramesAsync([EnumeratorCancellation] CancellationToken ct)
    {
        while (true)
        {
            var line = await reader.ReadLineAsync(ct);
            if (line is null) yield break;

            line = line.Trim().Replace(" ", string.Empty);
            if (line.Length == 0 || line.StartsWith('#')) continue;

            byte[] bytes;
            try
            {
                bytes = Convert.FromHexString(line);
            }
            catch (FormatException)
            {
                continue;
            }

            yield return new RawFrame(bytes, DateTimeOffset.Now);
        }
    }
}
