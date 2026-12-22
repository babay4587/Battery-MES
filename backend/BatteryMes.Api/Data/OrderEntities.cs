using SqlSugar;

namespace BatteryMes.Api.Data;

[SugarTable("POM_ORDER")]
public class PomOrderMaster
{
    [SugarColumn(ColumnName = "ORDER_NO", IsPrimaryKey = true)]
    public string OrderNo { get; set; } = "";

    [SugarColumn(ColumnName = "NID")]
    public string? Nid { get; set; }

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "ORDER_TYPE")]
    public string? OrderType { get; set; }

    [SugarColumn(ColumnName = "ORDER_LINE_NO")]
    public string? OrderLineNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "PLAN_START_DATE")]
    public DateTime? PlanStartDate { get; set; }

    [SugarColumn(ColumnName = "PLAN_END_DATE")]
    public DateTime? PlanEndDate { get; set; }

    [SugarColumn(ColumnName = "QUANTITY")]
    public decimal? Quantity { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "MRP_CONTROLLER")]
    public string? MrpController { get; set; }

    [SugarColumn(ColumnName = "MANAGER")]
    public string? Manager { get; set; }

    [SugarColumn(ColumnName = "STOCK_LOCATION")]
    public string? StockLocation { get; set; }

    [SugarColumn(ColumnName = "DELIVERY_OVER_MARK")]
    public string? DeliveryOverMark { get; set; }

    [SugarColumn(ColumnName = "DELIVERY_OVER_LIMIT")]
    public float? DeliveryOverLimit { get; set; }

    [SugarColumn(ColumnName = "DELIVERY_FINISH_MARK")]
    public string? DeliveryFinishMark { get; set; }

    [SugarColumn(ColumnName = "SALE_ORDER")]
    public string? SaleOrder { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER_CODE")]
    public string? CustomerCode { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER_NAME")]
    public string? CustomerName { get; set; }

    [SugarColumn(ColumnName = "SHIP_COSTOMER_CODE")]
    public string? ShipCostomerCode { get; set; }

    [SugarColumn(ColumnName = "SHIP_COSTOMER_NAME")]
    public string? ShipCostomerName { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER_REFER")]
    public string? CustomerRefer { get; set; }

    [SugarColumn(ColumnName = "BOM_VERSION")]
    public string? BomVersion { get; set; }

    [SugarColumn(ColumnName = "UNLOAD_POINT")]
    public string? UnloadPoint { get; set; }

    [SugarColumn(ColumnName = "ORDER_STATUS")]
    public string? OrderStatus { get; set; }

    [SugarColumn(ColumnName = "DELETE_MARK")]
    public string? DeleteMark { get; set; }

    [SugarColumn(ColumnName = "TYPE")]
    public int? Type { get; set; }

    [SugarColumn(ColumnName = "LINE_CODE")]
    public string? LineCode { get; set; }

    [SugarColumn(ColumnName = "PRIORITY")]
    public string? Priority { get; set; }

    [SugarColumn(ColumnName = "SALE_ORDER_ITEM")]
    public string? SaleOrderItem { get; set; }

    [SugarColumn(ColumnName = "SALE_ORDER_FINISH_DATE")]
    public string? SaleOrderFinishDate { get; set; }

    [SugarColumn(ColumnName = "SALE_ORDER_DESC")]
    public string? SaleOrderDesc { get; set; }

    [SugarColumn(ColumnName = "ACT_START_DATE")]
    public DateTime? ActStartDate { get; set; }

    [SugarColumn(ColumnName = "ACT_END_DATE")]
    public DateTime? ActEndDate { get; set; }

    [SugarColumn(ColumnName = "IS_HAS_CHANGED")]
    public int? IsHasChanged { get; set; }

    [SugarColumn(ColumnName = "BASE_ORDER_NO")]
    public string? BaseOrderNo { get; set; }

    [SugarColumn(ColumnName = "K_UPPER_VALUE")]
    public string? KUpperValue { get; set; }

    [SugarColumn(ColumnName = "K_LOWER_VALUE")]
    public string? KLowerValue { get; set; }

    [SugarColumn(ColumnName = "DO_STATUS")]
    public int DoStatus { get; set; }

    [SugarColumn(ColumnName = "DO_TIME")]
    public DateTime? DoTime { get; set; }

    [SugarColumn(ColumnName = "DO_MESSAGE")]
    public string? DoMessage { get; set; }

    [SugarColumn(ColumnName = "RETRY_NUM")]
    public decimal RetryNum { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }

    [SugarColumn(ColumnName = "MES_ORDER_STATUS")]
    public int MesOrderStatus { get; set; }
}

[SugarTable("POM_ORDER_LINK")]
public class PomOrderLinkMaster
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "ID")]
    public string? Id { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "MES_ORDER_STATUS")]
    public int MesOrderStatus { get; set; }

    [SugarColumn(ColumnName = "IS_STOP")]
    public int IsStop { get; set; }

    [SugarColumn(ColumnName = "STOP_DESC")]
    public string? StopDesc { get; set; }

    [SugarColumn(ColumnName = "PLANNED_OUTPUT")]
    public decimal PlannedOutput { get; set; }

    [SugarColumn(ColumnName = "COMPLETED_QUANTITY")]
    public decimal CompletedQuantity { get; set; }

    [SugarColumn(ColumnName = "WIP_QUANTITY")]
    public decimal WipQuantity { get; set; }

    [SugarColumn(ColumnName = "WIS_QUANTITY")]
    public decimal WisQuantity { get; set; }

    [SugarColumn(ColumnName = "UNWIS_QUANTITY")]
    public decimal UnwisQuantity { get; set; }

    [SugarColumn(ColumnName = "OK_QUANTITY")]
    public decimal OkQuantity { get; set; }

    [SugarColumn(ColumnName = "NG_QUANTITY")]
    public decimal NgQuantity { get; set; }

    [SugarColumn(ColumnName = "B_QUANTITY")]
    public decimal BQuantity { get; set; }

    [SugarColumn(ColumnName = "SCRAP_QUANTITY")]
    public decimal ScrapQuantity { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }

    [SugarColumn(ColumnName = "CONTAINER_NUM")]
    public int? ContainerNum { get; set; }

    [SugarColumn(ColumnName = "GRADE")]
    public string? Grade { get; set; }

    [SugarColumn(ColumnName = "BATCH")]
    public string? Batch { get; set; }
}

