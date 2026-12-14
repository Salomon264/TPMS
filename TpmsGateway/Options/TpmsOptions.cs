namespace TpmsGateway.Options;

public sealed class TpmsOptions
{
    public const string SectionName = "Tpms";

    /// <summary>Simulator | Stdin | Tcp</summary>
    public string Source { get; set; } = "Simulator";

    public int SimulatorIntervalSeconds { get; set; } = 2;

    /// <summary>Высоты датчиков на башне над уровнем воды, в метрах (для Source=Simulator).</summary>
    public double[] SimulatorTowerHeightsM { get; set; } = Array.Empty<double>(); // пусто: ASP.NET дописывает значения из конфига к умолчанию

    /// <summary>Для Source=Tcp: адрес MCU/ESP32, который шлёт hex-кадры.</summary>
    public string TcpHost { get; set; } = "192.168.1.50";

    public int TcpPort { get; set; } = 5000;

    /// <summary>Путь к файлу JSON Lines (одна запись на строку).</summary>
    public string ReadingsPath { get; set; } = "data/readings.jsonl";

    /// <summary>Сколько последних показаний держать в памяти для /api/readings.</summary>
    public int RecentCapacity { get; set; } = 1000;
}
