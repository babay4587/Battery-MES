namespace BatteryMes.Api.Orders;

public sealed record PomOrderDto(
    string Nid,
    string OrderNo,
    string? Plant,
    string? OrderType,
    string? MaterialCode,
    string? MaterialName,
    decimal? Quantity,
    string? BasicUom,
    DateTime? PlanStartDate,
    DateTime? PlanEndDate,
    string? BomVersion,
    string? LineCode,
    string? SaleOrder,
    string? CustomerName,
    int? Type,
    int MesOrderStatus,
    DateTime? ActStartDate,
    string? ProcessNid,
    string? ProcessCode,
    string? ProcessVersion);

public sealed record SavePomOrderRequest(
    string? OrderNo,
    string? Plant,
    string? OrderType,
    string? MaterialCode,
    string? MaterialName,
    decimal? Quantity,
    string? BasicUom,
    DateTime? PlanStartDate,
    DateTime? PlanEndDate,
    string? BomVersion,
    string? LineCode,
    string? SaleOrder,
    string? CustomerName,
    string? ProcessNid);

public sealed record PomOrderOperationDto(
    string Nid,
    string? OperationLineNo,
    string? OperationCode,
    string? OperationName,
    double? OperationQuantity,
    double? ConfirmedQtyGood,
    double? ConfirmedQtyScrap,
    string? WorkCenterCode,
    string? WorkCenterName);

public sealed record PomOrderBomDto(
    string Nid,
    string? LineNo,
    string? MaterialCode,
    string? MaterialName,
    double? BomQuantity,
    string? BomUom);

public sealed record ProcessOptionDto(string ProcessNid, string? ProcessCode, string? ProcessVersion, string? MaterialCode, string? BomVersion);

public sealed record BomOptionDto(string MaterialBomNid, string? MaterialCode, string? BomVersion);
