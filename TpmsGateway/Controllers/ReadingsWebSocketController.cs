using System.Net.WebSockets;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TpmsGateway.Models;
using TpmsGateway.Realtime;

namespace TpmsGateway.Controllers;

[ApiController]
[Route("ws/readings")]
public sealed class ReadingsWebSocketController(ReadingBroadcaster broadcaster) : ControllerBase
{
    // WebSocket: каждое новое валидное показание приходит клиенту как JSON-текст.
    [HttpGet]
    public async Task Get(CancellationToken ct)
    {
        var ctx = HttpContext;
        if (!ctx.WebSockets.IsWebSocketRequest)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
        using var subscription = broadcaster.Subscribe();

        try
        {
            await foreach (var reading in subscription.Reader.ReadAllAsync(ct))
            {
                var payload = JsonSerializer.SerializeToUtf8Bytes(reading, JsonDefaults.Options);
                await socket.SendAsync(payload, WebSocketMessageType.Text, endOfMessage: true, ct);
            }
        }
        catch (OperationCanceledException) { }
        catch (WebSocketException) { }
    }
}
