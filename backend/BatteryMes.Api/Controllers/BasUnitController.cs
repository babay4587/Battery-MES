using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/units")]
public sealed class BasUnitController(BasUnitService units) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<BasUnitDto>> Query(
        [FromQuery] string? unitCode,
        [FromQuery] string? unitName,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return units.Query(unitCode, unitName, pageIndex, pageSize);
    }

    [HttpGet("options")]
    public ActionResult<IReadOnlyList<BasUnitOptionDto>> Options()
    {
        return Ok(units.Options());
    }

    [HttpPost]
    public ActionResult<BasUnitDto> Create([FromBody] SaveBasUnitRequest request)
    {
        return units.Create(request, CurrentUser());
    }

    [HttpPut("{id}")]
    public ActionResult<BasUnitDto> Update(string id, [FromBody] SaveBasUnitRequest request)
    {
        return units.Update(id, request, CurrentUser());
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        units.Delete(id, CurrentUser());
        return NoContent();
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
