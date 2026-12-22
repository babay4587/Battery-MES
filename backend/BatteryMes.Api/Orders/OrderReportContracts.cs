namespace BatteryMes.Api.Orders;

public sealed record OrderReportRequest(
    string? OperationCode,
    double? QuantityGood,
    double? QuantityScrap,
    string? Text);

public sealed record OrderReportDto(
    string Nid,
    string HeadNid,
    string? ReportNo,
    string? OrderNo,
    string? MaterialCode,
    string? MaterialName,
    string? OperationLineNo,
    string? OperationCode,
    string? OperationName,
    double QuantityGood,
    double QuantityScrap,
    string? BasicUom,
    string? Text,
    int DoStatus,
    string? ReturnCode,
    string? ReturnMsg,
    string? ConfirmNumber,
    DateTime? CreateTime,
    string? CreateBy);
