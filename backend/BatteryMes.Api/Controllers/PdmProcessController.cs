using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Process;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/processes")]
public sealed class PdmProcessController(PdmProcessMasterService processes) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<PdmProcessDto>> Query(
        [FromQuery] string? processCode,
        [FromQuery] string? materialCode,
        [FromQuery] string? materialName,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return processes.Query(processCode, materialCode, materialName, pageIndex, pageSize);
    }

    [HttpGet("material-options")]
    public ActionResult<IReadOnlyList<MaterialOptionDto>> MaterialOptions()
    {
        return Ok(processes.MaterialOptions());
    }

    [HttpPost]
    public ActionResult<PdmProcessDto> Create([FromBody] SavePdmProcessRequest request)
    {
        return processes.Create(request, CurrentUser());
    }

    [HttpPut("{processNid}")]
    public ActionResult<PdmProcessDto> Update(string processNid, [FromBody] SavePdmProcessRequest request)
    {
        return processes.Update(processNid, request, CurrentUser());
    }

    [HttpDelete("{processNid}")]
    public IActionResult Delete(string processNid)
    {
        processes.Delete(processNid, CurrentUser());
        return NoContent();
    }

    [HttpGet("{processNid}/operations")]
    public ActionResult<IReadOnlyList<PdmProcessOperationDto>> Operations(string processNid)
    {
        return Ok(processes.Operations(processNid));
    }

    [HttpPost("{processNid}/operations")]
    public ActionResult<PdmProcessOperationDto> AddOperation(string processNid, [FromBody] SavePdmProcessOperationRequest request)
    {
        return processes.AddOperation(processNid, request, CurrentUser());
    }

    [HttpPut("{processNid}/operations/{processOpNid}")]
    public ActionResult<PdmProcessOperationDto> UpdateOperation(
        string processNid,
        string processOpNid,
        [FromBody] SavePdmProcessOperationRequest request)
    {
        return processes.UpdateOperation(processNid, processOpNid, request, CurrentUser());
    }

    [HttpDelete("{processNid}/operations/{processOpNid}")]
    public IActionResult DeleteOperation(string processNid, string processOpNid)
    {
        processes.DeleteOperation(processNid, processOpNid, CurrentUser());
        return NoContent();
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
