using SqlSugar;

namespace BatteryMes.Api.Equipment;

[SugarTable("PRD_PARA_PACK")]
public sealed class PrdParaPack
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "COLLECT_VALUE")]
    public string? CollectValue { get; set; }

    [SugarColumn(ColumnName = "START_TIME")]
    public DateTime? StartTime { get; set; }

    [SugarColumn(ColumnName = "FINISH_TIME")]
    public DateTime? FinishTime { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_CELL_KVALUE")]
public sealed class PrdCellKValue
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "V1")]
    public decimal? V1 { get; set; }

    [SugarColumn(ColumnName = "V1_TIME")]
    public DateTime? V1Time { get; set; }

    [SugarColumn(ColumnName = "V2")]
    public decimal? V2 { get; set; }

    [SugarColumn(ColumnName = "V2_TIME")]
    public DateTime? V2Time { get; set; }

    [SugarColumn(ColumnName = "K_VALUE")]
    public decimal? KValue { get; set; }

    [SugarColumn(ColumnName = "SORTING9002")]
    public string? Sorting9002 { get; set; }

    [SugarColumn(ColumnName = "SORTING9090")]
    public decimal? Sorting9090 { get; set; }

    [SugarColumn(ColumnName = "SORTING9094")]
    public DateTime? Sorting9094 { get; set; }

    [SugarColumn(ColumnName = "SORTING9095")]
    public decimal? Sorting9095 { get; set; }

    [SugarColumn(ColumnName = "SORTING9099")]
    public DateTime? Sorting9099 { get; set; }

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

[SugarTable("RP_PARAM_COLLECT")]
public sealed class RpParamCollect
{
    [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
    public string Id { get; set; } = "";

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "LINE")]
    public string? Line { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "OCV2_VOLTAGE")]
    public decimal? Ocv2Voltage { get; set; }

    [SugarColumn(ColumnName = "OCV2_TIME")]
    public DateTime? Ocv2Time { get; set; }

    [SugarColumn(ColumnName = "OCV3_VOLTAGE")]
    public decimal? Ocv3Voltage { get; set; }

    [SugarColumn(ColumnName = "OCV3_TIME")]
    public DateTime? Ocv3Time { get; set; }

    [SugarColumn(ColumnName = "OCV4_VOLTAGE")]
    public decimal? Ocv4Voltage { get; set; }

    [SugarColumn(ColumnName = "OCV4_TIME")]
    public DateTime? Ocv4Time { get; set; }

    [SugarColumn(ColumnName = "K_VALUE")]
    public decimal? KValue { get; set; }

    [SugarColumn(ColumnName = "K_OK")]
    public string? KOk { get; set; }

    [SugarColumn(ColumnName = "FIELD72")]
    public string? Field72 { get; set; }

    [SugarColumn(ColumnName = "FIELD73")]
    public string? Field73 { get; set; }

    [SugarColumn(ColumnName = "FIELD199")]
    public string? Field199 { get; set; }

    [SugarColumn(ColumnName = "FIELD200")]
    public string? Field200 { get; set; }

    [SugarColumn(ColumnName = "GRADING3036")]
    public decimal? Grading3036 { get; set; }

    [SugarColumn(ColumnName = "GRADING3045")]
    public decimal? Grading3045 { get; set; }

    [SugarColumn(ColumnName = "GRADING3054")]
    public decimal? Grading3054 { get; set; }

    [SugarColumn(ColumnName = "GRADING3063")]
    public decimal? Grading3063 { get; set; }

    [SugarColumn(ColumnName = "GRADING3072")]
    public decimal? Grading3072 { get; set; }

    [SugarColumn(ColumnName = "GRADING_CAPACITY")]
    public decimal? GradingCapacity { get; set; }

    [SugarColumn(ColumnName = "GRADING_END_CAPACITY")]
    public decimal? GradingEndCapacity { get; set; }

    [SugarColumn(ColumnName = "GRADING_COUNT")]
    public int GradingCount { get; set; }

    [SugarColumn(ColumnName = "ADJUOCV_COUNT")]
    public int AdjuocvCount { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("PDM_PARAM")]
public sealed class PdmParam
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

    [SugarColumn(ColumnName = "DEV_CATEGORY_ID")]
    public string? DevCategoryId { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("PRD_MASTER_CHECK")]
