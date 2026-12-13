using SqlSugar;

namespace BatteryMes.Api.Equipment;

[SugarTable("PDM_PROCESS")]
public sealed class PdmProcess
{
    [SugarColumn(ColumnName = "PROCESS_NID", IsPrimaryKey = true)]
    public string ProcessNid { get; set; } = "";

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "PROCESS_VERSION")]
    public string? ProcessVersion { get; set; }

    [SugarColumn(ColumnName = "REVISION_STATUS")]
    public int RevisionStatus { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("POM_ORDER_LINK")]
public sealed class PomOrderLink
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_PROCESS_OPERATION_PARAM")]
public sealed class PdmProcessOperationParam
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PROCESS_OP_NID")]
    public string? ProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "PARAM_LEVEL")]
    public int ParamLevel { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

    [SugarColumn(ColumnName = "TARGET_VALUE")]
    public string? TargetValue { get; set; }

    [SugarColumn(ColumnName = "VALUE_UNIT")]
    public string? ValueUnit { get; set; }

    [SugarColumn(ColumnName = "UPPER_VALUE")]
    public string? UpperValue { get; set; }

    [SugarColumn(ColumnName = "LOWER_VALUE")]
    public string? LowerValue { get; set; }

    [SugarColumn(ColumnName = "UPPER_CONTROL_LIMIT")]
    public string? UpperControlLimit { get; set; }

    [SugarColumn(ColumnName = "LOWER_CONTROL_LIMIT")]
    public string? LowerControlLimit { get; set; }

    [SugarColumn(ColumnName = "DEV_CATEGORY")]
    public string? DevCategory { get; set; }

    [SugarColumn(ColumnName = "IS_DOWNLOAD")]
    public int IsDownload { get; set; }

    [SugarColumn(ColumnName = "IS_UPLOAD")]
    public int IsUpload { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PDM_RECIPE_STEP")]
public sealed class PdmRecipeStep
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RECIPE_NID")]
    public string? RecipeNid { get; set; }

    [SugarColumn(ColumnName = "STEP_SEQUENCE")]
    public int StepSequence { get; set; }

    [SugarColumn(ColumnName = "STEP_CLASS")]
    public string? StepClass { get; set; }

    [SugarColumn(ColumnName = "STEP_TYPE")]
    public int StepType { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "QUANTITY")]
    public string? Quantity { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "FEEDING_PORTNO")]
    public string? FeedingPortNo { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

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

    [SugarColumn(ColumnName = "IS_UPLOAD")]
    public int IsUpload { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("V_PDM_RECIPE_STEP")]
public sealed class VPdmRecipeStep
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RECIPE_NID")]
    public string? RecipeNid { get; set; }

    [SugarColumn(ColumnName = "STEP_SEQUENCE")]
    public int StepSequence { get; set; }

    [SugarColumn(ColumnName = "STEP_CLASS")]
    public string? StepClass { get; set; }

    [SugarColumn(ColumnName = "STEP_TYPE")]
    public int StepType { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "QUANTITY")]
    public string? Quantity { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "FEEDING_PORTNO")]
    public string? FeedingPortNo { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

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

    [SugarColumn(ColumnName = "IS_UPLOAD")]
    public int IsUpload { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_NEW_LOTNO")]
public sealed class PrdNewLotNo
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}
