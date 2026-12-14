namespace TpmsGateway.Models;

public sealed record TireReading(
    DateTimeOffset Timestamp,
    string SensorId,
    int WheelIndex,
    double PressureBar,
    int TemperatureC,
    byte RawStatus,
    bool CrcOk,
    string RawHex);

public static class JsonDefaults
{
    public static readonly System.Text.Json.JsonSerializerOptions Options = new(System.Text.Json.JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower
    };
}
