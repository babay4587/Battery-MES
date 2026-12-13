namespace BatteryMes.Api.Equipment;

public sealed class ParameterReq
{
    public string? Software { get; set; }
    public List<ParamReqEquipmentInfoItem>? EquipmentInfo { get; set; }
}

public sealed class ParamReqEquipmentInfoItem
{
    public string? EquipmentCode { get; set; }
    public string? Container { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? ChannelCode { get; set; }
}

public sealed class RecipeInfoDownLoadReq
{
    public List<RecipeEquipmentInfoItem> EquipmentInfo { get; set; } = [];
}

public sealed class RecipeEquipmentInfoItem
{
    public string? Message { get; set; }
    public bool ResultFlag { get; set; }
    public string? EquipmentCode { get; set; }
    public string? ReceiptNumber { get; set; }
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
    public string? CreateBatchNoA { get; set; }
    public string? CreateBatchNoB { get; set; }
    public string? CreateBatchQuantity { get; set; }
    public string? UOMCode { get; set; }
    public string? RecipeNo { get; set; }
    public List<RecipeStepInfoItem> StepInfo { get; set; } = [];
}

public sealed class RecipeStepInfoItem
{
    public string? StepID { get; set; }
    public string? StepType { get; set; }
    public List<RecipeInputMaterialInfoItem> InputMaterialInfo { get; set; } = [];
    public List<RecipeParameterInfoItem> ParameterInfo { get; set; } = [];
}

public sealed class RecipeInputMaterialInfoItem
{
    public string? StepID { get; set; }
    public string? ProductNo { get; set; }
    public string? ProductDesc { get; set; }
    public string? FeedingPortNo { get; set; }
    public string? Proportion { get; set; }
    public string? Quantity { get; set; }
    public string? UomCode { get; set; }
}

public sealed class RecipeParameterInfoItem
{
    public string? StepID { get; set; }
    public string? ParameterCode { get; set; }
    public string? TargetValue { get; set; }
    public string? UOMCode { get; set; }
    public string? UpperValueLit { get; set; }
    public string? LowerValueLit { get; set; }
    public string? UpperControlLit { get; set; }
    public string? LowerControlLit { get; set; }
    public string? Description { get; set; }
    public bool UploadFlag { get; set; }
}

public sealed class A017ParamResp
{
    public List<A017EquipmentInfoItem> EquipmentInfo { get; set; } = [];
}

public sealed class A017EquipmentInfoItem
{
    public string? Message { get; set; }
    public bool ResultFlag { get; set; }
    public string? EquipmentCode { get; set; }
    public string? ChannelCode { get; set; }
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
    public List<A017ParameterInfoItem> ParameterInfo { get; set; } = [];
}

public sealed class A017ParameterInfoItem
{
    public string? ParameterCode { get; set; }
    public string? TargetValue { get; set; }
    public string? UOMCode { get; set; }
    public string? UpperValueLit { get; set; }
    public string? LowerValueLit { get; set; }
    public string? UpperControlLit { get; set; }
    public string? LowerControlLit { get; set; }
    public string? Description { get; set; }
    public bool UploadFlag { get; set; }
    public string? IsDownLoad { get; set; }
}

public sealed class BatchCreateReq
{
    public List<BCReqEquipmentInfoItem> EquipmentInfo { get; set; } = [];
}

public sealed class BCReqEquipmentInfoItem
{
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public string? EquipmentCode { get; set; }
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
    public string? CreateBatchNoA { get; set; }
    public string? CreateBatchNoB { get; set; }
    public string? CreateBatchQuantity { get; set; }
    public string? UOMCode { get; set; }
    public string? RecipeNo { get; set; }
    public List<BCReqParameterInfoItem> ParameterInfo { get; set; } = [];
}

public sealed class BCReqParameterInfoItem
{
    public string? ParameterCode { get; set; }
    public string? TargetValue { get; set; }
    public string? UOMCode { get; set; }
    public string? UpperValueLit { get; set; }
    public string? LowerValueLit { get; set; }
    public string? UpperControlLit { get; set; }
    public string? LowerControlLit { get; set; }
    public string? Description { get; set; }
    public bool UploadFlag { get; set; }
}

public sealed class EmBatchDeleteReq
{
    public List<BatchDeleteReqEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class BatchDeleteReqEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? CreateBatchNo { get; set; }
    public bool ISDeleted { get; set; }
}

public sealed class EmBatchDeleteResp
{
    public List<BatchDeleteRespEquipmentInfo> EquipmentInfo { get; set; } = [];
}

public sealed class BatchDeleteRespEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public string? Message { get; set; }
    public bool ResultFlag { get; set; }
}

public sealed class EqptGetRepairParaReq
{
    public string? Software { get; set; }
    public List<EqptGetRepairParaReqEquipmentInfo>? EquipmentInfo { get; set; }
}

public sealed class EqptGetRepairParaReqEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public List<EqptGetRepairParaReqSerialNo>? SerialNos { get; set; }
}

public sealed class EqptGetRepairParaReqSerialNo
{
    public string? SerialNo { get; set; }
}

public sealed class EqptGetRepairParaResp
{
    public List<EqptGetRepairParaRespEquipmentInfo> EquipmentInfo { get; set; } = [];
}

public sealed class EqptGetRepairParaRespEquipmentInfo
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<EqptGetRepairParaRespSerialNo> SerialNos { get; set; } = [];
}

public sealed class EqptGetRepairParaRespSerialNo
{
    public string? SerialNo { get; set; }
    public List<EqptGetRepairParaRespParameter> Parameters { get; set; } = [];
}

public sealed class EqptGetRepairParaRespParameter
{
    public string? ParamterCode { get; set; }
    public string? Value { get; set; }
    public string? ParameterDescription { get; set; }
    public string? UpperValueLit { get; set; }
    public string? LowerValueLit { get; set; }
    public string? UpperControlLit { get; set; }
    public string? LowerControlLit { get; set; }
    public string? TargetValue { get; set; }
}

public sealed class SeedProcessQueryRequest
{
    public string? EquipmentCode { get; set; }
    public string? Container { get; set; }
    public string? SerialNo { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? CreateBatchNo { get; set; }
}
