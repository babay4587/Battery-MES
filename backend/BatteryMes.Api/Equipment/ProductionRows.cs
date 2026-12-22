using SqlSugar;

namespace BatteryMes.Api.Equipment;

[SugarTable("V_PRD_RESOURCE_CONTENT")]
public sealed class VPrdResourceContent
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "PROCESS_VERSION")]
    public string? ProcessVersion { get; set; }

    [SugarColumn(ColumnName = "PROCESS_OP_NID")]
    public string? ProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "CURR_OPERATION")]
    public string? CurrOperation { get; set; }

    [SugarColumn(ColumnName = "OPERATION_NAME")]
    public string? OperationName { get; set; }

    [SugarColumn(ColumnName = "ORDER_TYPE")]
    public string? OrderType { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER_NAME")]
    public string? CustomerName { get; set; }

    [SugarColumn(ColumnName = "RECIPE_NID")]
    public string? RecipeNid { get; set; }

    [SugarColumn(ColumnName = "RECIPE_CODE")]
    public string? RecipeCode { get; set; }

    [SugarColumn(ColumnName = "REVISION_STATUS")]
    public int RevisionStatus { get; set; }

    [SugarColumn(ColumnName = "LOT_NO1")]
    public string? LotNo1 { get; set; }

    [SugarColumn(ColumnName = "LOT_NO2")]
    public string? LotNo2 { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("POM_ORDER")]
public sealed class PomOrder
{
    [SugarColumn(ColumnName = "ORDER_NO", IsPrimaryKey = true)]
    public string OrderNo { get; set; } = "";

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "SALE_ORDER")]
    public string? SaleOrder { get; set; }

    [SugarColumn(ColumnName = "ORDER_TYPE")]
    public string? OrderType { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER_NAME")]
    public string? CustomerName { get; set; }

    [SugarColumn(ColumnName = "ACT_START_DATE")]
    public DateTime? ActStartDate { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_OPERATION_MAPPING")]
public sealed class PrdOperationMapping
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "OPEARTION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "TABLE_WIP")]
    public string? TableWip { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_TYPE")]
    public string? ProductType { get; set; }

    [SugarColumn(ColumnName = "TABLE_PARA")]
    public string? TablePara { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_OPERATION_CONFIGURATION")]
public sealed class PrdOperationConfiguration
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "IS_CHECK_INBOUND")]
    public int IsCheckInbound { get; set; }

    [SugarColumn(ColumnName = "IS_CHECK_OUTBOUND_DURATION")]
    public int IsCheckOutboundDuration { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_PROCESS_OPERATION")]
public sealed class PdmProcessOperation
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION_SEQUENCE")]
    public int OperationSequence { get; set; }

    [SugarColumn(ColumnName = "PROCESS_OP_NID")]
    public string? ProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "OPERATION_NAME")]
    public string? OperationName { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_WIP_CELL")]
public sealed class PrdWipCell
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "CURR_OPERATION")]
    public string? CurrOperation { get; set; }

    [SugarColumn(ColumnName = "NEXT_OPERATION")]
    public string? NextOperation { get; set; }

    [SugarColumn(ColumnName = "RETURN_OPERATION")]
    public string? ReturnOperation { get; set; }

    [SugarColumn(ColumnName = "PRE_OPERATION")]
    public string? PreOperation { get; set; }

    [SugarColumn(ColumnName = "OPERATION_STATUS")]
    public int OperationStatus { get; set; }

    [SugarColumn(ColumnName = "WIP_STATUS")]
    public int WipStatus { get; set; }

    [SugarColumn(ColumnName = "IS_OK")]
    public int IsOk { get; set; }

    [SugarColumn(ColumnName = "HOLD_FLAG")]
    public int HoldFlag { get; set; }

    [SugarColumn(ColumnName = "HOLD_CODE")]
    public int HoldCode { get; set; }

    [SugarColumn(ColumnName = "REWORK_COUNT")]
    public int ReworkCount { get; set; }

    [SugarColumn(ColumnName = "LOT_NO_MZ")]
    public string? LotNoMz { get; set; }

    [SugarColumn(ColumnName = "IS_REWORK")]
    public int IsRework { get; set; }

    [SugarColumn(ColumnName = "REWORK_STATUS")]
    public string? ReworkStatus { get; set; }

    [SugarColumn(ColumnName = "IS_B")]
    public int IsB { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "ORDER_TYPE")]
    public string? OrderType { get; set; }

    [SugarColumn(ColumnName = "IN_TIME")]
    public DateTime? InTime { get; set; }

    [SugarColumn(ColumnName = "OUT_TIME")]
    public DateTime? OutTime { get; set; }

    [SugarColumn(ColumnName = "OP_TYPE")]
    public int? OpType { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("PRD_WIP_PASS_CELL")]