public sealed class PrdMasterCheck
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "LINE_CODE")]
    public string? LineCode { get; set; }

    [SugarColumn(ColumnName = "DEV_CODE")]
    public string? DevCode { get; set; }

    [SugarColumn(ColumnName = "DEV_NAME")]
    public string? DevName { get; set; }

    [SugarColumn(ColumnName = "SLOT_ID")]
    public string? SlotId { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_NAME")]
    public string? ParamName { get; set; }

    [SugarColumn(ColumnName = "CHECK_VALUE")]
    public string? CheckValue { get; set; }

    [SugarColumn(ColumnName = "CHECK_TIME")]
    public DateTime? CheckTime { get; set; }

    [SugarColumn(ColumnName = "ERROR_MESSAGE")]
    public string? ErrorMessage { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("EAM_CHECK_PARAM_RECORD")]
public sealed class EamCheckParamRecord
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "CHECK_TYPE")]
    public string? CheckType { get; set; }

    [SugarColumn(ColumnName = "DEV_CODE")]
    public string? DevCode { get; set; }

    [SugarColumn(ColumnName = "CONTAINER")]
    public string? Container { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "CHECK_RESULT")]
    public string? CheckResult { get; set; }

    [SugarColumn(ColumnName = "ERROR_MESSAGE")]
    public string? ErrorMessage { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("EAM_CHECK_PARAM_DETAIL")]
public sealed class EamCheckParamDetail
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PARAM_NID")]
    public string? ParamNid { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "CHECK_VALUE")]
    public string? CheckValue { get; set; }

    [SugarColumn(ColumnName = "UPPER_VALUE")]
    public string? UpperValue { get; set; }

    [SugarColumn(ColumnName = "LOWER_VALUE")]
    public string? LowerValue { get; set; }

    [SugarColumn(ColumnName = "CHECK_RESULT")]
    public string? CheckResult { get; set; }

    [SugarColumn(ColumnName = "ERROR_MESSAGE")]
    public string? ErrorMessage { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("REAL_TIME_DATA")]
public sealed class RealTimeData
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "CHANNEL_NO")]
    public string? ChannelNo { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "COLLECTION_TIME")]
    public DateTime? CollectionTime { get; set; }

    [SugarColumn(ColumnName = "PARAMTER_CODE")]
    public string? ParamterCode { get; set; }

    [SugarColumn(ColumnName = "VALUE")]
    public string? Value { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("PRD_ENVIRONMENT")]
public sealed class PrdEnvironment
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "PARAM_CODE")]
    public string? ParamCode { get; set; }

    [SugarColumn(ColumnName = "COLLECT_VALUE")]
    public string? CollectValue { get; set; }

    [SugarColumn(ColumnName = "COLLECTION_TIME")]
    public DateTime? CollectionTime { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }
}

[SugarTable("PRD_EQUIPMENT_FILE")]
public sealed class PrdEquipmentFile
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "SOFTWARE")]
    public string? Software { get; set; }

    [SugarColumn(ColumnName = "EQUIPMENT_CODE")]
    public string? EquipmentCode { get; set; }

    [SugarColumn(ColumnName = "EMPLOYEE_NO")]
    public string? EmployeeNo { get; set; }

    [SugarColumn(ColumnName = "LOT_NO")]
    public string? LotNo { get; set; }

    [SugarColumn(ColumnName = "FILE_TYPE")]
    public string? FileType { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "ORDER_TYPE")]
    public string? OrderType { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER")]
    public string? Customer { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_NO")]
    public string? ProductNo { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_DESC")]
    public string? ProductDesc { get; set; }

    [SugarColumn(ColumnName = "PROCESS_ID")]
    public string? ProcessId { get; set; }

    [SugarColumn(ColumnName = "VERSION")]
    public string? Version { get; set; }

    [SugarColumn(ColumnName = "OPERATION_SEQUENCE")]
    public string? OperationSequence { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION_NAME")]
    public string? OperationName { get; set; }

    [SugarColumn(ColumnName = "FILE_PATH")]
    public string? FilePath { get; set; }

    [SugarColumn(ColumnName = "FILE_NAME")]
    public string? FileName { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }
}

[SugarTable("POM_JM_ORDER")]
public sealed class PomJmOrder
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "JM_ORDER_NO")]
    public string? JmOrderNo { get; set; }

    [SugarColumn(ColumnName = "ORDER_NO")]
    public string? OrderNo { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}

[SugarTable("V_EAM_DEV")]
public sealed class VEamDev
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "DEV_CODE")]
    public string? DevCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION")]
    public string? Operation { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }
}
