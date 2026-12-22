using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Process;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/recipes")]
public sealed class PdmRecipeController(PdmRecipeService recipes) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<PdmRecipeDto>> Query(
        [FromQuery] string? recipeCode,
        [FromQuery] string? recipeName,
        [FromQuery] string? materialCode,
        [FromQuery] string? processCode,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return recipes.Query(recipeCode, recipeName, materialCode, processCode, pageIndex, pageSize);
    }

    [HttpGet("process-options")]
    public ActionResult<IReadOnlyList<PdmRecipeProcessOptionDto>> ProcessOptions()
    {
        return Ok(recipes.ProcessOptions());
    }

    [HttpGet("process-options/{processNid}/operations")]
    public ActionResult<IReadOnlyList<PdmRecipeProcessOpOptionDto>> ProcessOperationOptions(string processNid)
    {
        return Ok(recipes.ProcessOperationOptions(processNid));
    }

    [HttpGet("material-options")]
    public ActionResult<IReadOnlyList<MaterialOptionDto>> MaterialOptions()
    {
        return Ok(recipes.MaterialOptions());
    }

    [HttpGet("{recipeNid}")]
    public ActionResult<PdmRecipeDto> Get(string recipeNid)
    {
        return recipes.Get(recipeNid);
    }

    [HttpPost]
    public ActionResult<PdmRecipeDto> Create([FromBody] SavePdmRecipeRequest request)
    {
        return recipes.Create(request, CurrentUser());
    }

    [HttpPut("{recipeNid}")]
    public ActionResult<PdmRecipeDto> Update(string recipeNid, [FromBody] SavePdmRecipeRequest request)
    {
        return recipes.Update(recipeNid, request, CurrentUser());
    }

    [HttpPost("{recipeNid}/copy")]
    public ActionResult<PdmRecipeDto> Copy(string recipeNid)
    {
        return recipes.Copy(recipeNid, CurrentUser());
    }

    [HttpDelete("{recipeNid}")]
    public IActionResult Delete(string recipeNid)
    {
        recipes.Delete(recipeNid, CurrentUser());
        return NoContent();
    }

    [HttpGet("{recipeNid}/steps")]
    public ActionResult<IReadOnlyList<PdmRecipeStepDto>> Steps(string recipeNid)
    {
        return Ok(recipes.Steps(recipeNid));
    }

    [HttpPost("{recipeNid}/steps")]
    public ActionResult<PdmRecipeStepDto> CreateStep(string recipeNid, [FromBody] SavePdmRecipeStepRequest request)
    {
        return recipes.CreateStep(recipeNid, request, CurrentUser());
    }

    [HttpPut("{recipeNid}/steps/{recipeStepNid}")]
    public ActionResult<PdmRecipeStepDto> UpdateStep(string recipeNid, string recipeStepNid, [FromBody] SavePdmRecipeStepRequest request)
    {
        return recipes.UpdateStep(recipeNid, recipeStepNid, request, CurrentUser());
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
