using SqlSugar;

namespace BatteryMes.Api.Data;

[SugarTable("PDM_OPERATION")]
public class PdmOperationMaster
{
    [SugarColumn(ColumnName = "OPERATION_NID", IsPrimaryKey = true)]
    public string OperationNid { get; set; } = "";

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string OperationCode { get; set; } = "";

    [SugarColumn(ColumnName = "OPERATION_NAME")]
    public string? OperationName { get; set; }

    [SugarColumn(ColumnName = "OPERATION_DESC")]
    public string? OperationDesc { get; set; }

    [SugarColumn(ColumnName = "OPERATION_TYPE")]
    public string? OperationType { get; set; }

    [SugarColumn(ColumnName = "SEQUENCE")]
    public int? Sequence { get; set; }

    [SugarColumn(ColumnName = "AUTHENTICATION_GROUP")]
    public string? AuthenticationGroup { get; set; }

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "WORK_CENTER_CODE")]
    public string? WorkCenterCode { get; set; }

    [SugarColumn(ColumnName = "WORK_CENTER_NAME")]
    public string? WorkCenterName { get; set; }

    [SugarColumn(ColumnName = "WORK_SECTION_CODE")]
    public string? WorkSectionCode { get; set; }

    [SugarColumn(ColumnName = "WORK_SECTION_NAME")]
    public string? WorkSectionName { get; set; }

    [SugarColumn(ColumnName = "IS_SELF_OPERATION")]
    public int? IsSelfOperation { get; set; }

    [SugarColumn(ColumnName = "IS_MUST_OPERATION")]
    public int? IsMustOperation { get; set; }

    [SugarColumn(ColumnName = "IS_AUTO_OPERATION")]
    public int? IsAutoOperation { get; set; }

    [SugarColumn(ColumnName = "IS_KEY_OPERATION")]
    public int? IsKeyOperation { get; set; }

    [SugarColumn(ColumnName = "IS_HAS_IN_VERIFY")]
    public int? IsHasInVerify { get; set; }

    [SugarColumn(ColumnName = "IS_HAS_OUT_VERIFY")]
    public int? IsHasOutVerify { get; set; }

    [SugarColumn(ColumnName = "INBOUND_IS_OUTBOUND")]
    public int? InboundIsOutbound { get; set; }

    [SugarColumn(ColumnName = "OUTBOUND_IS_INBOUND")]
    public int? OutboundIsInbound { get; set; }

    [SugarColumn(ColumnName = "DO_STATUS")]
    public int DoStatus { get; set; }

    [SugarColumn(ColumnName = "DO_TIME")]
    public DateTime? DoTime { get; set; }

    [SugarColumn(ColumnName = "ERROR_MESSAGE")]
    public string? ErrorMessage { get; set; }

    [SugarColumn(ColumnName = "ERROR_CODE")]
    public string? ErrorCode { get; set; }

    [SugarColumn(ColumnName = "RETRY_NUM")]
    public int? RetryNum { get; set; }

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

    [SugarColumn(ColumnName = "FIELD1")]
    public string? Field1 { get; set; }

    [SugarColumn(ColumnName = "FIELD2")]
    public string? Field2 { get; set; }

    [SugarColumn(ColumnName = "FIELD3")]
    public string? Field3 { get; set; }

    [SugarColumn(ColumnName = "FIELD4")]
    public string? Field4 { get; set; }

    [SugarColumn(ColumnName = "FIELD5")]
    public string? Field5 { get; set; }

    [SugarColumn(ColumnName = "FIELD6")]
    public string? Field6 { get; set; }

    [SugarColumn(ColumnName = "FIELD7")]
    public decimal? Field7 { get; set; }

    [SugarColumn(ColumnName = "FIELD8")]
    public decimal? Field8 { get; set; }

    [SugarColumn(ColumnName = "IS_RECIPE_MGT")]
    public int? IsRecipeMgt { get; set; }
}