[SugarTable("POM_ORDER_OPERATION")]
public class PomOrderOperation
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_LINE_NO")]
    public string? OperationLineNo { get; set; }

    [SugarColumn(ColumnName = "WORK_CENTER_CODE")]
    public string? WorkCenterCode { get; set; }

    [SugarColumn(ColumnName = "WORK_CENTER_NAME")]
    public string? WorkCenterName { get; set; }

    [SugarColumn(ColumnName = "CONTROL_CODE")]
    public string? ControlCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION_NAME")]
    public string? OperationName { get; set; }

    [SugarColumn(ColumnName = "OPERATION_QUANTITY")]
    public double? OperationQuantity { get; set; }

    [SugarColumn(ColumnName = "CONFIRMED_QTY_GOOD")]
    public double? ConfirmedQtyGood { get; set; }

    [SugarColumn(ColumnName = "CONFIRMED_QTY_SCRAP")]
    public double? ConfirmedQtyScrap { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_MARK")]
    public string? DeleteMark { get; set; }

    [SugarColumn(ColumnName = "BASIC_QUANTITY")]
    public double? BasicQuantity { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "SCHEDULING_TIME")]
    public double? SchedulingTime { get; set; }

    [SugarColumn(ColumnName = "SCHEDULING_TIME_UOM")]
    public string? SchedulingTimeUom { get; set; }

    [SugarColumn(ColumnName = "DIRECT_LABOUR")]
    public double? DirectLabour { get; set; }

    [SugarColumn(ColumnName = "DIRECT_LABOUR_UOM")]
    public string? DirectLabourUom { get; set; }

    [SugarColumn(ColumnName = "INDIRECT_LABOR")]
    public double? IndirectLabor { get; set; }

    [SugarColumn(ColumnName = "INDIRECT_LABOUR_UOM")]
    public string? IndirectLabourUom { get; set; }

    [SugarColumn(ColumnName = "DEPRECIATION")]
    public double? Depreciation { get; set; }

    [SugarColumn(ColumnName = "DEPRECIATION_UOM")]
    public string? DepreciationUom { get; set; }

    [SugarColumn(ColumnName = "FUEL_POWER")]
    public double? FuelPower { get; set; }

    [SugarColumn(ColumnName = "FUEL_POWER_UOM")]
    public string? FuelPowerUom { get; set; }

    [SugarColumn(ColumnName = "OTHER_EXPENSES")]
    public double? OtherExpenses { get; set; }

    [SugarColumn(ColumnName = "OTHER_EXPENSES_UOM")]
    public string? OtherExpensesUom { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int? ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("POM_ORDER_BOM")]
