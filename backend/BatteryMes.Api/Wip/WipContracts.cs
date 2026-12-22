namespace BatteryMes.Api.Wip;

public sealed record WipCellDto(
    string Nid,
    string? LotNo,
    string? OrderNo,
    string? MaterialCode,
    string? MaterialName,
    string? ProcessNid,
    string? CurrOperation,
    string? PreOperation,
    string? NextOperation,
    int OperationStatus,
    int WipStatus,
    int IsOk,
    string? EquipmentCode,
    DateTime? InTime,
    DateTime? OutTime,
    int? OpType,
    DateTime? CreateTime,
    DateTime? ModifyTime);

public sealed record SaveWipMoveRequest(
    string? OrderNo,
    string? LotNo,
    string? OperationCode,
    string? EquipmentCode);

public sealed record WipEquipmentOption(string EquipmentCode, string? EquipmentName);

public sealed record WipRouteOperation(
    string? OperationLineNo,
    string? OperationCode,
    string? OperationName);
