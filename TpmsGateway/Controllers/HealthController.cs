using Microsoft.AspNetCore.Mvc;
using TpmsGateway.Storage;

namespace TpmsGateway.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController(ReadingStore store) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(new { status = "ok", sensors = store.Latest().Count });
}
