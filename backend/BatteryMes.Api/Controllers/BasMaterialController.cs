using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/materials")]
public sealed class BasMaterialController(BasMaterialService materials) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<BasMaterialDto>> Query(
        [FromQuery] string? materialCode,
        [FromQuery] string? materialName,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return materials.Query(materialCode, materialName, pageIndex, pageSize);
    }

    [HttpGet("{materialNid}")]
    public ActionResult<BasMaterialDto> Get(string materialNid)
    {
        return materials.Get(materialNid);
    }

    [HttpPost]
    public ActionResult<BasMaterialDto> Create([FromBody] SaveBasMaterialRequest request)
    {
        return materials.Create(request, CurrentUser());
    }

    [HttpPut("{materialNid}")]
    public ActionResult<BasMaterialDto> Update(string materialNid, [FromBody] SaveBasMaterialRequest request)
    {
        return materials.Update(materialNid, request, CurrentUser());
    }

    [HttpDelete("{materialNid}")]
    public IActionResult Delete(string materialNid)
    {
        materials.Delete(materialNid, CurrentUser());
        return NoContent();
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
