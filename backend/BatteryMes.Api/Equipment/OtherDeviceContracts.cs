namespace BatteryMes.Api.Equipment;

public sealed class UserVerifyReq
{
    public string? Software { get; set; }
    public List<UserVerifyEquipment>? EquipmentInfo { get; set; }
}

public sealed class UserVerifyEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? Password { get; set; }
}

public sealed class UserVerifyResp
{
    public List<EquipmentInfoResult> EquipmentInfo { get; set; } = [];
}

public sealed class GetBatteryInformationReq
{
    public string? Software { get; set; }
    public List<GetBatteryInformationReqEquipment>? EquipmentInfo { get; set; }
}

public sealed class GetBatteryInformationReqEquipment
{
    public string? EquipmentCode { get; set; }
    public string? ChannelCode { get; set; }
    public string? OprSequenceNo { get; set; }
    public string? RequestType { get; set; }
    public List<GetBatteryInformationSerial>? SerialNos { get; set; }
}

public sealed class GetBatteryInformationSerial
{
    public string? SerialNo { get; set; }
}

public sealed class GetBatteryInformationResp
{
    public List<GetBatteryInformationRespEquipment> EquipmentInfo { get; set; } = [];
}

public sealed class GetBatteryInformationRespEquipment
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<GetBatteryInformationRespSerial> SerialNos { get; set; } = [];
}

public sealed class GetBatteryInformationRespSerial
{
    public string? SerialNo { get; set; }
    public string? Result { get; set; }
}

public sealed class EmContainerReq
{
    public string? Software { get; set; }
    public List<EmContainerReqEquipment>? EquipmentInfo { get; set; }
}

public sealed class EmContainerReqEquipment
{
    public string? EquipmentCode { get; set; }
    public string? ChannelCode { get; set; }
    public string? Container { get; set; }
}

public sealed class EmContainerResp
{
    public List<EmContainerRespEquipment> EquipmentInfo { get; set; } = [];
}

public sealed class EmContainerRespEquipment
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public string? Container { get; set; }
    public string? ContainerCount { get; set; }
    public string? OprSequenceNo { get; set; }
    public string? Level { get; set; }
    public string? Batch { get; set; }
    public List<EmContainerRespSerial>? SerialNos { get; set; }
}

public sealed class EmContainerRespSerial
{
    public string? SerialNo { get; set; }
    public string? SlotID { get; set; }
    public bool CounterfeitFlag { get; set; }
    public string? ProductType { get; set; }
    public string? ResultFlag { get; set; }
    public bool IsEncapsulated { get; set; }
}

public sealed class EmSlurryTranReq
{
    public string? Software { get; set; }
    public bool AutoFlag { get; set; }
    public string? EmployeeNo { get; set; }
    public List<EmSlurryTranReqEquipment>? EquipmentInfo { get; set; }
}

public sealed class EmSlurryTranReqEquipment
{
    public string? EquipmentCode { get; set; }
    public List<EmSlurryTranItem>? TransferInfo { get; set; }
}

public sealed class EmSlurryTranItem
{
    public string? TransferFlag { get; set; }
    public string? FromTank { get; set; }
    public string? RemainingQuantity { get; set; }
    public string? ToTank { get; set; }
    public string? TransferQuantity { get; set; }
    public string? CurrentQuantity { get; set; }
    public string? UomCode { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
}

public sealed class EmSlurryTranResp
{
    public List<EmSlurryTranRespEquipment> EquipmentInfo { get; set; } = [];
}

public sealed class EmSlurryTranRespEquipment
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class ModuleCodeCheckReq
{
    public string? Software { get; set; }
    public string? EquipCode { get; set; }
    public string? LotNo { get; set; }
    public string? CheckType { get; set; }
}

public sealed class ModuleCodeCheckResp
{
    public string? EquipmentCode { get; set; }
    public string? LotNo { get; set; }
    public string? CheckType { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public string? CheckValue { get; set; }
}

public sealed class EquipmentInfoReq
{
    public List<EquipmentCodeItem>? EquipmentInfo { get; set; }
}

public sealed class EquipmentCodeItem
{
    public string? EquipmentCode { get; set; }
}

public sealed class BatteryCapacityRuleResp
{
    public List<BatteryCapacityRuleEquipment> EquipmentInfo { get; set; } = [];
}

public sealed class BatteryCapacityRuleEquipment
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<SortingRuleInfo> RuleInfo { get; set; } = [];
}

public sealed class SortingRuleInfo
{
    public string? RuleID { get; set; }
    public string? RuleName { get; set; }
    public string? Battery_Code { get; set; }
    public string? Variable_Y { get; set; }
    public List<SortingLevelInfo> LevelInfo { get; set; } = [];
}

public sealed class SortingLevelInfo
{
    public string? LevelName { get; set; }
    public string? Order { get; set; }
    public string? PathID { get; set; }
    public string? Parameter_Code1 { get; set; }
    public string? Operater1 { get; set; }
    public string? Parameter_Value1 { get; set; }
    public string? Parameter_Code2 { get; set; }
    public string? Operater2 { get; set; }
    public string? Parameter_Value2 { get; set; }
    public string? Parameter_Code3 { get; set; }
    public string? Operater3 { get; set; }
    public string? Parameter_Value3 { get; set; }
    public string? Parameter_Code4 { get; set; }
    public string? Operater4 { get; set; }
    public string? Parameter_Value4 { get; set; }
    public string? Parameter_Code5 { get; set; }
    public string? Operater5 { get; set; }
    public string? Parameter_Value5 { get; set; }
}

public sealed class EqReasonCodeResp
{
    public List<EqReasonCodeEquipment> EquipmentInfo { get; set; } = [];
}

public sealed class EqReasonCodeEquipment
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<EqReasonCodeItem> EquipmentStatusList { get; set; } = [];
}

public sealed class EqReasonCodeItem
{
    public string? EquipmentStatusID { get; set; }
    public string? ReasonCode { get; set; }
    public string? Description { get; set; }
}

public sealed class StoringDataReq
{
    public List<string>? CELL_NO { get; set; }
    public DateTime PRODUCT_TIME { get; set; }
    public string? OPERATION_CODE { get; set; }
}

public sealed class DeviceReturnResult
{
    public bool successed { get; set; }
    public int ErrorCode { get; set; }
    public string Message { get; set; } = "";
    public string ActionCode { get; set; } = "";
    public object? data { get; set; }
}

public sealed class SupplementaryCellTraceReq
{
    public string? date { get; set; }
}

public sealed class ReprintBarcodeReq
{
    public string? Software { get; set; }
    public List<ReprintBarcodeInfo>? EquipmentInfo { get; set; }
}

public sealed class ReprintBarcodeInfo
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? BarcodeSN { get; set; }
}

public sealed class ReprintBarcodeResp
{
    public List<EquipmentInfoResult> EquipmentInfo { get; set; } = [];
}

public sealed class SeedOtherRequest
{
    public string? EquipmentCode { get; set; }
    public string? SerialNo { get; set; }
    public string? Container { get; set; }
    public string? EmployeeNo { get; set; }
    public string? Password { get; set; }
    public string? ModuleNo { get; set; }
}
