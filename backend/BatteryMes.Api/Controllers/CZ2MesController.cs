using BatteryMes.Api.Equipment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BatteryMes.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/CZ2Mes")]
public sealed class CZ2MesController(HeartBeatService heartbeats, EquipmentStatusService equipment, MaterialHandlingService material, ProductionService production, ProcessQueryService process, QualityProcessService quality, OrderFeedbackService orders, OtherDeviceService other, ProbeCommonService probe) : ControllerBase
{
    [HttpGet("Test")]
    [HttpPost("Test")]
    public IActionResult Test()
    {
        return new JsonResult(probe.Test(), HeartbeatJson.Options);
    }

    [HttpGet("Test2")]
    [HttpPost("Test2")]
    public IActionResult Test2()
    {
        return new JsonResult(probe.Test2(), HeartbeatJson.Options);
    }

    [HttpPost("HeartBeat")]
    public IActionResult HeartBeat([FromBody] HeartBeatRequest? request)
    {
        return new JsonResult(heartbeats.Handle(request), HeartbeatJson.Options);
    }

    [HttpPost("ClearEquipHeartBeatStatus")]
    public IActionResult ClearEquipHeartBeatStatus([FromBody] HeartBeatRequest? request)
    {
        return new JsonResult(equipment.ClearEquipHeartBeatStatus(request), HeartbeatJson.Options);
    }

    [HttpPost("EquipStatus")]
    public IActionResult EquipStatus([FromBody] EquipStatusRequest? request)
    {
        return new JsonResult(equipment.EquipStatus(request), HeartbeatJson.Options);
    }

    [HttpPost("EquipAlert")]
    public IActionResult EquipAlert([FromBody] EquipAlertRequest? request)
    {
        return new JsonResult(equipment.EquipAlert(request), HeartbeatJson.Options);
    }

    [HttpPost("EquipRunRequest")]
    public IActionResult EquipRunRequest([FromBody] EquipRunRequest? request)
    {
        return new JsonResult(equipment.EquipRunRequest(request), HeartbeatJson.Options);
    }

    [HttpPost("EqptParaCHNG")]
    public IActionResult EqptParaCHNG([FromBody] EquipParaChangeRequest? request)
    {
        return new JsonResult(equipment.EqptParaCHNG(request), HeartbeatJson.Options);
    }

    [HttpPost("EqptCtrl")]
    public IActionResult EqptCtrl([FromBody] EqptCtrlRequest? request)
    {
        return new JsonResult(equipment.EqptCtrl(request), HeartbeatJson.Options);
    }

    [HttpPost("ChannelCtrlFeedback")]
    public IActionResult ChannelCtrlFeedback([FromBody] ChannelCtrlFeedbackRequest? request)
    {
        return new JsonResult(equipment.ChannelCtrlFeedback(request), HeartbeatJson.Options);
    }

    [HttpPost("EquipControl")]
    public IActionResult EquipControl([FromBody] List<EquipControlItem>? equipmentInfos)
    {
        return new JsonResult(equipment.EquipControl(equipmentInfos), HeartbeatJson.Options);
    }

    [HttpPost("MaterialLoad")]
    public IActionResult MaterialLoad([FromBody] MaterialLoadRequest? request)
    {
        return new JsonResult(material.MaterialLoad(request), HeartbeatJson.Options);
    }

    [HttpPost("MaterialUnload")]
    public IActionResult MaterialUnload([FromBody] MaterialUnloadRequest? request)
    {
        return new JsonResult(material.MaterialUnload(request), HeartbeatJson.Options);
    }

    [HttpPost("PartLoad")]
    public IActionResult PartLoad([FromBody] PartLoadRequest? request)
    {
        return new JsonResult(material.PartLoad(request), HeartbeatJson.Options);
    }

    [HttpPost("PartUnLoad")]
    public IActionResult PartUnLoad([FromBody] PartUnloadRequest? request)
    {
        return new JsonResult(material.PartUnload(request), HeartbeatJson.Options);
    }

    [HttpPost("PartLife")]
    public IActionResult PartLife([FromBody] PartLifeRequest? request)
    {
        return new JsonResult(material.PartLife(request), HeartbeatJson.Options);
    }

