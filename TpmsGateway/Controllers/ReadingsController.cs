using Microsoft.AspNetCore.Mvc;
using TpmsGateway.Models;
using TpmsGateway.Storage;

namespace TpmsGateway.Controllers;

[ApiController]
[Route("api/readings")]
public sealed class ReadingsController(ReadingStore store) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<TireReading> Get([FromQuery] int? limit) =>
        store.Recent(Math.Clamp(limit ?? 100, 1, 1000));
}
