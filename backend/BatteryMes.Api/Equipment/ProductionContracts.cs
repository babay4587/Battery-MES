namespace BatteryMes.Api.Equipment;

public sealed class MoveInRequest
{
    public string? Software { get; set; }
    public List<MoveInEquipment>? EquipmentInfo { get; set; }
}

public sealed class MoveInEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? RequestType { get; set; }
    public string? Container { get; set; }
    public string? OprSequenceNo { get; set; }
    public string? OpFlag { get; set; }
    public List<MoveInSerial>? SerialNos { get; set; }
}

public sealed class MoveInSerial
{
    public string? SerialNo { get; set; }
    public bool GetProductTypeFlag { get; set; }
    public string? SlotID { get; set; }
    public bool IsRealFlag { get; set; }
    public string? ProcessCode { get; set; }
}

public sealed class MoveInResponse
{
    public List<MoveInEquipmentResponse> EquipmentInfo { get; set; } = [];
}

public sealed class MoveInEquipmentResponse
{
    public string? EquipmentCode { get; set; }
    public string? Container { get; set; }
    public string? ProductNo { get; set; }
    public string? ProcessID { get; set; }
    public string? Version { get; set; }
    public string? OprSequenceNo { get; set; }
    public bool Result { get; set; }
    public string? NGCode { get; set; }
    public string? Message { get; set; }
    public List<MoveInSerialResponse>? SerialNos { get; set; }
}

public sealed class MoveInSerialResponse
{
    public string? SerialNo { get; set; }
    public string? SlotID { get; set; }
    public bool Result { get; set; }
    public string? NGCode { get; set; }
    public string? Message { get; set; }
    public bool CounterfeitFlag { get; set; }
    public string? ProductType { get; set; }
    public string? PrepareSeparationClass { get; set; }
    public string? SeparationClass { get; set; }
    public string? FrontWeigh { get; set; }
    public string? LaterWeigh { get; set; }
}

public sealed class MoveOutRequest
{
    public string? Software { get; set; }
    public List<MoveOutEquipment>? EquipmentInfo { get; set; }
}

public sealed class MoveOutEquipment
{
    public string? EquipmentCode { get; set; }
    public string? ChannelCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? RequestType { get; set; }
    public string? OprSequenceNo { get; set; }
    public string? Container { get; set; }
    public bool ProcessResult { get; set; }
    public string? OpFlag { get; set; }
    public string? ProcessMessage { get; set; }
    public List<MoveOutOutput>? Outputs { get; set; }
}

public sealed class MoveOutOutput
{
    public string? SerialNo { get; set; }
    public string? SlotID { get; set; }
    public bool IsRealFlag { get; set; }
    public string? ProductType { get; set; }
    public string? Station { get; set; }
    public bool PassFlag { get; set; }
    public string? ProcessFlag { get; set; }
    public List<MoveOutMaterial>? MaterialInfo { get; set; }
    public List<MoveOutParameter>? Parameters { get; set; }
    public List<MoveOutMatching>? MatchingInfo { get; set; }
}

public sealed class MoveOutMatching
{
    public string? SerialNo { get; set; }
}

public sealed class MoveOutMaterial
{
    public string? LabelNo { get; set; }
    public string? Quantity { get; set; }
    public string? ProductNo { get; set; }
}

public sealed class MoveOutParameter
{
    public string? ParamterCode { get; set; }
    public string? Value { get; set; }
    public string? DefectCode { get; set; }
    public string? ParameterDescription { get; set; }
    public string? TargetValue { get; set; }
    public string? LowerControlLit { get; set; }
    public string? UpperControlLit { get; set; }
    public string? LowerValueLit { get; set; }
    public string? UpperValueLit { get; set; }
    public string? ParameterResult { get; set; }
}

public sealed class MoveOutResponse
{
    public List<MoveOutEquipmentResponse> EquipmentInfo { get; set; } = [];
}

public sealed class MoveOutEquipmentResponse
{
    public string? EquipmentCode { get; set; }
    public string? Container { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<MoveOutProduct>? Products { get; set; }
}

public sealed class MoveOutProduct
{
    public string? SerialNo { get; set; }
    public string? SlotID { get; set; }
    public bool CounterfeitFlag { get; set; }
    public string? ProductType { get; set; }
    public bool OutputFlag { get; set; }
    public string? KValue { get; set; }
}

public sealed class OutputDataRequest
{
    public string? Software { get; set; }
    public List<OutputDataEquipment>? EquipmentInfo { get; set; }
}

public sealed class OutputDataEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? CreateBatchNo { get; set; }
    public string? CreateProductNo { get; set; }
    public bool BatchComplet { get; set; }
    public List<OutputDataOutput>? Outputs { get; set; }
}

public sealed class OutputDataOutput
{
    public string? OutputBatchNo { get; set; }
    public string? OutputProductNo { get; set; }
    public string? OutputLocation { get; set; }
    public string? QualifiedQuantity { get; set; }
    public List<OutputDataSpart>? SpartInfo { get; set; }
    public List<OutputDataStep>? StepInfo { get; set; }
}

