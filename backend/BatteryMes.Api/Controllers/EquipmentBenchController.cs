using BatteryMes.Api.Equipment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/equipment-bench")]
public sealed class EquipmentBenchController(EquipmentStatusService equipment, MaterialHandlingService material, ProductionService production, ProcessQueryService process, QualityProcessService quality, OrderFeedbackService orders, OtherDeviceService other, ProbeCommonService probe) : ControllerBase
{
    [HttpGet("snapshot")]
    public ActionResult<object> Snapshot([FromQuery] string? equipmentCode, [FromQuery] string? topic)
    {
        return new JsonResult(probe.TrySnapshot(equipmentCode, topic) ?? other.TrySnapshot(equipmentCode, topic) ?? orders.TrySnapshot(equipmentCode, topic) ?? quality.TrySnapshot(equipmentCode, topic) ?? process.TrySnapshot(equipmentCode, topic) ?? production.TrySnapshot(equipmentCode, topic) ?? material.TrySnapshot(equipmentCode, topic) ?? equipment.Snapshot(equipmentCode, topic), HeartbeatJson.Options);
    }

    [HttpPost("seed-probe")]
    public ActionResult<object> SeedProbe([FromBody] SeedOtherRequest? request)
    {
        return new JsonResult(probe.SeedProbe(request?.EquipmentCode), HeartbeatJson.Options);
    }

    [HttpPost("seed-other")]
    public ActionResult<object> SeedOther([FromBody] SeedOtherRequest? request)
    {
        return new JsonResult(other.SeedOther(request?.EquipmentCode, request?.SerialNo, request?.Container, request?.EmployeeNo, request?.Password, request?.ModuleNo), HeartbeatJson.Options);
    }

    [HttpPost("seed-quality")]
    public ActionResult<object> SeedQuality([FromBody] SeedQualityRequest? request)
    {
        return new JsonResult(quality.SeedQuality(request?.EquipmentCode, request?.SerialNo, request?.Container, request?.ProbeNo), HeartbeatJson.Options);
    }

    [HttpPost("seed-order")]
    public ActionResult<object> SeedOrder([FromBody] SeedOrderRequest? request)
    {
        return new JsonResult(orders.SeedOrder(request?.EquipmentCode, request?.ReceiptNumber, request?.WorkOrderNo, request?.JmOrderNo), HeartbeatJson.Options);
    }

    [HttpPost("seed-process")]
    public ActionResult<object> SeedProcess([FromBody] SeedProcessQueryRequest? request)
    {
        return new JsonResult(process.SeedProcessQuery(request?.EquipmentCode, request?.Container, request?.SerialNo, request?.ReceiptNumber, request?.CreateBatchNo), HeartbeatJson.Options);
    }

    [HttpPost("seed-production")]
    public ActionResult<object> SeedProduction([FromBody] SeedProductionRequest? request)
    {
        return new JsonResult(production.SeedProduction(request?.EquipmentCode, request?.SerialNo, request?.Container, request?.LabelNo), HeartbeatJson.Options);
    }

    [HttpPost("seed-material-load")]
    public ActionResult<object> SeedMaterialLoad([FromBody] SeedMaterialLoadRequest? request)
    {
        return new JsonResult(equipment.SeedOpenMaterialLoad(request?.EquipmentCode), HeartbeatJson.Options);
    }

    [HttpPost("seed-material-load-feedback")]
    public ActionResult<object> SeedMaterialLoadFeedback([FromBody] SeedReceiptRequest? request)
    {
        return new JsonResult(material.SeedMaterialLoad(request?.EquipmentCode, request?.ReceiptNumber), HeartbeatJson.Options);
    }

    [HttpPost("seed-material-unload")]
    public ActionResult<object> SeedMaterialUnload([FromBody] SeedReceiptRequest? request)
    {
        return new JsonResult(material.SeedMaterialUnload(request?.EquipmentCode, request?.ReceiptNumber), HeartbeatJson.Options);
    }

    [HttpPost("seed-part-load")]
    public ActionResult<object> SeedPartLoad([FromBody] SeedReceiptRequest? request)
    {
        return new JsonResult(material.SeedPartLoad(request?.EquipmentCode, request?.ReceiptNumber), HeartbeatJson.Options);
    }

    [HttpPost("seed-part-unload")]
    public ActionResult<object> SeedPartUnload([FromBody] SeedReceiptRequest? request)
    {
        return new JsonResult(material.SeedPartUnload(request?.EquipmentCode, request?.ReceiptNumber), HeartbeatJson.Options);
    }

    [HttpPost("seed-material-check")]
    public ActionResult<object> SeedMaterialCheck([FromBody] SeedMaterialCheckRequest? request)
    {
        return new JsonResult(material.SeedMaterialCheck(request?.EquipmentCode, request?.LabelNo, request?.ProcessNo), HeartbeatJson.Options);
    }

    [HttpPost("seed-part-life")]
    public ActionResult<object> SeedPartLife([FromBody] SeedPartLifeRequest? request)
    {
        return new JsonResult(material.SeedPartLife(request?.EquipmentCode, request?.PartNo), HeartbeatJson.Options);
    }
}
