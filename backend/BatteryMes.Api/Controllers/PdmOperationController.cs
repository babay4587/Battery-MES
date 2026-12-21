using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Process;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/operations")]
public sealed class PdmOperationController(PdmOperationService operations) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<PdmOperationDto>> Query(
        [FromQuery] string? operationCode,
        [FromQuery] string? operationName,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return operations.Query(operationCode, operationName, pageIndex, pageSize);
    }

    [HttpGet("options")]
    public ActionResult<IReadOnlyList<PdmOperationOptionDto>> Options()
    {
        return Ok(operations.Options());
    }

    [HttpPost]
    public ActionResult<PdmOperationDto> Create([FromBody] SavePdmOperationRequest request)
    {
        return operations.Create(request, CurrentUser());
    }

    [HttpPut("{operationNid}")]
    public ActionResult<PdmOperationDto> Update(string operationNid, [FromBody] SavePdmOperationRequest request)
    {
        return operations.Update(operationNid, request, CurrentUser());
    }

    [HttpDelete("{operationNid}")]
    public IActionResult Delete(string operationNid)
    {
        operations.Delete(operationNid, CurrentUser());
        return NoContent();
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
