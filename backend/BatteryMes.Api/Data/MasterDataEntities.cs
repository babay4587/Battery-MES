using SqlSugar;

namespace BatteryMes.Api.Data;

[SugarTable("BAS_UNIT")]
public class BasUnit
{
    [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
    public string Id { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "UNIT_CODE")]
    public string? UnitCode { get; set; }

    [SugarColumn(ColumnName = "UNIT_NAME")]
    public string? UnitName { get; set; }

    [SugarColumn(ColumnName = "UNIT_TYPE")]
    public int? UnitType { get; set; }

    [SugarColumn(ColumnName = "REMARK")]
    public string? Remark { get; set; }

    [SugarColumn(ColumnName = "DELETE_FLAG")]
    public int DeleteFlag { get; set; }

    [SugarColumn(ColumnName = "DELETE_TIME")]
    public DateTime? DeleteTime { get; set; }

    [SugarColumn(ColumnName = "CREATE_BY")]
    public string? CreateBy { get; set; }

    [SugarColumn(ColumnName = "CREATE_TIME")]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "MODIFY_BY")]
    public string? ModifyBy { get; set; }

    [SugarColumn(ColumnName = "MODIFY_TIME")]
    public DateTime? ModifyTime { get; set; }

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
    public string? Field7 { get; set; }

    [SugarColumn(ColumnName = "FIELD8")]
    public string? Field8 { get; set; }
}

[SugarTable("BAS_MATERIAL")]
public class BasMaterial
{
    [SugarColumn(ColumnName = "MATERIAL_NID", IsPrimaryKey = true)]
    public string MaterialNid { get; set; } = "";

    [SugarColumn(ColumnName = "PLANT")]
    public string? Plant { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CODE")]
    public string? MaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_NAME")]
    public string? MaterialName { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_CLASS_CODE")]
    public string? MaterialClassCode { get; set; }

    [SugarColumn(ColumnName = "BASIC_UOM")]
    public string? BasicUom { get; set; }

    [SugarColumn(ColumnName = "WEIGHT_UOM")]
    public string? WeightUom { get; set; }

    [SugarColumn(ColumnName = "STORAGE_LIFE")]
    public long? StorageLife { get; set; }

    [SugarColumn(ColumnName = "REMAIN_LIFE")]
    public long? RemainLife { get; set; }

    [SugarColumn(ColumnName = "DELETE_MARK")]
    public string? DeleteMark { get; set; }

    [SugarColumn(ColumnName = "CROSS_PLANT_STATUS")]
    public string? CrossPlantStatus { get; set; }

    [SugarColumn(ColumnName = "BATCH_MARK")]
    public string? BatchMark { get; set; }

    [SugarColumn(ColumnName = "INSPECT_MARK")]
    public string? InspectMark { get; set; }

    [SugarColumn(ColumnName = "SHIP_UOM")]
    public string? ShipUom { get; set; }

    [SugarColumn(ColumnName = "INSPECTION_CYCLE")]
    public long? InspectionCycle { get; set; }

    [SugarColumn(ColumnName = "UOM_MOLECULE")]
    public decimal? UomMolecule { get; set; }

    [SugarColumn(ColumnName = "UOM_DENOMINATOR")]
    public decimal? UomDenominator { get; set; }

    [SugarColumn(ColumnName = "UOM_COEFFICIENT")]
    public decimal? UomCoefficient { get; set; }

    [SugarColumn(ColumnName = "B_MATERIAL_CODE")]
    public string? BMaterialCode { get; set; }

    [SugarColumn(ColumnName = "DIS_MATERIAL_CODE")]
    public string? DisMaterialCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_GROUP_CODE")]
    public string? MaterialGroupCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_GROUP_NAME")]
    public string? MaterialGroupName { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_MODEL_CODE")]
    public string? MaterialModelCode { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_MODEL_NAME")]
    public string? MaterialModelName { get; set; }

    [SugarColumn(ColumnName = "MEINH")]
    public string? Meinh { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_MODEL")]
    public string? ProductModel { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_GROUP")]
    public string? ProductGroup { get; set; }

    [SugarColumn(ColumnName = "ENOUGH_CHECK")]
    public int? EnoughCheck { get; set; }

    [SugarColumn(ColumnName = "MRP_CONTROLLER")]
    public string? MrpController { get; set; }

    [SugarColumn(ColumnName = "TRACE_MODE")]
    public string? TraceMode { get; set; }

    [SugarColumn(ColumnName = "TRACE_LEVEL")]
    public string? TraceLevel { get; set; }

    [SugarColumn(ColumnName = "PURCHASE_TYPE")]
    public string? PurchaseType { get; set; }

    [SugarColumn(ColumnName = "VIRTUAL_FLAG")]
    public int? VirtualFlag { get; set; }

    [SugarColumn(ColumnName = "FEED_LOCATION")]
    public string? FeedLocation { get; set; }

    [SugarColumn(ColumnName = "RECOIL_FLAG")]
    public int? RecoilFlag { get; set; }

    [SugarColumn(ColumnName = "STATUS")]
    public int Status { get; set; }

    [SugarColumn(ColumnName = "MUF_CODE")]
    public string? MufCode { get; set; }

    [SugarColumn(ColumnName = "CUSTOMER_CODE")]
    public string? CustomerCode { get; set; }

    [SugarColumn(ColumnName = "PRODUCTION_ADDRESS")]
    public string? ProductionAddress { get; set; }

    [SugarColumn(ColumnName = "PRODUCT_TYPE")]
    public string? ProductType { get; set; }

    [SugarColumn(ColumnName = "BATTERY_TYPE")]
    public string? BatteryType { get; set; }

    [SugarColumn(ColumnName = "CONTAINER_CLUSTER")]
    public string? ContainerCluster { get; set; }

    [SugarColumn(ColumnName = "CLUSTER_PACK")]
    public string? ClusterPack { get; set; }

    [SugarColumn(ColumnName = "PACK_MODULE")]
    public string? PackModule { get; set; }

    [SugarColumn(ColumnName = "IS_LOADING")]
    public int? IsLoading { get; set; }

    [SugarColumn(ColumnName = "MATERIAL_FLAG")]
    public int? MaterialFlag { get; set; }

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

    [SugarColumn(ColumnName = "SCRAP_MATERIAL_CODE")]
    public string? ScrapMaterialCode { get; set; }

    [SugarColumn(ColumnName = "MODULE_PACK_TYPE")]
    public string? ModulePackType { get; set; }

    [SugarColumn(ColumnName = "JM_PRODUCT_TYPE")]
    public string? JmProductType { get; set; }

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

    [SugarColumn(ColumnName = "IS_REUSE")]
    public int? IsReuse { get; set; }

    [SugarColumn(ColumnName = "IS_LOTLOAD")]
    public int? IsLotload { get; set; }

    [SugarColumn(ColumnName = "IS_UOM_ADAPTER")]
    public int? IsUomAdapter { get; set; }
}
