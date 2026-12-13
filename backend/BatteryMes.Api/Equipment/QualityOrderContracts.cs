namespace BatteryMes.Api.Equipment;

public sealed class QualityDataReq
{
    public string? Software { get; set; }
    public List<QualityDataReqEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class QualityDataReqEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? ChannelNo { get; set; }
    public string? SN { get; set; }
    public string? LotNO { get; set; }
    public List<QualityDataReqParametersList>? ParametersList { get; set; }
}

public sealed class QualityDataReqParametersList
{
    public string? CollectionTime { get; set; }
    public List<QualityDataReqParameters>? Parameters { get; set; }
}

public sealed class QualityDataReqParameters
{
    public string? ParamterCode { get; set; }
    public string? Value { get; set; }
}

public sealed class QualityDataResp
{
    public List<QualityDataEquipmentInfo> EquipmentInfo { get; set; } = [];
}

public sealed class QualityDataEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class OCVUploadReq
{
    public string? Software { get; set; }
    public List<OCVUploadItem>? EquipmentInfo { get; set; }
}

public sealed class OCVUploadItem
{
    public string? EquipmentCode { get; set; }
    public string? CellProbeNo { get; set; }
    public string? CellProbeCount { get; set; }
    public List<OCVUploadOutPuts>? Outputs { get; set; }
}

public sealed class OCVUploadOutPuts
{
    public string? SerialNo { get; set; }
    public string? CellVoltage { get; set; }
    public int CellVoltageStatus { get; set; }
    public string? CollectTime { get; set; }
    public string? CellResistance { get; set; }
    public int CellResistanceStatus { get; set; }
    public string? CellVoltageKdata { get; set; }
    public int CellKStatus { get; set; }
}

public sealed class OCVUploadResp
{
    public List<OCVUploadRespItem> EquipmentInfo { get; set; } = [];
}

public sealed class OCVUploadRespItem
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<OCVUploadRespItemProduct> Products { get; set; } = [];
}

public sealed class OCVUploadRespItemProduct
{
    public string? SerialNo { get; set; }
    public string? KValue { get; set; }
    public bool LevelResult { get; set; }
    public bool BatchResult { get; set; }
    public bool KValueResult { get; set; }
    public bool ResistanceResult { get; set; }
    public bool VoltageResult { get; set; }
}

public sealed class FenXuanParamReq
{
    public string? Software { get; set; }
    public string? EquipmentCode { get; set; }
    public List<SerialNoInfoItem>? SerialNoInfo { get; set; }
}

public sealed class SerialNoInfoItem
{
    public string? BATTERY_BARCODE { get; set; }
    public string? STOCK_BARCODE { get; set; }
    public double BATTERY_PARAMETER76 { get; set; }
    public string? BATTERY_PARAMETER80 { get; set; }
    public double BATTERY_PARAMETER81 { get; set; }
    public string? BATTERY_PARAMETER85 { get; set; }
}

public sealed class FenXuanParamResp
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class EMMasterCheckReq
{
    public string? Software { get; set; }
    public List<EMMasterCheckReqEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class EMMasterCheckReqEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public DateTime? CheckTime { get; set; }
    public List<MasterCheckDate>? CheckData { get; set; }
}

public sealed class MasterCheckDate
{
    public string? SlotID { get; set; }
    public List<MasterCheckParameter>? ParameterInfo { get; set; }
}

public sealed class MasterCheckParameter
{
    public string? ParamCode { get; set; }
    public string? CheckValue { get; set; }
}

public sealed class EMMasterCheckResp
{
    public List<EMMasterCheckRespEquipInfo> EquipmentInfo { get; set; } = [];
}

public sealed class EMMasterCheckRespEquipInfo
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class EMCheckWaterReq
{
    public string? Software { get; set; }
    public List<EMCheckWaterReqEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class EMCheckWaterReqEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? BatteryCode { get; set; }
    public string? Container { get; set; }
    public List<CheckParameter>? ParameterInfo { get; set; }
}

public sealed class CheckParameter
{
    public string? ParamCode { get; set; }
    public string? CheckValue { get; set; }
}