public class PomOrderBomMaster
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "LINE_NO")]
    public string? LineNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "BASIC_QUANTITY")]
    public double? BasicQuantity { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "BOM_QUANTITY")]
    public double? BomQuantity { get; set; }

    [SugarColumn(ColumnName = "BOM_UOM")]
    public string? BomUom { get; set; }

    [SugarColumn(ColumnName = "ATTRITION_RATE")]
    public double? AttritionRate { get; set; }

    [SugarColumn(ColumnName = "ATTRITION_OPERATION")]
    public string? AttritionOperation { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "ISSUING_PLANT")]
    public string? IssuingPlant { get; set; }

    [SugarColumn(ColumnName = "FEED_LOCATION")]
    public string? FeedLocation { get; set; }

    [SugarColumn(ColumnName = "CONSUMED_QUANTITY")]
    public double? ConsumedQuantity { get; set; }

    [SugarColumn(ColumnName = "MOVE_TYPE")]
    public string? MoveType { get; set; }

    [SugarColumn(ColumnName = "VIRTUAL_FLAG")]
    public string? VirtualFlag { get; set; }

    [SugarColumn(ColumnName = "RECOIL_FLAG")]
    public string? RecoilFlag { get; set; }

    [SugarColumn(ColumnName = "BULK_MARK")]
    public string? BulkMark { get; set; }

    [SugarColumn(ColumnName = "B_PRODUCT_MARK")]
    public string? BProductMark { get; set; }

    [SugarColumn(ColumnName = "FULL_DELIVERY_MARK")]
    public string? FullDeliveryMark { get; set; }

    [SugarColumn(ColumnName = "DELETE_MARK")]
    public string? DeleteMark { get; set; }

    [SugarColumn(ColumnName = "ALTER_GROUP")]
    public string? AlterGroup { get; set; }

    [SugarColumn(ColumnName = "PRIORITY")]
    public long? Priority { get; set; }

    [SugarColumn(ColumnName = "USE_POSSIBILITY")]
    public long? UsePossibility { get; set; }

    [SugarColumn(ColumnName = "PARENT_MATERIAL")]
    public string? ParentMaterial { get; set; }

    [SugarColumn(ColumnName = "MAIN_MARK")]
    public string? MainMark { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("POM_ORDER_OPERATION_LINK")]
public class PomOrderOperationLink
{
    [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
    public string Id { get; set; } = "";

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "PLANNED_OUTPUT")]
    public decimal PlannedOutput { get; set; }

    [SugarColumn(ColumnName = "REPORTED_QUANTITY")]
    public decimal ReportedQuantity { get; set; }

    [SugarColumn(ColumnName = "COMPLETED_QUANTITY")]
    public decimal CompletedQuantity { get; set; }

    [SugarColumn(ColumnName = "WIP_QUANTITY")]
    public decimal WipQuantity { get; set; }

    [SugarColumn(ColumnName = "WIS_QUANTITY")]
    public decimal WisQuantity { get; set; }

    [SugarColumn(ColumnName = "UNWIS_QUANTITY")]
    public decimal UnwisQuantity { get; set; }

    [SugarColumn(ColumnName = "OK_QUANTITY")]
    public decimal OkQuantity { get; set; }

    [SugarColumn(ColumnName = "NG_QUANTITY")]
    public decimal NgQuantity { get; set; }

    [SugarColumn(ColumnName = "B_QUANTITY")]
    public decimal BQuantity { get; set; }

    [SugarColumn(ColumnName = "SCRAP_QUANTITY")]
    public decimal ScrapQuantity { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("POM_ORDER_CONFIRM_HEAD")]
