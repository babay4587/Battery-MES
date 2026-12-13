using System.Text.Json;
using BatteryMes.Api.Equipment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/Common")]
public sealed class CommonController(ProbeCommonService probe) : ControllerBase
{
    [HttpPost("SendDataToMES")]
    public IActionResult SendDataToMES([FromQuery] string? source, [FromQuery] string? type, [FromBody] JsonElement? value)
    {
        return new JsonResult(probe.SendDataToMES(source, type, value), HeartbeatJson.Options);
    }

    [HttpGet("TestPgSql")]
    [HttpPost("TestPgSql")]
    public IActionResult TestPgSql()
    {
        return new JsonResult(probe.TestPgSql(), HeartbeatJson.Options);
    }
}
