using SqlSugar;

namespace BatteryMes.Api.Warehouse;

[SugarTable("MM_WAREHOUSE")]
public sealed class MmWarehouse
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "TYPES")]
    public int Types { get; set; }

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "WAREHOUSE_CODE")]
    public string WarehouseCode { get; set; } = "";

    [SugarColumn(ColumnName = "WAREHOUSE_NAME")]
    public string? WarehouseName { get; set; }

    [SugarColumn(ColumnName = "WAREHOUSE_DESC")]
    public string? WarehouseDesc { get; set; }

    [SugarColumn(ColumnName = "AREA")]
    public string? Area { get; set; }

    [SugarColumn(ColumnName = "LINE")]
    public string? Line { get; set; }

    [SugarColumn(ColumnName = "SYSTEM")]
    public string? System { get; set; }

    [SugarColumn(ColumnName = "SAP_WAREHOUSE_CODE")]
    public string? SapWarehouseCode { get; set; }

    [SugarColumn(ColumnName = "SEND_WAREHOUSE")]
    public string? SendWarehouse { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("MM_MATERIAL_STOCK_DETAIL")]
public sealed class MmWarehouseStock
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "WAREHOUSE_CODE")]
    public string? WarehouseCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_BATCH")]
    public string? MaterialBatch { get; set; }

    [SugarColumn(ColumnName = "UOM")]
    public string? Uom { get; set; }

    [SugarColumn(ColumnName = "INSTOCK_QTY")]
    public decimal InstockQty { get; set; }

    [SugarColumn(ColumnName = "REMAIN_QTY")]
    public decimal RemainQty { get; set; }

    [SugarColumn(ColumnName = "CONSUME_QTY")]
    public decimal ConsumeQty { get; set; }

    [SugarColumn(ColumnName = "RETURN_QTY")]
    public decimal ReturnQty { get; set; }

    [SugarColumn(ColumnName = "FEED_QTY")]
    public decimal FeedQty { get; set; }

    [SugarColumn(ColumnName = "LOAD_QTY")]
    public decimal LoadQty { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_STATUS")]
    public int MaterialStatus { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("MM_RETURN")]
public sealed class MmReturn
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RETURN_NO")]
    public string? ReturnNo { get; set; }

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "WAREHOUSE_CODE")]
    public string? WarehouseCode { get; set; }

    [SugarColumn(ColumnName = "SEND_WAREHOUSE")]
    public string? SendWarehouse { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "UOM")]
    public string? Uom { get; set; }

    [SugarColumn(ColumnName = "RETURN_QTY")]
    public decimal ReturnQty { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_BATCH")]
    public string? MaterialBatch { get; set; }

    [SugarColumn(ColumnName = "RECEIPT_BATCH")]
    public string? ReceiptBatch { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

    [SugarColumn(ColumnName = "SEND_STATUS")]
    public string? SendStatus { get; set; }

    [SugarColumn(ColumnName = "SEND_COUNT")]
    public int SendCount { get; set; }

    [SugarColumn(ColumnName = "REMARK")]
    public string? Remark { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}
