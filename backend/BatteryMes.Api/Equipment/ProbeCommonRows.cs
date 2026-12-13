using SqlSugar;

namespace BatteryMes.Api.Equipment;

[SugarTable("SYS_MESSAGE_INMES")]
public sealed class SysMessageInMes
{
    [SugarColumn(ColumnName = "RECV_ID", IsPrimaryKey = true)]
    public string RecvId { get; set; } = "";

    [SugarColumn(ColumnName = "MESSAGE_NUMBER")]
    public string? MessageNumber { get; set; }

    [SugarColumn(ColumnName = "MESSAGE_SOURCE")]
    public string? MessageSource { get; set; }

    [SugarColumn(ColumnName = "MESSAGE_TYPE")]
    public string? MessageType { get; set; }

    [SugarColumn(ColumnName = "MESSAGE_CONTENT")]
    public string? MessageContent { get; set; }

    [SugarColumn(ColumnName = "RECEIVE_TIME")]
    public DateTime? ReceiveTime { get; set; }

    [SugarColumn(ColumnName = "DO_STATUS")]
    public int? DoStatus { get; set; }

    [SugarColumn(ColumnName = "RETRY_NUM")]
    public int? RetryNum { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}
