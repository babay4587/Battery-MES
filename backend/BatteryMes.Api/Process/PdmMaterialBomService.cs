using BatteryMes.Api.Data;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Process;

public sealed class PdmMaterialBomService(ISqlSugarClient db)
{
    public PageResult<PdmMaterialBomDto> Query(string? materialCode, string? materialName, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PdmMaterialBom>().Where(item => item.DeleteFlag == 0);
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
        return new PageResult<PdmMaterialBomDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public PdmMaterialBomDto Create(SavePdmMaterialBomRequest request, string user)
    {
        var material = RequireMaterial(request.MaterialCode);
        var version = Require(request.BomVersion, "请输入 BOM 版本");
        EnsureUnique(material.MaterialCode ?? "", version, null);
        var row = new PdmMaterialBom
        {
            MaterialBomNid = Guid.NewGuid().ToString(),
            Status = Clean(request.Status) ?? "01",
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
            CreateDate = DateTime.Now.ToString("yyyy-MM-dd"),
        };
        Apply(row, request, material, version);
        db.Insertable(row).ExecuteCommand();
        return Map(row);
    }

    public PdmMaterialBomDto Update(string materialBomNid, SavePdmMaterialBomRequest request, string user)
    {
        var row = FindActive(materialBomNid);
        var material = RequireMaterial(request.MaterialCode);
        var version = Require(request.BomVersion, "请输入 BOM 版本");
        EnsureUnique(material.MaterialCode ?? "", version, materialBomNid);
        Apply(row, request, material, version);
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return Map(row);
    }

    public void Delete(string materialBomNid, string user)
    {
        var row = FindActive(materialBomNid);
        var now = DateTime.Now;
        row.DeleteFlag = 1;
        row.DeleteTime = now;
        row.ModifyBy = user;
        row.ModifyTime = now;
        db.Updateable(row).ExecuteCommand();
        db.Updateable<PdmMaterialBomItem>()
            .SetColumns(item => new PdmMaterialBomItem { DeleteFlag = 1, DeleteTime = now, ModifyBy = user, ModifyTime = now })
            .Where(item => item.MaterialBomNid == materialBomNid && item.DeleteFlag == 0)
            .ExecuteCommand();
    }

    public IReadOnlyList<PdmMaterialBomItemDto> Items(string materialBomNid)
    {
        FindActive(materialBomNid);
        return db.Queryable<PdmMaterialBomItem>()
            .Where(item => item.MaterialBomNid == materialBomNid && item.DeleteFlag == 0)
            .OrderBy(item => item.MaterialItemNo)
            .ToList()
            .Select(MapItem)
            .ToList();
    }

    public PdmMaterialBomItemDto AddItem(string materialBomNid, SavePdmMaterialBomItemRequest request, string user)
    {
        FindActive(materialBomNid);
        var material = RequireMaterial(request.MaterialCode);
        var row = new PdmMaterialBomItem
        {
            MaterialBomItemNid = Guid.NewGuid().ToString(),
            MaterialBomNid = materialBomNid,
            MaterialItemNo = Clean(request.MaterialItemNo) ?? NextItemNo(materialBomNid),
            MaterialCode = material.MaterialCode,
            MaterialName = Clean(request.MaterialName) ?? material.MaterialName,
            Quantity = request.Quantity ?? 1,
            BasicUom = Clean(request.BasicUom) ?? material.BasicUom,
            LossRate = request.LossRate,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        db.Insertable(row).ExecuteCommand();
        return MapItem(row);
    }

    public PdmMaterialBomItemDto UpdateItem(string materialBomNid, string itemNid, SavePdmMaterialBomItemRequest request, string user)
    {
        FindActive(materialBomNid);
        var row = FindItem(materialBomNid, itemNid);
        var material = RequireMaterial(request.MaterialCode ?? row.MaterialCode);
        row.MaterialItemNo = Clean(request.MaterialItemNo) ?? row.MaterialItemNo;
        row.MaterialCode = material.MaterialCode;
        row.MaterialName = Clean(request.MaterialName) ?? material.MaterialName;
        row.Quantity = request.Quantity ?? row.Quantity;
        row.BasicUom = Clean(request.BasicUom) ?? material.BasicUom;
        row.LossRate = request.LossRate;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return MapItem(row);
    }

    public void DeleteItem(string materialBomNid, string itemNid, string user)
    {
        FindActive(materialBomNid);
        var row = FindItem(materialBomNid, itemNid);
        row.DeleteFlag = 1;
        row.DeleteTime = DateTime.Now;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
    }

    private PdmMaterialBom FindActive(string materialBomNid)
    {
        return db.Queryable<PdmMaterialBom>()
                .Where(item => item.MaterialBomNid == materialBomNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "制造 BOM 不存在");
    }

    private PdmMaterialBomItem FindItem(string materialBomNid, string itemNid)
    {
        return db.Queryable<PdmMaterialBomItem>()
                .Where(item => item.MaterialBomNid == materialBomNid && item.MaterialBomItemNid == itemNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "BOM 明细不存在");
    }

    private void EnsureUnique(string materialCode, string version, string? excludeNid)
    {
        var query = db.Queryable<PdmMaterialBom>()
            .Where(item => item.DeleteFlag == 0 && item.MaterialCode == materialCode && item.BomVersion == version);
        if (!string.IsNullOrWhiteSpace(excludeNid))
        {
            query = query.Where(item => item.MaterialBomNid != excludeNid);
        }

        if (query.Any()) throw new AppException(400, "物料编码和 BOM 版本已存在");
    }

    private BasMaterial RequireMaterial(string? materialCode)
    {
        var code = (materialCode ?? "").Trim();
        if (code.Length == 0) throw new AppException(400, "请选择物料");
        return db.Queryable<BasMaterial>()
                .Where(item => item.DeleteFlag == 0 && item.MaterialCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "物料不存在，请先维护物料主数据");
    }

    private string NextItemNo(string materialBomNid)
    {
        var count = db.Queryable<PdmMaterialBomItem>().Count(item => item.MaterialBomNid == materialBomNid && item.DeleteFlag == 0);
        return ((count + 1) * 10).ToString("0000");
    }

    private static void Apply(PdmMaterialBom row, SavePdmMaterialBomRequest request, BasMaterial material, string version)
    {
        row.Plant = Clean(request.Plant);
        row.MaterialCode = material.MaterialCode;
        row.MaterialName = Clean(request.MaterialName) ?? material.MaterialName;
        row.BomVersion = version;
        row.Status = Clean(request.Status) ?? row.Status ?? "01";
        row.BasicQty = request.BasicQty ?? 1;
        row.BasicUom = Clean(request.BasicUom) ?? material.BasicUom;
        row.Text = Clean(request.Text);
    }

    private static PdmMaterialBomDto Map(PdmMaterialBom row) => new(
        row.MaterialBomNid, row.Plant, row.MaterialCode, row.MaterialName, row.BomVersion, row.Status, row.BasicQty, row.BasicUom, row.Text);

    private static PdmMaterialBomItemDto MapItem(PdmMaterialBomItem row) => new(
        row.MaterialBomItemNid, row.MaterialBomNid, row.MaterialItemNo, row.MaterialCode, row.MaterialName, row.Quantity, row.BasicUom, row.LossRate);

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
