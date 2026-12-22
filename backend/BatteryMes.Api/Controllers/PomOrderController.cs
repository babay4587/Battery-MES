using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public sealed class PomOrderController(PomOrderService orders, PomOrderReportService reports) : ControllerBase
{
    [HttpGet]
    public ActionResult<PageResult<PomOrderDto>> Query(
        [FromQuery] string? orderNo,
        [FromQuery] string? materialCode,
        [FromQuery] string? materialName,
        [FromQuery] int? mesOrderStatus,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return orders.Query(orderNo, materialCode, materialName, mesOrderStatus, pageIndex, pageSize);
    }

    [HttpGet("reports")]
    public ActionResult<PageResult<OrderReportDto>> Reports(
        [FromQuery] string? orderNo,
        [FromQuery] string? operationCode,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return reports.Query(orderNo, operationCode, pageIndex, pageSize);
    }

    [HttpGet("process-options")]
    public ActionResult<IReadOnlyList<ProcessOptionDto>> ProcessOptions([FromQuery] string? materialCode)
    {
        return Ok(orders.ProcessOptions(materialCode));
    }

    [HttpGet("bom-options")]
    public ActionResult<IReadOnlyList<BomOptionDto>> BomOptions([FromQuery] string? materialCode)
    {
        return Ok(orders.BomOptions(materialCode));
    }

    [HttpGet("{orderNo}")]
    public ActionResult<PomOrderDto> Get(string orderNo)
    {
        return orders.Get(orderNo);
    }

    [HttpPost]
    public ActionResult<PomOrderDto> Create([FromBody] SavePomOrderRequest request)
    {
        return orders.Create(request, CurrentUser());
    }

    [HttpPut("{orderNo}")]
    public ActionResult<PomOrderDto> Update(string orderNo, [FromBody] SavePomOrderRequest request)
    {
        return orders.Update(orderNo, request, CurrentUser());
    }

    [HttpDelete("{orderNo}")]
    public IActionResult Delete(string orderNo)
    {
        orders.Delete(orderNo, CurrentUser());
        return NoContent();
    }

    [HttpPost("{orderNo}/publish")]
    public ActionResult<PomOrderDto> Publish(string orderNo)
    {
        return orders.Publish(orderNo, CurrentUser());
    }

    [HttpPost("{orderNo}/start")]
    public ActionResult<PomOrderDto> Start(string orderNo)
    {
        return orders.Start(orderNo, CurrentUser());
    }

    [HttpPost("{orderNo}/report")]
    public ActionResult<OrderReportDto> Report(string orderNo, [FromBody] OrderReportRequest request)
    {
        return reports.Report(orderNo, request, CurrentUser());
    }

    [HttpGet("{orderNo}/confirm-details")]
    public ActionResult<IReadOnlyList<OrderReportDto>> ConfirmDetails(string orderNo, [FromQuery] string? operationCode)
    {
        return Ok(reports.ConfirmDetails(orderNo, operationCode));
    }

    [HttpGet("{orderNo}/operations")]
    public ActionResult<IReadOnlyList<PomOrderOperationDto>> Operations(string orderNo)
    {
        return Ok(orders.Operations(orderNo));
    }

    [HttpGet("{orderNo}/boms")]
    public ActionResult<IReadOnlyList<PomOrderBomDto>> Boms(string orderNo)
    {
        return Ok(orders.Boms(orderNo));
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
