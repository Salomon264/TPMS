using Microsoft.AspNetCore.Mvc;
using TpmsGateway.Models;
using TpmsGateway.Storage;

namespace TpmsGateway.Controllers;

[Route("api/sensors")]
public sealed class SensorsController(ReadingStore store) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<TireReading> GetAll() => store.Latest();

    [HttpGet("{sensorId}/latest")]
    public ActionResult<TireReading> GetLatest(string sensorId) =>
        store.GetLatest(sensorId) is { } reading ? Ok(reading) : NotFound();
}