    [HttpPost("MaterialCheck")]
    public IActionResult MaterialCheck([FromBody] MaterialCheckRequest? request)
    {
        return new JsonResult(material.MaterialCheck(request), HeartbeatJson.Options);
    }

    [HttpPost("MoveIn")]
    public IActionResult MoveIn([FromBody] MoveInRequest? request)
    {
        return new JsonResult(production.MoveIn(request), HeartbeatJson.Options);
    }

    [HttpPost("MoveOut")]
    public IActionResult MoveOut([FromBody] MoveOutRequest? request)
    {
        return new JsonResult(production.MoveOut(request), HeartbeatJson.Options);
    }

    [HttpPost("OutputData")]
    public IActionResult OutputData([FromBody] OutputDataRequest? request)
    {
        return new JsonResult(production.OutputData(request), HeartbeatJson.Options);
    }

    [HttpPost("TrayBound")]
    public IActionResult TrayBound([FromBody] TrayBoundRequest? request)
    {
        return new JsonResult(production.TrayBound(request), HeartbeatJson.Options);
    }

    [HttpPost("SNBindCell")]
    public IActionResult SNBindCell([FromBody] SnBindRequest? request)
    {
        return new JsonResult(production.SNBindCell(request), HeartbeatJson.Options);
    }

    [HttpPost("GetSerialNos")]
    public IActionResult GetSerialNos([FromBody] GetSerialNosRequest? request)
    {
        return new JsonResult(production.GetSerialNos(request), HeartbeatJson.Options);
    }

    [HttpPost("CheckSerialNos")]
    public IActionResult CheckSerialNos([FromBody] CheckSerialNosRequest? request)
    {
        return new JsonResult(production.CheckSerialNos(request), HeartbeatJson.Options);
    }

    [HttpPost("RecipeGet")]
    public IActionResult RecipeGet([FromBody] ParameterReq? request)
    {
        return new JsonResult(process.RecipeGet(request), HeartbeatJson.Options);
    }

    [HttpPost("EqptGetPara")]
    public IActionResult EqptGetPara([FromBody] ParameterReq? request)
    {
        return new JsonResult(process.EqptGetPara(request), HeartbeatJson.Options);
    }

    [HttpPost("EqptGetBatch")]
    public IActionResult EqptGetBatch([FromBody] ParameterReq? request)
    {
        return new JsonResult(process.EqptGetBatch(request), HeartbeatJson.Options);
    }

    [HttpPost("BatchDelete")]
    public IActionResult BatchDelete([FromBody] EmBatchDeleteReq? request)
    {
        return new JsonResult(process.BatchDelete(request), HeartbeatJson.Options);
    }

    [HttpPost("EqptGetRepairPara")]
    public IActionResult EqptGetRepairPara([FromBody] EqptGetRepairParaReq? request)
    {
        return new JsonResult(process.EqptGetRepairPara(request), HeartbeatJson.Options);
    }

    [HttpPost("QualityData")]
    public IActionResult QualityData([FromBody] QualityDataReq? request)
    {
        return new JsonResult(quality.QualityData(request), HeartbeatJson.Options);
    }

    [HttpPost("OCVUpload")]
    public IActionResult OCVUpload([FromBody] OCVUploadReq? request)
    {
        return new JsonResult(quality.OCVUpload(request), HeartbeatJson.Options);
    }

    [HttpPost("FenXuanParam")]
    public IActionResult FenXuanParam([FromBody] FenXuanParamReq? request)
    {
        return new JsonResult(quality.FenXuanParam(request), HeartbeatJson.Options);
    }

    [HttpPost("MasterCheck")]
    public IActionResult MasterCheck([FromBody] EMMasterCheckReq? request)
    {
        return new JsonResult(quality.MasterCheck(request), HeartbeatJson.Options);
    }

    [HttpPost("CheckWaterContent")]
    public IActionResult CheckWaterContent([FromBody] EMCheckWaterReq? request)
    {
        return new JsonResult(quality.CheckWaterContent(request), HeartbeatJson.Options);
    }

    [HttpPost("RTData")]
    public IActionResult RTData([FromBody] RTDataReq? request)
    {
        return new JsonResult(quality.RTData(request), HeartbeatJson.Options);
    }

