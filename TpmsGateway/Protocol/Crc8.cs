namespace TpmsGateway.Protocol;

/// <summary>
/// CRC-8 из статьи «Исследование протокола TPMS»: полином 0x2F, init 0x43,
/// без отражения входа/выхода и без XOR на выходе.
/// </summary>
public static class Crc8
{
    public const byte Polynomial = 0x2F;
    public const byte InitialValue = 0x43;

    public static byte Compute(ReadOnlySpan<byte> data)
    {
        byte crc = InitialValue;
        foreach (var b in data)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++)
            {
                crc = (crc & 0x80) != 0
                    ? (byte)((crc << 1) ^ Polynomial)
                    : (byte)(crc << 1);
            }
        }
        return crc;
    }
}