[SugarTable("PDM_PROCESS")]
public class PdmProcessMaster
{
    [SugarColumn(ColumnName = "PROCESS_NID", IsPrimaryKey = true)]
    public string ProcessNid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "PRODUCTION_LINE")]
    public string? ProductionLine { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_TYPE")]
    public string? MaterialType { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_GROUP_CODE")]
    public string? MaterialGroupCode { get; set; }

    [SugarColumn(ColumnName = "PROCESS_CODE")]
    public string? ProcessCode { get; set; }

    [SugarColumn(ColumnName = "REVISION_STATUS")]
    public int RevisionStatus { get; set; }

    [SugarColumn(ColumnName = "BOM_VERSION")]
    public string? BomVersion { get; set; }

    [SugarColumn(ColumnName = "WORK_INSTRUCTION_ID")]
    public string? WorkInstructionId { get; set; }

    [SugarColumn(ColumnName = "PROCESS_VERSION")]
    public string? ProcessVersion { get; set; }

    [SugarColumn(ColumnName = "PROCESS_TYPE")]
    public int? ProcessType { get; set; }

    [SugarColumn(ColumnName = "TOTAL_WATT_HOUR")]
    public decimal? TotalWattHour { get; set; }

    [SugarColumn(ColumnName = "COMPLETENESS")]
    public string? Completeness { get; set; }

    [SugarColumn(ColumnName = "STARTIME")]
    public DateTime? Startime { get; set; }

    [SugarColumn(ColumnName = "ENDTIME")]
    public DateTime? Endtime { get; set; }

    [SugarColumn(ColumnName = "PARENT_PRODUCT_REVISION")]
    public string? ParentProductRevision { get; set; }

    [SugarColumn(ColumnName = "PARENT_PRODUCT_CODE")]
    public string? ParentProductCode { get; set; }

    [SugarColumn(ColumnName = "PARENT_OPERATION_CODE")]
    public string? ParentOperationCode { get; set; }

    [SugarColumn(ColumnName = "DO_STATUS")]
    public decimal? DoStatus { get; set; }

    [SugarColumn(ColumnName = "DO_TIME")]
    public DateTime? DoTime { get; set; }

    [SugarColumn(ColumnName = "ERROR_MESSAGE")]
    public string? ErrorMessage { get; set; }

    [SugarColumn(ColumnName = "ERROR_CODE")]
    public string? ErrorCode { get; set; }

    [SugarColumn(ColumnName = "RETRY_NUM")]
    public decimal? RetryNum { get; set; }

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

    [SugarColumn(ColumnName = "FIELD1")]
    public string? Field1 { get; set; }

    [SugarColumn(ColumnName = "FIELD2")]
    public string? Field2 { get; set; }

    [SugarColumn(ColumnName = "FIELD3")]
    public string? Field3 { get; set; }

    [SugarColumn(ColumnName = "FIELD4")]
    public string? Field4 { get; set; }

    [SugarColumn(ColumnName = "FIELD5")]
    public string? Field5 { get; set; }

    [SugarColumn(ColumnName = "FIELD6")]
    public string? Field6 { get; set; }

    [SugarColumn(ColumnName = "FIELD7")]
    public decimal? Field7 { get; set; }

    [SugarColumn(ColumnName = "FIELD8")]
    public decimal? Field8 { get; set; }
}

[SugarTable("PDM_PROCESS_OPERATION")]
public class PdmProcessOperationMaster
{
    [SugarColumn(ColumnName = "NID", IsPrimaryKey = true)]
    public string Nid { get; set; } = "";

    [SugarColumn(ColumnName = "PROCESS_OP_NID")]
    public string? ProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "PROCESS_NID")]
    public string? ProcessNid { get; set; }

    [SugarColumn(ColumnName = "OPERATION_SEQUENCE")]
    public int OperationSequence { get; set; }

    [SugarColumn(ColumnName = "OPERATION_CODE")]
    public string? OperationCode { get; set; }

    [SugarColumn(ColumnName = "OPERATION_NAME")]
    public string? OperationName { get; set; }

    [SugarColumn(ColumnName = "OPERATION_DESC")]
    public string? OperationDesc { get; set; }

    [SugarColumn(ColumnName = "IS_LAST")]
    public int? IsLast { get; set; }

    [SugarColumn(ColumnName = "IS_FIRST")]
    public int? IsFirst { get; set; }

    [SugarColumn(ColumnName = "NEXT_PROCESS_OP_NID")]
    public string? NextProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "PREVIOUS_PROCESS_OP_NID")]
    public string? PreviousProcessOpNid { get; set; }

    [SugarColumn(ColumnName = "WORK_CENTER_CODE")]
    public string? WorkCenterCode { get; set; }

    [SugarColumn(ColumnName = "WORK_CENTER_NAME")]
    public string? WorkCenterName { get; set; }

    [SugarColumn(ColumnName = "PRODUCTION_LINE_CODE")]
    public string? ProductionLineCode { get; set; }

    [SugarColumn(ColumnName = "PRODUCTION_LINE_NAME")]
    public string? ProductionLineName { get; set; }

    [SugarColumn(ColumnName = "DURING_TIME")]
    public decimal? DuringTime { get; set; }

    [SugarColumn(ColumnName = "OPTIMUM_RATE")]
    public decimal? OptimumRate { get; set; }

    [SugarColumn(ColumnName = "FEEDING_MODE")]
    public decimal? FeedingMode { get; set; }

    [SugarColumn(ColumnName = "WORK_SECTION_CODE")]
    public string? WorkSectionCode { get; set; }

    [SugarColumn(ColumnName = "WORK_SECTION_NAME")]
    public string? WorkSectionName { get; set; }

    [SugarColumn(ColumnName = "OPERATION_TYPE")]
    public string? OperationType { get; set; }

    [SugarColumn(ColumnName = "OPERATION_TYPE_NAME")]
    public string? OperationTypeName { get; set; }

    [SugarColumn(ColumnName = "REWORK_NUM")]
    public int? ReworkNum { get; set; }

    [SugarColumn(ColumnName = "CONTROL_CODE")]
    public string? ControlCode { get; set; }

    [SugarColumn(ColumnName = "IS_BOTTLENECK_OPERATION")]
    public int? IsBottleneckOperation { get; set; }

    [SugarColumn(ColumnName = "STANDARD_TIME")]
    public double? StandardTime { get; set; }

    [SugarColumn(ColumnName = "PREPARE_TIME")]
    public double? PrepareTime { get; set; }

    [SugarColumn(ColumnName = "MOVE_TIME")]
    public double? MoveTime { get; set; }

    [SugarColumn(ColumnName = "IS_SELF_OPERATION")]
    public int? IsSelfOperation { get; set; }

    [SugarColumn(ColumnName = "IS_MUST_OPERATION")]
    public int? IsMustOperation { get; set; }

    [SugarColumn(ColumnName = "IS_AUTO_OPERATION")]
    public int? IsAutoOperation { get; set; }

    [SugarColumn(ColumnName = "IS_KEY_OPERATION")]
    public int? IsKeyOperation { get; set; }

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

    [SugarColumn(ColumnName = "FIELD1")]
    public string? Field1 { get; set; }

    [SugarColumn(ColumnName = "FIELD2")]
    public string? Field2 { get; set; }

    [SugarColumn(ColumnName = "FIELD3")]
    public string? Field3 { get; set; }

    [SugarColumn(ColumnName = "FIELD4")]
    public string? Field4 { get; set; }

    [SugarColumn(ColumnName = "FIELD5")]
    public string? Field5 { get; set; }

    [SugarColumn(ColumnName = "FIELD6")]
    public string? Field6 { get; set; }

    [SugarColumn(ColumnName = "FIELD7")]
    public decimal? Field7 { get; set; }

    [SugarColumn(ColumnName = "FIELD8")]
    public decimal? Field8 { get; set; }
}

