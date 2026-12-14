namespace TpmsGateway.Protocol;

/// <summary>Сборка кадра TPMS с корректным CRC (для симулятора и тестов).</summary>
public static class TpmsFrameBuilder
{
    public static byte[] Build(ushort sensorId, int wheelIndex, int adc, int temperatureC, byte status)
    {
        var frame = new byte[TpmsFrameParser.FrameLength];
        frame[0] = TpmsFrameParser.SyncByte0;
        frame[1] = TpmsFrameParser.SyncByte1;
        frame[2] = (byte)(sensorId >> 8);
        frame[3] = (byte)sensorId;
        frame[4] = 0x0C;
        frame[5] = (byte)((((adc >> 8) & 1) << 7) | (wheelIndex & 0x7F));
        frame[6] = (byte)adc;
        frame[7] = unchecked((byte)(sbyte)temperatureC);
        frame[8] = status;
        frame[9] = Crc8.Compute(frame.AsSpan(0, 9));
        return frame;
    }
}