public sealed class EMCheckWaterResp
{
    public List<EMCheckWaterRespEquipInfo> EquipmentInfo { get; set; } = [];
}

public sealed class EMCheckWaterRespEquipInfo
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class RTDataReq
{
    public string? Software { get; set; }
    public string? WorkType { get; set; }
    public string? TABLE_WIP { get; set; }
    public List<RTDataReqEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class RTDataReqEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? ChannelNo { get; set; }
    public string? LotNo { get; set; }
    public List<RTDataReqParametersList>? ParametersList { get; set; }
}

public sealed class RTDataReqParametersList
{
    public string? CollectionTime { get; set; }
    public List<RTDataReqParameters>? Parameters { get; set; }
}

public sealed class RTDataReqParameters
{
    public string? ParamterCode { get; set; }
    public string? ParamterName { get; set; }
    public string? Value { get; set; }
}

public sealed class RTDataResp
{
    public List<RTDataRespItem> EquipmentInfo { get; set; } = [];
}

public sealed class RTDataRespItem
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class FileStorageReq
{
    public string? Software { get; set; }
    public List<FileStorageEquipment>? EquipmentInfo { get; set; }
}

public sealed class FileStorageEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public List<FileStorageSerial>? SerialNoInfo { get; set; }
}

public sealed class FileStorageSerial
{
    public string? SerialNo { get; set; }
    public string? FileType { get; set; }
    public string? WipOrder { get; set; }
    public string? WipOrderType { get; set; }
    public string? Customer { get; set; }
    public string? ProductNo { get; set; }
    public string? ProductDesc { get; set; }
    public string? ProcessID { get; set; }
    public string? Version { get; set; }
    public string? OprSequenceNo { get; set; }
    public string? OperationCode { get; set; }
    public string? OprSequenceDesc { get; set; }
    public List<FileStorageFile>? FileInfo { get; set; }
}

public sealed class FileStorageFile
{
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
}

public sealed class EmOrderSendRep
{
    public List<EmOrderSendRepEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class EmOrderSendRepEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? ReceiptNumber { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class EmOrderSendResp
{
    public List<EmOrderSendRespEquipmentInfo> EquipmentInfo { get; set; } = [];
}

public sealed class EmOrderSendRespEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class EmOrderDelRep
{
    public List<EmOrderDelRepEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class EmOrderDelRepEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? WipOrder { get; set; }
    public string? ReceiptNumber { get; set; }
    public int OrderStatus { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class EmOrderDelResp
{
    public List<EmOrderDelRespEquipmentInfo> EquipmentInfo { get; set; } = [];
}

public sealed class EmOrderDelRespEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class JMOrderStatusChangeReq
{
    public List<JMOrderStatusChangeEuipInfo>? EquipmentInfo { get; set; }
}

public sealed class JMOrderStatusChangeEuipInfo
{
    public string? EquipmentCode { get; set; }
    public string? WipOrder { get; set; }
    public string? OrderStatus { get; set; }
}

public sealed class JMOrderStatusChangeResp
{
    public List<JMOrderStatusChangeRespItem> EquipmentInfo { get; set; } = [];
}

public sealed class JMOrderStatusChangeRespItem
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class JMOrderStartWorkingReq
{
    public List<JMOrderStartWorkingEuipInfo>? EquipmentInfo { get; set; }
}

public sealed class JMOrderStartWorkingEuipInfo
{
    public string? EquipmentCode { get; set; }
    public string? WipOrder { get; set; }
}

public sealed class JMOrderStartWorkingResp
{
    public List<JMOrderStartWorkingRespItem> EquipmentInfo { get; set; } = [];
}

public sealed class JMOrderStartWorkingRespItem
{
    public string? EquipmentCode { get; set; }
    public string? WipOrder { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class SeedQualityRequest
{
    public string? EquipmentCode { get; set; }
    public string? SerialNo { get; set; }
    public string? Container { get; set; }
    public string? ProbeNo { get; set; }
}

public sealed class SeedOrderRequest
{
    public string? EquipmentCode { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? JmOrderNo { get; set; }
}