public sealed class PrdWipPassCell
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "CURR_OPERATION")]
    public string? CurrOperation { get; set; }

    [SugarColumn(ColumnName = "OPERATION_STATUS")]
    public int OperationStatus { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_FAKE_CELL")]
public sealed class PrdFakeCell
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_PARA_CELL")]
public sealed class PrdParaCell
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

    [SugarColumn(ColumnName = "COLLECT_VALUE")]
    public string? CollectValue { get; set; }

    [SugarColumn(ColumnName = "TARGET_VALUE")]
    public string? TargetValue { get; set; }

    [SugarColumn(ColumnName = "UPPER_VALUE")]
    public string? UpperValue { get; set; }

    [SugarColumn(ColumnName = "LOWER_VALUE")]
    public string? LowerValue { get; set; }

    [SugarColumn(ColumnName = "UPPER_CONTROL_LIMIT")]
    public string? UpperControlLimit { get; set; }

    [SugarColumn(ColumnName = "LOWER_CONTROL_LIMIT")]
    public string? LowerControlLimit { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_NEW_SERIALNO")]
public sealed class PrdNewSerialNo
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "LOT_TYPE")]
    public int LotType { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "ERP_ORDER")]
    public string? ErpOrder { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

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

[SugarTable("PDM_TOP_CODE_RULE")]
public sealed class PdmTopCodeRule
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LEDGER")]
    public string? Ledger { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_TYPE")]
    public string? ProductType { get; set; }

    [SugarColumn(ColumnName = "BATTERY_TYPE")]
    public string? BatteryType { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_ADDR")]
    public string? ProductAddr { get; set; }

    [SugarColumn(ColumnName = "ASSAMBLE")]
    public string? Assamble { get; set; }

    [SugarColumn(ColumnName = "DEAD_TIME")]
    public DateTime? DeadTime { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("POM_SALE_ORDER_MODULE_CONFIG")]
public sealed class PomSaleOrderModuleConfig
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "SALE_ORDER")]
    public string? SaleOrder { get; set; }

    [SugarColumn(ColumnName = "N_CONTAINER")]
    public int NContainer { get; set; }

    [SugarColumn(ColumnName = "N_CLUSTER")]
    public int NCluster { get; set; }

    [SugarColumn(ColumnName = "N_PACK")]
    public int NPack { get; set; }

    [SugarColumn(ColumnName = "MANUFACTURER")]
    public string? Manufacturer { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_TYPE")]
    public string? ProductType { get; set; }

    [SugarColumn(ColumnName = "BATTERY_TYPE")]
    public string? BatteryType { get; set; }

    [SugarColumn(ColumnName = "SPEC")]
    public string? Spec { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER")]
    public string? Customer { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_NO")]
    public string? ProductNo { get; set; }

    [SugarColumn(ColumnName = "LINE")]
    public string? Line { get; set; }

    [SugarColumn(ColumnName = "LINE_LOCTION")]
    public string? LineLoction { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("POM_SALE_ORDER_MODULE_CONFIG_SEQ")]
public sealed class PomSaleOrderModuleConfigSeq
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "CONFIG_NID")]
    public string? ConfigNid { get; set; }

    [SugarColumn(ColumnName = "CURR_COUNT")]
    public int CurrCount { get; set; }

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

[SugarTable("PRD_MODULE_LOT_OFF")]
public sealed class PrdModuleLotOff
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LINE_CODE")]
    public string? LineCode { get; set; }

    [SugarColumn(ColumnName = "OLD_LOT_NO")]
    public string? OldLotNo { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "SEQ")]
    public int Seq { get; set; }

    [SugarColumn(ColumnName = "IS_DOWN")]
    public int IsDown { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("BAS_CONTAINER")]
public sealed class BasContainer
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "CONTAINER_CODE")]
    public string? ContainerCode { get; set; }

    [SugarColumn(ColumnName = "QUANTITY_MAX")]
    public int QuantityMax { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_CONTAINER_WIP")]
public sealed class PrdContainerWip
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "CONTAINER_CODE")]
    public string? ContainerCode { get; set; }

    [SugarColumn(ColumnName = "CONTAINER_TYPE")]
    public int ContainerType { get; set; }

    [SugarColumn(ColumnName = "SLOT")]
    public string? Slot { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "TYPE")]
    public int Type { get; set; }

    [SugarColumn(ColumnName = "QUANTITY_MAX")]
    public int QuantityMax { get; set; }

    [SugarColumn(ColumnName = "REAL_FLAG")]
    public int RealFlag { get; set; }

    [SugarColumn(ColumnName = "HC_RCP")]
    public string? HcRcp { get; set; }

    [SugarColumn(ColumnName = "FR_RCP")]
    public string? FrRcp { get; set; }

    [SugarColumn(ColumnName = "TH_RCP")]
    public string? ThRcp { get; set; }

    [SugarColumn(ColumnName = "DCIR_RCP")]
    public string? DcirRcp { get; set; }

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