[SugarTable("PDM_MATERIAL_BOM")]
public class PdmMaterialBom
{
    [SugarColumn(ColumnName = "MATERIAL_BOM_NID", IsPrimaryKey = true)]
    public string MaterialBomNid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "BOM_VERSION")]
    public string? BomVersion { get; set; }

    [SugarColumn(ColumnName = "USAGE")]
    public string? Usage { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public string? Status { get; set; }

    [SugarColumn(ColumnName = "VALIDITY_FROM")]
    public DateTime? ValidityFrom { get; set; }

    [SugarColumn(ColumnName = "VALIDITY_TO")]
    public DateTime? ValidityTo { get; set; }

    [SugarColumn(ColumnName = "CREATE_DATE")]
    public string? CreateDate { get; set; }

    [SugarColumn(ColumnName = "BASIC_QTY")]
    public double? BasicQty { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "TEXT")]
    public string? Text { get; set; }

    [SugarColumn(ColumnName = "OPTION_TEXT")]
    public string? OptionText { get; set; }

    [SugarColumn(ColumnName = "CEN_NO")]
    public string? CenNo { get; set; }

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

    [SugarColumn(ColumnName = "FIELD1")]
    public string? Field1 { get; set; }

    [SugarColumn(ColumnName = "FIELD2")]
    public string? Field2 { get; set; }

    [SugarColumn(ColumnName = "FIELD3")]
    public string? Field3 { get; set; }

    [SugarColumn(ColumnName = "FIELD4")]
    public string? Field4 { get; set; }

    [SugarColumn(ColumnName = "FIELD5")]
    public string? Field5 { get; set; }

    [SugarColumn(ColumnName = "FIELD6")]
    public string? Field6 { get; set; }

    [SugarColumn(ColumnName = "FIELD7")]
    public decimal? Field7 { get; set; }

    [SugarColumn(ColumnName = "FIELD8")]
    public decimal? Field8 { get; set; }
}

