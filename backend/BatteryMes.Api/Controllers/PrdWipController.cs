using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Wip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/wip")]
public sealed class PrdWipController(PrdWipExecutionService wip) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<WipCellDto>> Query(
        [FromQuery] string? orderNo,
        [FromQuery] string? lotNo,
        [FromQuery] string? currOperation,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return wip.Query(orderNo, lotNo, currOperation, pageIndex, pageSize);
    }

    [HttpGet("equipment-options")]
    public ActionResult<IReadOnlyList<WipEquipmentOption>> EquipmentOptions()
    {
        return Ok(wip.EquipmentOptions());
    }

    [HttpGet("orders/{orderNo}/route")]
    public ActionResult<IReadOnlyList<WipRouteOperation>> Route(string orderNo)
    {
        return Ok(wip.Route(orderNo));
    }

    [HttpGet("{lotNo}")]
    public ActionResult<WipCellDto> Get(string lotNo)
    {
        return wip.Get(lotNo);
    }

    [HttpPost("move-in")]
    public ActionResult<WipCellDto> MoveIn([FromBody] SaveWipMoveRequest request)
    {
        return wip.MoveIn(request, CurrentUser());
    }

    [HttpPost("move-out")]
    public ActionResult<WipCellDto> MoveOut([FromBody] SaveWipMoveRequest request)
    {
        return wip.MoveOut(request, CurrentUser());
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