public class PomOrderConfirmHead
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "REPORT_NO")]
    public string? ReportNo { get; set; }

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "DO_STATUS")]
    public int DoStatus { get; set; }

    [SugarColumn(ColumnName = "DO_TIME")]
    public DateTime? DoTime { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }

    [SugarColumn(ColumnName = "RETRY_NUM")]
    public long RetryNum { get; set; }

    [SugarColumn(ColumnName = "ERP_ORDER")]
    public string? ErpOrder { get; set; }
}

[SugarTable("POM_ORDER_CONFIRM_DETAIL")]
public class PomOrderConfirmDetail
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "HEAD_NID")]
    public string? HeadNid { get; set; }

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_LINE_NO")]
    public string? OperationLineNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "QUANTITY_GOOD")]
    public double QuantityGood { get; set; }

    [SugarColumn(ColumnName = "QUANTITY_SCRAP")]
    public double QuantityScrap { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "SYSTEM_DATE")]
    public DateTime? SystemDate { get; set; }

    [SugarColumn(ColumnName = "POST_DATE")]
    public DateTime? PostDate { get; set; }

    [SugarColumn(ColumnName = "TEXT")]
    public string? Text { get; set; }

    [SugarColumn(ColumnName = "SCHEDULING_TIME")]
    public double SchedulingTime { get; set; }

    [SugarColumn(ColumnName = "SCHEDULING_TIME_UOM")]
    public string? SchedulingTimeUom { get; set; }

    [SugarColumn(ColumnName = "TEAM_AMOUNT_ID")]
    public string? TeamAmountId { get; set; }

    [SugarColumn(ColumnName = "DIRECT_LABOUR")]
    public double DirectLabour { get; set; }

    [SugarColumn(ColumnName = "DIRECT_LABOUR_UOM")]
    public string? DirectLabourUom { get; set; }

    [SugarColumn(ColumnName = "INDIRECT_LABOUR")]
    public double IndirectLabour { get; set; }

    [SugarColumn(ColumnName = "INDIRECT_LABOUR_UOM")]
    public string? IndirectLabourUom { get; set; }

    [SugarColumn(ColumnName = "DEPRECIATION")]
    public double Depreciation { get; set; }

    [SugarColumn(ColumnName = "DEPRECIATION_UOM")]
    public string? DepreciationUom { get; set; }

    [SugarColumn(ColumnName = "FUEL_POWER")]
    public double FuelPower { get; set; }

    [SugarColumn(ColumnName = "FUEL_POWER_UOM")]
    public string? FuelPowerUom { get; set; }

    [SugarColumn(ColumnName = "OTHER_EXPENSES")]
    public double OtherExpenses { get; set; }

    [SugarColumn(ColumnName = "OTHER_EXPENSES_UOM")]
    public string? OtherExpensesUom { get; set; }

    [SugarColumn(ColumnName = "RETURN_CODE")]
    public string? ReturnCode { get; set; }

    [SugarColumn(ColumnName = "RETURN_MSG")]
    public string? ReturnMsg { get; set; }

    [SugarColumn(ColumnName = "CONFIRM_NUMBER")]
    public string? ConfirmNumber { get; set; }

    [SugarColumn(ColumnName = "CONFIRM_COUNTER")]
    public string? ConfirmCounter { get; set; }

    [SugarColumn(ColumnName = "TRANS_TIME")]
    public DateTime? TransTime { get; set; }

    [SugarColumn(ColumnName = "RETRY_NUM")]
    public int RetryNum { get; set; }

    [SugarColumn(ColumnName = "DO_STATUS")]
    public int DoStatus { get; set; }

    [SugarColumn(ColumnName = "DO_TIME")]
    public DateTime? DoTime { get; set; }

    [SugarColumn(ColumnName = "ERROR_CODE")]
    public string? ErrorCode { get; set; }

    [SugarColumn(ColumnName = "ERROR_MESSAGE")]
    public string? ErrorMessage { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_FLAG")]
    public int ArchiveFlag { get; set; }

    [SugarColumn(ColumnName = "ARCHIVE_TIME")]
    public DateTime? ArchiveTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}