public sealed class OutputDataSpart
{
    public string? SpartID { get; set; }
}

public sealed class OutputDataStep
{
    public string? StepID { get; set; }
    public List<OutputDataInput>? InputMaterialInfo { get; set; }
    public List<OutputDataParameter>? Parameters { get; set; }
    public List<OutputDataNg>? NGDetail { get; set; }
}

public sealed class OutputDataInput
{
    public string? LabelNo { get; set; }
    public string? Quantity { get; set; }
    public string? ProductNo { get; set; }
    public string? UomCode { get; set; }
}

public sealed class OutputDataParameter
{
    public string? ParamterCode { get; set; }
    public string? ParameterDescription { get; set; }
    public string? Value { get; set; }
    public string? ParameterResult { get; set; }
}

public sealed class OutputDataNg
{
    public string? ParamterCode { get; set; }
    public string? Quantity { get; set; }
}

public sealed class OutputDataResponse
{
    public List<OutputDataEquipmentResponse> EquipmentInfo { get; set; } = [];
}

public sealed class OutputDataEquipmentResponse
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
}

public sealed class TrayBoundRequest
{
    public string? Software { get; set; }
    public List<TrayBoundEquipment>? EquipmentInfo { get; set; }
}

public sealed class TrayBoundEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? Container { get; set; }
    public bool BindingFlag { get; set; }
    public int OpFlag { get; set; }
    public string? RouteCode { get; set; }
    public List<TrayBoundProduct>? ProductInfo { get; set; }
}

public sealed class TrayBoundProduct
{
    public string? SerialNo { get; set; }
    public string? SlotID { get; set; }
    public bool IsRealFlag { get; set; }
}

public sealed class TrayBoundResponse
{
    public List<TrayBoundEquipmentResponse> EquipmentInfo { get; set; } = [];
}

public sealed class TrayBoundEquipmentResponse
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public string? Container { get; set; }
    public List<TrayBoundProductResponse> ProductInfo { get; set; } = [];
}

public sealed class TrayBoundProductResponse
{
    public string? SerialNo { get; set; }
    public string? SlotID { get; set; }
    public bool ProductInfoResult { get; set; }
    public string? ProductInfoMessage { get; set; }
}

public sealed class SnBindRequest
{
    public string? Software { get; set; }
    public List<SnBindEquipment>? EquipmentInfo { get; set; }
}

public sealed class SnBindEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public int Type { get; set; }
    public string? ProductSN { get; set; }
    public List<SnBindSerial>? SerialNos { get; set; }
}

public sealed class SnBindSerial
{
    public string? SerialNo { get; set; }
}

public sealed class SnBindResponse
{
    public List<EquipmentInfoResult> EquipmentInfo { get; set; } = [];
}

public sealed class GetSerialNosRequest
{
    public string? Software { get; set; }
    public List<GetSerialNosEquipment>? EquipmentInfo { get; set; }
}

public sealed class GetSerialNosEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? BarcodeType { get; set; }
}

public sealed class GetSerialNosResponse
{
    public List<GetSerialNosEquipmentResponse> EquipmentInfo { get; set; } = [];
}

public sealed class GetSerialNosEquipmentResponse
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public string? GetBarCodeFlag { get; set; }
    public string? BarcodeType { get; set; }
    public List<GetSerialNosBarcode> BarcodeSNList { get; set; } = [];
}

public sealed class GetSerialNosBarcode
{
    public string? BarcodeSN { get; set; }
    public string? VirtualCode { get; set; }
    public bool BarcodeResult { get; set; }
    public string? BarcodeMessage { get; set; }
    public string? BarcodeType { get; set; }
}

public sealed class CheckSerialNosRequest
{
    public string? Software { get; set; }
    public List<CheckSerialNosEquipment>? EquipmentInfo { get; set; }
}

public sealed class CheckSerialNosEquipment
{
    public string? EquipmentCode { get; set; }
    public string? EmployeeNo { get; set; }
    public string? GetBarCodeFlag { get; set; }
    public string? BarcodeType { get; set; }
    public List<CheckSerialNosBarcode>? BarcodeSNList { get; set; }
}

public sealed class CheckSerialNosBarcode
{
    public string? BarcodeSN { get; set; }
    public bool CheckResult { get; set; }
}

public sealed class CheckSerialNosResponse
{
    public List<CheckSerialNosEquipmentResponse> EquipmentInfo { get; set; } = [];
}

public sealed class CheckSerialNosEquipmentResponse
{
    public string? EquipmentCode { get; set; }
    public bool ResultFlag { get; set; }
    public string? Message { get; set; }
    public List<CheckSerialNosBarcodeResponse> BarcodeSNList { get; set; } = [];
}

public sealed class CheckSerialNosBarcodeResponse
{
    public string? BarcodeSN { get; set; }
    public bool SaveResult { get; set; }
}

public sealed class SeedProductionRequest
{
    public string? EquipmentCode { get; set; }
    public string? SerialNo { get; set; }
    public string? Container { get; set; }
    public string? LabelNo { get; set; }
}
