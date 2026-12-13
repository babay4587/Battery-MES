using SqlSugar;

namespace BatteryMes.Api.Equipment;

[SugarTable("PDM_SORTING_RULE")]
public sealed class PdmSortingRule
{
    [SugarColumn(ColumnName = "RULE_NID", IsPrimaryKey = true)]
    public string RuleNid { get; set; } = "";

    [SugarColumn(ColumnName = "RULE_TYPE")]
    public string? RuleType { get; set; }

    [SugarColumn(ColumnName = "RULE_TYPE_NAME")]
    public string? RuleTypeName { get; set; }

    [SugarColumn(ColumnName = "BATTERY_TYPE")]
    public string? BatteryType { get; set; }

    [SugarColumn(ColumnName = "VARIABLE_Y")]
    public string? VariableY { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_SORTING_RULE_LEVEL")]
public sealed class PdmSortingRuleLevel
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RULE_NID")]
    public string? RuleNid { get; set; }

    [SugarColumn(ColumnName = "LEVEL_NAME")]
    public string? LevelName { get; set; }

    [SugarColumn(ColumnName = "INX")]
    public string? Inx { get; set; }

    [SugarColumn(ColumnName = "PATH_ID")]
    public string? PathId { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE1")]
    public string? ParamterCode1 { get; set; }

    [SugarColumn(ColumnName = "OPERATER1")]
    public string? Operater1 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_VALUE1")]
    public string? ParamterValue1 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE2")]
    public string? ParamterCode2 { get; set; }

    [SugarColumn(ColumnName = "OPERATER2")]
    public string? Operater2 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_VALUE2")]
    public string? ParamterValue2 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE3")]
    public string? ParamterCode3 { get; set; }

    [SugarColumn(ColumnName = "OPERATER3")]
    public string? Operater3 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_VALUE3")]
    public string? ParamterValue3 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE4")]
    public string? ParamterCode4 { get; set; }

    [SugarColumn(ColumnName = "OPERATER4")]
    public string? Operater4 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_VALUE4")]
    public string? ParamterValue4 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE5")]
    public string? ParamterCode5 { get; set; }

    [SugarColumn(ColumnName = "OPERATER5")]
    public string? Operater5 { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_VALUE5")]
    public string? ParamterValue5 { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_SORTING_RULE_CZ")]
public sealed class PdmSortingRuleCz
{
    [SugarColumn(ColumnName = "RULE_NID", IsPrimaryKey = true)]
    public string RuleNid { get; set; } = "";

    [SugarColumn(ColumnName = "SORTING_TYPE")]
    public int SortingType { get; set; }

    [SugarColumn(ColumnName = "LINE_CODE")]
    public string? LineCode { get; set; }

    [SugarColumn(ColumnName = "CELL_MODEL")]
    public string? CellModel { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_SORTING_RULE_DETAIL_CZ")]
public sealed class PdmSortingRuleDetailCz
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RULE_NID")]
    public string? RuleNid { get; set; }

    [SugarColumn(ColumnName = "WCS_LEVEL")]
    public string? WcsLevel { get; set; }

    [SugarColumn(ColumnName = "LEVEL_NAME")]
    public string? LevelName { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE")]
    public string? ParamterCode { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CLASS")]
    public int ParamterClass { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_UPPER")]
    public decimal? ParamterUpper { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_LOWER")]
    public decimal? ParamterLower { get; set; }

    [SugarColumn(ColumnName = "UPPER_COMPARE_CHAR")]
    public string? UpperCompareChar { get; set; }

    [SugarColumn(ColumnName = "LOWER_COMPARE_CHAR")]
    public string? LowerCompareChar { get; set; }

    [SugarColumn(ColumnName = "STANDARD_VALUES")]
    public int StandardValues { get; set; }

    [SugarColumn(ColumnName = "SORTING_GROUP")]
    public string? SortingGroup { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_SORTING_RULE_RESULT_CZ")]
public sealed class PdmSortingRuleResultCz
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RULE_NID")]
    public string? RuleNid { get; set; }

    [SugarColumn(ColumnName = "DETAIL_NID")]
    public string? DetailNid { get; set; }

    [SugarColumn(ColumnName = "SORTING_TYPE")]
    public int SortingType { get; set; }

    [SugarColumn(ColumnName = "CELL_NO")]
    public string? CellNo { get; set; }

    [SugarColumn(ColumnName = "WCS_LEVEL")]
    public string? WcsLevel { get; set; }

    [SugarColumn(ColumnName = "LEVEL_NAME")]
    public string? LevelName { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE")]
    public string? ParamterCode { get; set; }

    [SugarColumn(ColumnName = "COLLECT_VALUE")]
    public string? CollectValue { get; set; }

    [SugarColumn(ColumnName = "RESULT")]
    public int Result { get; set; }

    [SugarColumn(ColumnName = "NOT_PARAM")]
    public string? NotParam { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("EAM_OEE_LOSSCODE")]
public sealed class EamOeeLossCode
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOSS_CODE")]
    public string? LossCode { get; set; }

    [SugarColumn(ColumnName = "LOSS_NAME")]
    public string? LossName { get; set; }

    [SugarColumn(ColumnName = "SUPER_LOSS_CODE")]
    public string? SuperLossCode { get; set; }

    [SugarColumn(ColumnName = "LOSS_LEVEL")]
    public int LossLevel { get; set; }

    [SugarColumn(ColumnName = "DEV_CATEGORY_ID")]
    public string? DevCategoryId { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("RP_PARAM_CONFIG_DETAIL")]
public sealed class RpParamConfigDetail
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "FIELD")]
    public string? Field { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("POM_SALE_ORDER_CONTROL")]
public sealed class PomSaleOrderControl
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "MES_ORDER")]
    public string? MesOrder { get; set; }

    [SugarColumn(ColumnName = "MODULE_HEATING_FILM")]
    public int ModuleHeatingFilm { get; set; }

    [SugarColumn(ColumnName = "MODULE_CCS")]
    public string? ModuleCcs { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_SLURRY_TRAN")]
public sealed class PrdSlurryTran
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "EMPLOYEE_NO")]
    public string? EmployeeNo { get; set; }

    [SugarColumn(ColumnName = "TRANSFER_FLAG")]
    public string? TransferFlag { get; set; }

    [SugarColumn(ColumnName = "FROM_TANK")]
    public string? FromTank { get; set; }

    [SugarColumn(ColumnName = "TO_TANK")]
    public string? ToTank { get; set; }

    [SugarColumn(ColumnName = "REMAINING_QUANTITY")]
    public string? RemainingQuantity { get; set; }

    [SugarColumn(ColumnName = "TRANSFER_QUANTITY")]
    public string? TransferQuantity { get; set; }

    [SugarColumn(ColumnName = "CURRENT_QUANTITY")]
    public string? CurrentQuantity { get; set; }

    [SugarColumn(ColumnName = "UOM_CODE")]
    public string? UomCode { get; set; }

    [SugarColumn(ColumnName = "START_TIME")]
    public string? StartTime { get; set; }

    [SugarColumn(ColumnName = "END_TIME")]
    public string? EndTime { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("REPRINT_BAR_CODE")]
public sealed class ReprintBarCode
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_WIP_JZ")]
public sealed class PrdWipJz
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "GROUP1")]
    public string? Group1 { get; set; }

    [SugarColumn(ColumnName = "CELL_LOT_NO")]
    public string? CellLotNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("PRD_TRACE_CELL")]
public sealed class PrdTraceCell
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

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}
