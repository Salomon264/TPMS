using TpmsGateway.Models;
using TpmsGateway.Protocol;
using TpmsGateway.Radio;
using TpmsGateway.Realtime;
using TpmsGateway.Storage;

namespace TpmsGateway.Services;

/// <summary>
/// Фоновый сервис: берёт кадры из источника, проверяет CRC, разбирает,
/// обновляет память, пишет в JSON Lines и рассылает по WebSocket.
/// </summary>
public sealed class TpmsReceiverService(
    IFrameSource source,
    ReadingStore store,
    JsonLinesReadingWriter writer,
    ReadingBroadcaster broadcaster,
    ILogger<TpmsReceiverService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await foreach (var frame in source.ReadFramesAsync(stoppingToken))
                {
                    await HandleAsync(frame, stoppingToken);
                }

                logger.LogInformation("Источник кадров завершился.");
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка источника кадров, повтор через 5 с.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task HandleAsync(RawFrame frame, CancellationToken ct)
    {
        TireReading reading;
        try
        {
            reading = TpmsFrameParser.Parse(frame.Bytes, frame.Timestamp);
        }
        catch (FormatException ex)
        {
            logger.LogDebug("Кадр отброшен: {Message}", ex.Message);
            return;
        }

        if (!reading.CrcOk)
        {
            logger.LogDebug("CRC не совпал: {Hex}", reading.RawHex);
            return;
        }

        store.Add(reading);
        broadcaster.Publish(reading);
        await writer.AppendAsync(reading, ct);

        logger.LogInformation(
            "Датчик {Sensor}, колесо {Wheel}: {Pressure:F2} бар, {Temp} °C",
            reading.SensorId, reading.WheelIndex, reading.PressureBar, reading.TemperatureC);
    }
}
