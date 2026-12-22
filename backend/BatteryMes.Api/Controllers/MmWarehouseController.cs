using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BatteryMes.Api.MasterData;
using BatteryMes.Api.Warehouse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/warehouses")]
public sealed class MmWarehouseController(WarehouseService warehouses) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<WarehouseDto>> List()
    {
        return Ok(warehouses.ListWarehouses());
    }

    [HttpPost]
    public ActionResult<WarehouseDto> Create([FromBody] SaveWarehouseRequest request)
    {
        return warehouses.CreateWarehouse(request, CurrentUser());
    }

    [HttpGet("stock")]
    public ActionResult<PageResult<WarehouseStockDto>> Stock(
        [FromQuery] string? warehouseCode,
        [FromQuery] string? materialCode,
        [FromQuery] string? materialName,
        [FromQuery] string? materialBatch,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return warehouses.QueryStock(warehouseCode, materialCode, materialName, materialBatch, pageIndex, pageSize);
    }

    [HttpGet("material-options")]
    public ActionResult<IReadOnlyList<WarehouseMaterialOption>> MaterialOptions()
    {
        return Ok(warehouses.MaterialOptions());
    }

    [HttpPost("receive")]
    public ActionResult<WarehouseStockDto> Receive([FromBody] ReceiveStockRequest request)
    {
        return warehouses.Receive(request, CurrentUser());
    }

    [HttpPost("return")]
    public ActionResult<WarehouseReturnDto> Return([FromBody] ReturnStockRequest request)
    {
        return warehouses.Return(request, CurrentUser());
    }

    [HttpGet("returns")]
    public ActionResult<PageResult<WarehouseReturnDto>> Returns(
        [FromQuery] string? warehouseCode,
        [FromQuery] string? materialBatch,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        return warehouses.QueryReturns(warehouseCode, materialBatch, pageIndex, pageSize);
    }

    private string CurrentUser()
    {
        return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName)
            ?? User.Identity?.Name
            ?? "";
    }
}
