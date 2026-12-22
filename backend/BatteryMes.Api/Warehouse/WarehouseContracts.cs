namespace BatteryMes.Api.Warehouse;

public sealed record WarehouseDto(
    string Nid,
    int Types,
    string? Plant,
    string WarehouseCode,
    string? WarehouseName,
    string? WarehouseDesc,
    string? Area,
    string? Line);

public sealed record SaveWarehouseRequest(
    string? WarehouseCode,
    string? WarehouseName,
    string? WarehouseDesc,
    string? Area,
    string? Line);

public sealed record WarehouseStockDto(
    string Nid,
    string? WarehouseCode,
    string? MaterialCode,
    string? MaterialName,
    string? MaterialBatch,
    string? Uom,
    decimal InstockQty,
    decimal RemainQty,
    decimal ReturnQty,
    decimal ConsumeQty,
    DateTime? CreateTime,
    DateTime? ModifyTime);

public sealed record ReceiveStockRequest(
    string? WarehouseCode,
    string? MaterialCode,
    string? MaterialBatch,
    decimal? Quantity,
    string? Uom);

public sealed record ReturnStockRequest(
    string? WarehouseCode,
    string? MaterialBatch,
    decimal? Quantity,
    string? Remark);

public sealed record WarehouseReturnDto(
    string Nid,
    string? ReturnNo,
    string? WarehouseCode,
    string? MaterialCode,
    string? MaterialName,
    string? MaterialBatch,
    string? Uom,
    decimal ReturnQty,
    int Status,
    string? Remark,
    DateTime? CreateTime);

public sealed record WarehouseMaterialOption(
    string MaterialCode,
    string? MaterialName,
    string? BasicUom);
