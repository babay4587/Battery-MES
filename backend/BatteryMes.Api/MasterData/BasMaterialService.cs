using BatteryMes.Api.Data;
using SqlSugar;

namespace BatteryMes.Api.MasterData;

public sealed class BasMaterialService(ISqlSugarClient db)
{
    public PageResult<BasMaterialDto> Query(string? materialCode, string? materialName, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<BasMaterial>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(materialCode))
        {
            var code = materialCode.Trim();
            query = query.Where(item => item.MaterialCode != null && item.MaterialCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(materialName))
        {
            var name = materialName.Trim();
            query = query.Where(item => item.MaterialName != null && item.MaterialName.Contains(name));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.MaterialCode).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<BasMaterialDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public BasMaterialDto Get(string materialNid)
    {
        return Map(FindActive(materialNid));
    }

    public BasMaterialDto Create(SaveBasMaterialRequest request, string user)
    {
        var materialCode = Require(request.MaterialCode, "请输入物料编码");
        var materialName = Require(request.MaterialName, "请输入物料名称");
        EnsureUnique(materialCode, null);
        EnsureUnit(request.BasicUom);
        var now = DateTime.Now;
        var row = new BasMaterial
        {
            MaterialNid = Guid.NewGuid().ToString(),
            DeleteFlag = 0,
            ArchiveFlag = 0,
            Status = request.Status ?? 1,
            CreateBy = user,
            CreateTime = now,
        };
        Apply(row, request, materialCode, materialName);
        db.Insertable(row).ExecuteCommand();
        return Map(row);
    }

    public BasMaterialDto Update(string materialNid, SaveBasMaterialRequest request, string user)
    {
        var row = FindActive(materialNid);
        var materialCode = Require(request.MaterialCode, "请输入物料编码");
        var materialName = Require(request.MaterialName, "请输入物料名称");
        EnsureUnique(materialCode, materialNid);
        EnsureUnit(request.BasicUom);
        Apply(row, request, materialCode, materialName);
        row.Status = request.Status ?? row.Status;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return Map(row);
    }

    public void Delete(string materialNid, string user)
    {
        var row = FindActive(materialNid);
        row.DeleteFlag = 1;
        row.DeleteTime = DateTime.Now;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
    }

    private BasMaterial FindActive(string materialNid)
    {
        return db.Queryable<BasMaterial>()
                .Where(item => item.MaterialNid == materialNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "物料不存在");
    }

    private void EnsureUnique(string materialCode, string? excludeNid)
    {
        var query = db.Queryable<BasMaterial>().Where(item => item.DeleteFlag == 0 && item.MaterialCode == materialCode);
        if (!string.IsNullOrWhiteSpace(excludeNid))
        {
            query = query.Where(item => item.MaterialNid != excludeNid);
        }

        if (query.Any())
        {
            throw new AppException(400, "物料编码已存在");
        }
    }

    private void EnsureUnit(string? basicUom)
    {
        var code = Clean(basicUom);
        if (code is null) return;
        var exists = db.Queryable<BasUnit>().Any(item => item.DeleteFlag == 0 && item.UnitCode == code);
        if (!exists)
        {
            throw new AppException(400, "基本单位不存在，请先维护单位");
        }
    }

    private static void Apply(BasMaterial row, SaveBasMaterialRequest request, string materialCode, string materialName)
    {
        row.Plant = Clean(request.Plant);
        row.MaterialCode = materialCode;
        row.MaterialName = materialName;
        row.MaterialClassCode = Clean(request.MaterialClassCode);
        row.BasicUom = Clean(request.BasicUom);
        row.WeightUom = Clean(request.WeightUom);
        row.StorageLife = request.StorageLife;
        row.RemainLife = request.RemainLife;
        row.DeleteMark = Clean(request.DeleteMark);
        row.CrossPlantStatus = Clean(request.CrossPlantStatus);
        row.BatchMark = Clean(request.BatchMark);
        row.InspectMark = Clean(request.InspectMark);
        row.ShipUom = Clean(request.ShipUom);
        row.InspectionCycle = request.InspectionCycle;
        row.UomMolecule = request.UomMolecule;
        row.UomDenominator = request.UomDenominator;
        row.UomCoefficient = request.UomCoefficient;
        row.BMaterialCode = Clean(request.BMaterialCode);
        row.DisMaterialCode = Clean(request.DisMaterialCode);
        row.MaterialGroupCode = Clean(request.MaterialGroupCode);
        row.MaterialGroupName = Clean(request.MaterialGroupName);
        row.MaterialModelCode = Clean(request.MaterialModelCode);
        row.MaterialModelName = Clean(request.MaterialModelName);
        row.Meinh = Clean(request.Meinh);
        row.ProductModel = Clean(request.ProductModel);
        row.ProductGroup = Clean(request.ProductGroup);
        row.EnoughCheck = request.EnoughCheck;
        row.MrpController = Clean(request.MrpController);
        row.TraceMode = Clean(request.TraceMode);
        row.TraceLevel = Clean(request.TraceLevel);
        row.PurchaseType = Clean(request.PurchaseType);
        row.VirtualFlag = request.VirtualFlag;
        row.FeedLocation = Clean(request.FeedLocation);
        row.RecoilFlag = request.RecoilFlag;
        row.MufCode = Clean(request.MufCode);
        row.CustomerCode = Clean(request.CustomerCode);
        row.ProductionAddress = Clean(request.ProductionAddress);
        row.ProductType = Clean(request.ProductType);
        row.BatteryType = Clean(request.BatteryType);
        row.ContainerCluster = Clean(request.ContainerCluster);
        row.ClusterPack = Clean(request.ClusterPack);
        row.PackModule = Clean(request.PackModule);
        row.IsLoading = request.IsLoading;
        row.MaterialFlag = request.MaterialFlag;
        row.ScrapMaterialCode = Clean(request.ScrapMaterialCode);
        row.ModulePackType = Clean(request.ModulePackType);
        row.JmProductType = Clean(request.JmProductType);
        row.IsReuse = request.IsReuse;
        row.IsLotload = request.IsLotload;
        row.IsUomAdapter = request.IsUomAdapter;
    }

    private static BasMaterialDto Map(BasMaterial row) => new(
        row.MaterialNid,
        row.Plant,
        row.MaterialCode,
        row.MaterialName,
        row.MaterialClassCode,
        row.BasicUom,
        row.WeightUom,
        row.StorageLife,
        row.RemainLife,
        row.DeleteMark,
        row.CrossPlantStatus,
        row.BatchMark,
        row.InspectMark,
        row.ShipUom,
        row.InspectionCycle,
        row.UomMolecule,
        row.UomDenominator,
        row.UomCoefficient,
        row.BMaterialCode,
        row.DisMaterialCode,
        row.MaterialGroupCode,
        row.MaterialGroupName,
        row.MaterialModelCode,
        row.MaterialModelName,
        row.Meinh,
        row.ProductModel,
        row.ProductGroup,
        row.EnoughCheck,
        row.MrpController,
        row.TraceMode,
        row.TraceLevel,
        row.PurchaseType,
        row.VirtualFlag,
        row.FeedLocation,
        row.RecoilFlag,
        row.Status,
        row.MufCode,
        row.CustomerCode,
        row.ProductionAddress,
        row.ProductType,
        row.BatteryType,
        row.ContainerCluster,
        row.ClusterPack,
        row.PackModule,
        row.IsLoading,
        row.MaterialFlag,
        row.ScrapMaterialCode,
        row.ModulePackType,
        row.JmProductType,
        row.IsReuse,
        row.IsLotload,
        row.IsUomAdapter,
        row.CreateBy,
        row.CreateTime,
        row.ModifyBy,
        row.ModifyTime);

    private static string Require(string? value, string message)
    {
        var text = value?.Trim() ?? "";
        if (text.Length == 0) throw new AppException(400, message);
        return text;
    }

    private static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
