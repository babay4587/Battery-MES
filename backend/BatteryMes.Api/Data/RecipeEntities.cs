using SqlSugar;

namespace BatteryMes.Api.Data;

[SugarTable("PDM_RECIPE")]
public class PdmRecipeMaster
{
    [SugarColumn(ColumnName = "RECIPE_NID", IsPrimaryKey = true)]
    public string RecipeNid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "RECIPE_CODE")]
    public string? RecipeCode { get; set; }

    [SugarColumn(ColumnName = "RECIPE_NAME")]
    public string? RecipeName { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string ProcessNid { get; set; } = "";

    [SugarColumn(ColumnName = "PROCESS_VERSION")]
    public string? ProcessVersion { get; set; }

    [SugarColumn(ColumnName = "PROCESS_OP_NID")]
    public string? ProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

    [SugarColumn(ColumnName = "REMARK")]
    public string? Remark { get; set; }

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

[SugarTable("PDM_RECIPE_STEP")]
public class PdmRecipeStepMaster
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "RECIPE_STEP_NID")]
    public string? RecipeStepNid { get; set; }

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

    [SugarColumn(ColumnName = "PARAM_DESC")]
    public string? ParamDesc { get; set; }

    [SugarColumn(ColumnName = "PARAM_TYPE")]
    public string? ParamType { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

    [SugarColumn(ColumnName = "VALUE_TYPE")]
    public int? ValueType { get; set; }

    [SugarColumn(ColumnName = "TARGET_VALUE")]
    public string? TargetValue { get; set; }

    [SugarColumn(ColumnName = "CONTROL_MIDVALUE")]
    public string? ControlMidvalue { get; set; }

    [SugarColumn(ColumnName = "UPPER_VALUE")]
    public string? UpperValue { get; set; }

    [SugarColumn(ColumnName = "LOWER_VALUE")]
    public string? LowerValue { get; set; }

    [SugarColumn(ColumnName = "UPPER_CONTROL_LIMIT")]
    public string? UpperControlLimit { get; set; }

    [SugarColumn(ColumnName = "LOWER_CONTROL_LIMIT")]
    public string? LowerControlLimit { get; set; }

    [SugarColumn(ColumnName = "PARAM_LEVEL")]
    public int? ParamLevel { get; set; }

    [SugarColumn(ColumnName = "UPPER_CONTROL_SYMBOL")]
    public string? UpperControlSymbol { get; set; }

    [SugarColumn(ColumnName = "LOWER_CONTROL_SYMBOL")]
    public string? LowerControlSymbol { get; set; }

    [SugarColumn(ColumnName = "UPPER_VALUE_SYMBOL")]
    public string? UpperValueSymbol { get; set; }

    [SugarColumn(ColumnName = "LOWER_VALUE_SYMBOL")]
    public string? LowerValueSymbol { get; set; }

    [SugarColumn(ColumnName = "IS_UPLOAD")]
    public int IsUpload { get; set; }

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