    [HttpPost("FileStorage")]
    public IActionResult FileStorage([FromBody] FileStorageReq? request)
    {
        return new JsonResult(quality.FileStorage(request), HeartbeatJson.Options);
    }

    [HttpPost("InsertPara")]
    public IActionResult InsertPara([FromBody] MoveOutRequest? request)
    {
        return new JsonResult(quality.InsertPara(request), HeartbeatJson.Options);
    }

    [HttpPost("OrderSend")]
    public IActionResult OrderSend([FromBody] EmOrderSendRep? request)
    {
        return new JsonResult(orders.OrderSend(request), HeartbeatJson.Options);
    }

    [HttpPost("OrderDel")]
    public IActionResult OrderDel([FromBody] EmOrderDelRep? request)
    {
        return new JsonResult(orders.OrderDel(request), HeartbeatJson.Options);
    }

    [HttpPost("JmOrderStatusChange")]
    public IActionResult JmOrderStatusChange([FromBody] JMOrderStatusChangeReq? request)
    {
        return new JsonResult(orders.JmOrderStatusChange(request), HeartbeatJson.Options);
    }

    [HttpPost("JmOrderStartWorking")]
    public IActionResult JmOrderStartWorking([FromBody] JMOrderStartWorkingReq? request)
    {
        return new JsonResult(orders.JmOrderStartWorking(request), HeartbeatJson.Options);
    }

    [HttpPost("UserVerify")]
    public IActionResult UserVerify([FromBody] UserVerifyReq? request)
    {
        return new JsonResult(other.UserVerify(request), HeartbeatJson.Options);
    }

    [HttpPost("GetBatteryInformation")]
    public IActionResult GetBatteryInformation([FromBody] GetBatteryInformationReq? request)
    {
        return new JsonResult(other.GetBatteryInformation(request), HeartbeatJson.Options);
    }

    [HttpPost("GetContainerinfo")]
    public IActionResult GetContainerinfo([FromBody] EmContainerReq? request)
    {
        return new JsonResult(other.GetContainerinfo(request), HeartbeatJson.Options);
    }

    [HttpPost("SlurryTran")]
    public IActionResult SlurryTran([FromBody] EmSlurryTranReq? request)
    {
        return new JsonResult(other.SlurryTran(request), HeartbeatJson.Options);
    }

    [HttpPost("ModuleCodeCheck")]
    public IActionResult ModuleCodeCheck([FromBody] ModuleCodeCheckReq? request)
    {
        return new JsonResult(other.ModuleCodeCheck(request), HeartbeatJson.Options);
    }

    [HttpPost("BatteryCapacityRuleGet")]
    public IActionResult BatteryCapacityRuleGet([FromBody] EquipmentInfoReq? request)
    {
        return new JsonResult(other.BatteryCapacityRuleGet(request), HeartbeatJson.Options);
    }

    [HttpPost("EQReasonCode")]
    public IActionResult EQReasonCode([FromBody] EquipmentInfoReq? request)
    {
        return new JsonResult(other.EQReasonCode(request), HeartbeatJson.Options);
    }

    [HttpPost("RefreshStoringData")]
    public IActionResult RefreshStoringData([FromBody] StoringDataReq? request)
    {
        return new JsonResult(other.RefreshStoringData(request), HeartbeatJson.Options);
    }

    [HttpPost("AddStoringData")]
    public IActionResult AddStoringData([FromBody] StoringDataReq? request)
    {
        return new JsonResult(other.AddStoringData(request), HeartbeatJson.Options);
    }

    [HttpPost("SupplementaryCellTraceData")]
    public IActionResult SupplementaryCellTraceData([FromQuery] string? date, [FromBody] SupplementaryCellTraceReq? request)
    {
        return new JsonResult(other.SupplementaryCellTraceData(request?.date ?? date), HeartbeatJson.Options);
    }

    [HttpPost("ReprintBarcode")]
    public IActionResult ReprintBarcode([FromBody] ReprintBarcodeReq? request)
    {
        return new JsonResult(other.ReprintBarcode(request), HeartbeatJson.Options);
    }
}
