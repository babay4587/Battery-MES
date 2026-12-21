using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Process;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/material-boms")]
public sealed class PdmMaterialBomController(PdmMaterialBomService boms) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<PdmMaterialBomDto>> Query(
        [FromQuery] string? materialCode,
        [FromQuery] string? materialName,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return boms.Query(materialCode, materialName, pageIndex, pageSize);
    }

    [HttpPost]
    public ActionResult<PdmMaterialBomDto> Create([FromBody] SavePdmMaterialBomRequest request)
    {
        return boms.Create(request, CurrentUser());
    }

    [HttpPut("{materialBomNid}")]
    public ActionResult<PdmMaterialBomDto> Update(string materialBomNid, [FromBody] SavePdmMaterialBomRequest request)
    {
        return boms.Update(materialBomNid, request, CurrentUser());
    }

    [HttpDelete("{materialBomNid}")]
    public IActionResult Delete(string materialBomNid)
    {
        boms.Delete(materialBomNid, CurrentUser());
        return NoContent();
    }

    [HttpGet("{materialBomNid}/items")]
    public ActionResult<IReadOnlyList<PdmMaterialBomItemDto>> Items(string materialBomNid)
    {
        return Ok(boms.Items(materialBomNid));
    }

    [HttpPost("{materialBomNid}/items")]
    public ActionResult<PdmMaterialBomItemDto> AddItem(string materialBomNid, [FromBody] SavePdmMaterialBomItemRequest request)
    {
        return boms.AddItem(materialBomNid, request, CurrentUser());
    }

    [HttpPut("{materialBomNid}/items/{itemNid}")]
    public ActionResult<PdmMaterialBomItemDto> UpdateItem(
        string materialBomNid,
        string itemNid,
        [FromBody] SavePdmMaterialBomItemRequest request)
    {
        return boms.UpdateItem(materialBomNid, itemNid, request, CurrentUser());
    }

    [HttpDelete("{materialBomNid}/items/{itemNid}")]
    public IActionResult DeleteItem(string materialBomNid, string itemNid)
    {
        boms.DeleteItem(materialBomNid, itemNid, CurrentUser());
        return NoContent();
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
