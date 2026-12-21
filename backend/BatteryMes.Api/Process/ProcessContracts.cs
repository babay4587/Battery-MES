namespace BatteryMes.Api.Process;

public sealed record PdmOperationDto(
    string OperationNid,
    string OperationCode,
    string? OperationName,
    string? OperationDesc,
    string? OperationType,
    int? Sequence,
    string? Plant,
    string? WorkCenterCode,
    string? WorkCenterName,
    int? IsSelfOperation,
    int? IsMustOperation,
    int? IsKeyOperation,
    int? IsRecipeMgt);

public sealed record SavePdmOperationRequest(
    string? OperationCode,
    string? OperationName,
    string? OperationDesc,
    string? OperationType,
    int? Sequence,
    string? Plant,
    string? WorkCenterCode,
    string? WorkCenterName,
    int? IsSelfOperation,
    int? IsMustOperation,
    int? IsKeyOperation,
    int? IsRecipeMgt);

public sealed record PdmOperationOptionDto(string OperationNid, string OperationCode, string OperationName);

public sealed record PdmProcessDto(
    string ProcessNid,
    string? Plant,
    string? ProductionLine,
    string? MaterialCode,
    string? MaterialName,
    string? ProcessCode,
    string? ProcessVersion,
    string? BomVersion,
    int RevisionStatus,
    int? ProcessType);

public sealed record SavePdmProcessRequest(
    string? Plant,
    string? ProductionLine,
    string? MaterialCode,
    string? MaterialName,
    string? ProcessCode,
    string? ProcessVersion,
    string? BomVersion,
    int? RevisionStatus,
    int? ProcessType);

public sealed record PdmProcessOperationDto(
    string ProcessOpNid,
    string? ProcessNid,
    int OperationSequence,
    string? OperationCode,
    string? OperationName,
    string? OperationDesc,
    string? WorkCenterCode,
    string? WorkCenterName,
    int? IsFirst,
    int? IsLast);

public sealed record SavePdmProcessOperationRequest(
    int? OperationSequence,
    string? OperationCode,
    string? OperationName,
    string? OperationDesc,
    string? WorkCenterCode,
    string? WorkCenterName,
    int? IsFirst,
    int? IsLast);

public sealed record PdmMaterialBomDto(
    string MaterialBomNid,
    string? Plant,
    string? MaterialCode,
    string? MaterialName,
    string? BomVersion,
    string? Status,
    double? BasicQty,
    string? BasicUom,
    string? Text);

public sealed record SavePdmMaterialBomRequest(
    string? Plant,
    string? MaterialCode,
    string? MaterialName,
    string? BomVersion,
    string? Status,
    double? BasicQty,
    string? BasicUom,
    string? Text);

public sealed record PdmMaterialBomItemDto(
    string MaterialBomItemNid,
    string? MaterialBomNid,
    string? MaterialItemNo,
    string? MaterialCode,
    string? MaterialName,
    double? Quantity,
    string? BasicUom,
    double? LossRate);

public sealed record SavePdmMaterialBomItemRequest(
    string? MaterialItemNo,
    string? MaterialCode,
    string? MaterialName,
    double? Quantity,
    string? BasicUom,
    double? LossRate);

public sealed record MaterialOptionDto(string MaterialCode, string MaterialName, string? BasicUom);