[SugarTable("PDM_MATERIAL_BOM_ITEM")]
public class PdmMaterialBomItem
{
    [SugarColumn(ColumnName = "MATERIAL_BOM_ITEM_NID", IsPrimaryKey = true)]
    public string MaterialBomItemNid { get; set; } = "";

    [SugarColumn(ColumnName = "MATERIAL_BOM_NID")]
    public string? MaterialBomNid { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_ITEM_NO")]
    public string? MaterialItemNo { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_TYPE")]
    public string? MaterialType { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_GROUP")]
    public string? MaterialGroup { get; set; }

    [SugarColumn(ColumnName = "QUANTITY")]
    public double? Quantity { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "LOSS_RATE")]
    public double? LossRate { get; set; }

    [SugarColumn(ColumnName = "VIRTUAL_FLAG")]
    public string? VirtualFlag { get; set; }

    [SugarColumn(ColumnName = "JOINT_PRODUCT")]
    public string? JointProduct { get; set; }

    [SugarColumn(ColumnName = "VALIDITY_FROM")]
    public DateTime? ValidityFrom { get; set; }

    [SugarColumn(ColumnName = "VALIDITY_TO")]
    public DateTime? ValidityTo { get; set; }

    [SugarColumn(ColumnName = "SORT_STRING")]
    public string? SortString { get; set; }

    [SugarColumn(ColumnName = "ALT_GROUP")]
    public string? AltGroup { get; set; }

    [SugarColumn(ColumnName = "ALT_PRIORITY")]
    public string? AltPriority { get; set; }

    [SugarColumn(ColumnName = "USE_PERCENT")]
    public long? UsePercent { get; set; }

    [SugarColumn(ColumnName = "RECOIL_FLAG")]
    public int? RecoilFlag { get; set; }

    [SugarColumn(ColumnName = "TEXT01")]
    public string? Text01 { get; set; }

    [SugarColumn(ColumnName = "TEXT02")]
    public string? Text02 { get; set; }

    [SugarColumn(ColumnName = "IS_MAIN")]
    public string? IsMain { get; set; }

    [SugarColumn(ColumnName = "FEED_LOCATION")]
    public string? FeedLocation { get; set; }

    [SugarColumn(ColumnName = "ENOUGH_CHECK")]
    public int? EnoughCheck { get; set; }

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

    [SugarColumn(ColumnName = "FIELD1")]
    public string? Field1 { get; set; }

    [SugarColumn(ColumnName = "FIELD2")]
    public string? Field2 { get; set; }

    [SugarColumn(ColumnName = "FIELD3")]
    public string? Field3 { get; set; }

    [SugarColumn(ColumnName = "FIELD4")]
    public string? Field4 { get; set; }

    [SugarColumn(ColumnName = "FIELD5")]
    public string? Field5 { get; set; }

    [SugarColumn(ColumnName = "FIELD6")]
    public string? Field6 { get; set; }

    [SugarColumn(ColumnName = "FIELD7")]
    public decimal? Field7 { get; set; }

    [SugarColumn(ColumnName = "FIELD8")]
    public decimal? Field8 { get; set; }
}
