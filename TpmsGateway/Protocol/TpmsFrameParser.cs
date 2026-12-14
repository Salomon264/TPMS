using TpmsGateway.Models;

namespace TpmsGateway.Protocol;

/// <summary>
/// Разбор 10-байтового кадра TPMS (уже декодированного из Manchester).
///
/// Раскладка (индексы с нуля), по статье:
///   [0..1] синхрослово 0x15 0xB9
///   [2..3] ID датчика (16 бит)
///   [4]    постоянный байт (0x0C в примере статьи)
///   [5]    бит 7 — старший бит давления, биты 0..6 — номер колеса (0..3)
///   [6]    младший байт давления
///   [7]    температура, int8, °C
///   [8]    статусные биты (частично не расшифрованы)
///   [9]    CRC-8 по байтам 0..8
///
/// Давление: ADC = старший_бит*256 + байт[6], P = (ADC − 97) / 100 бар.
/// </summary>
public static class TpmsFrameParser
{
    public const int FrameLength = 10;
    public const byte SyncByte0 = 0x15;
    public const byte SyncByte1 = 0xB9;

    public static TireReading Parse(ReadOnlySpan<byte> frame, DateTimeOffset timestamp)
    {
        if (frame.Length != FrameLength)
            throw new FormatException($"Ожидалось {FrameLength} байт, получено {frame.Length}.");

        if (frame[0] != SyncByte0 || frame[1] != SyncByte1)
            throw new FormatException($"Неверное синхрослово: {frame[0]:X2} {frame[1]:X2}.");

        bool crcOk = Crc8.Compute(frame[..9]) == frame[9];

        string sensorId = $"{frame[2]:X2}{frame[3]:X2}";
        int wheelIndex = frame[5] & 0x7F;
        int adc = ((frame[5] >> 7) << 8) | frame[6];
        double pressureBar = Math.Max(0, Math.Round((adc - 97) / 100.0, 2));
        int temperatureC = (sbyte)frame[7];

        return new TireReading(
            Timestamp: timestamp,
            SensorId: sensorId,
            WheelIndex: wheelIndex,
            PressureBar: pressureBar,
            TemperatureC: temperatureC,
            RawStatus: frame[8],
            CrcOk: crcOk,
            RawHex: Convert.ToHexString(frame));
    }
}