[SugarTable("PRD_WIP_PACK")]
public sealed class PrdWipPack
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_TRACE_PACK")]
public sealed class PrdTracePack
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PARENT_LOTNO")]
    public string? ParentLotNo { get; set; }

    [SugarColumn(ColumnName = "PARENT_MATERIAL_CODE")]
    public string? ParentMaterialCode { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "LOT_MATERIAL_CODE")]
    public string? LotMaterialCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_OUTPUT_DATA")]
public sealed class PrdOutputData
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "OUTPUT_BATCH_NO")]
    public string? OutputBatchNo { get; set; }

    [SugarColumn(ColumnName = "OUTPUT_PRODUCT_NO")]
    public string? OutputProductNo { get; set; }

    [SugarColumn(ColumnName = "QUALIFIED_QUANTITY")]
    public string? QualifiedQuantity { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_TRACE_DJ")]
public sealed class PrdTraceDj
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "PARENT_LOTNO")]
    public string? ParentLotNo { get; set; }

    [SugarColumn(ColumnName = "LOT_MATERIAL_CODE")]
    public string? LotMaterialCode { get; set; }

    [SugarColumn(ColumnName = "LOT_QUANTITY")]
    public decimal LotQuantity { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_PARA_DJ")]
public sealed class PrdParaDj
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "COLLECT_VALUE")]
    public string? CollectValue { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_WIP_DJ_SPART")]
public sealed class PrdWipDjSpart
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "SPARTID")]
    public string? SpartId { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("QM_DEFECT_RECORD_LIST")]
public sealed class QmDefectRecordList
{
    [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
    public string Id { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "DEFECT_CODE")]
    public string? DefectCode { get; set; }

    [SugarColumn(ColumnName = "DEFECT_QTY")]
    public decimal DefectQty { get; set; }

    [SugarColumn(ColumnName = "CHECKOUT_OPERATION_CODE")]
    public string? CheckoutOperationCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("SYSTEMCFGDETAIL")]
public sealed class SystemCfgDetail
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "CONFIG_KEY")]
    public string? ConfigKey { get; set; }

    [SugarColumn(ColumnName = "CFGDETAILVALUE1")]
    public string? CfgDetailValue1 { get; set; }

    [SugarColumn(ColumnName = "CFGDETAILVALUE2")]
    public string? CfgDetailValue2 { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}
