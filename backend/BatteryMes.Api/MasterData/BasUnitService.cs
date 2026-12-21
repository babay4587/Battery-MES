using BatteryMes.Api.Data;
using SqlSugar;

namespace BatteryMes.Api.MasterData;

public sealed class BasUnitService(ISqlSugarClient db)
{
    public PageResult<BasUnitDto> Query(string? unitCode, string? unitName, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<BasUnit>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var code = unitCode.Trim();
            query = query.Where(item => item.UnitCode != null && item.UnitCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(unitName))
        {
            var name = unitName.Trim();
            query = query.Where(item => item.UnitName != null && item.UnitName.Contains(name));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.UnitCode).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<BasUnitDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public IReadOnlyList<BasUnitOptionDto> Options()
    {
        return db.Queryable<BasUnit>()
            .Where(item => item.DeleteFlag == 0 && item.UnitCode != null && item.UnitCode != "")
            .OrderBy(item => item.UnitCode)
            .ToList()
            .Select(item => new BasUnitOptionDto(item.Id, item.UnitCode ?? "", item.UnitName ?? ""))
            .ToList();
    }

    public BasUnitDto Create(SaveBasUnitRequest request, string user)
    {
        var unitCode = Require(request.UnitCode, "请输入单位符号");
        var unitName = Require(request.UnitName, "请输入单位名称");
        EnsureUnique(unitCode, unitName, null);
        var now = DateTime.Now;
        var row = new BasUnit
        {
            Id = Guid.NewGuid().ToString(),
            Plant = Clean(request.Plant),
            UnitCode = unitCode,
            UnitName = unitName,
            UnitType = request.UnitType ?? 1,
            Remark = Clean(request.Remark),
            DeleteFlag = 0,
            CreateBy = user,
            CreateTime = now,
        };
        db.Insertable(row).ExecuteCommand();
        return Map(row);
    }

    public BasUnitDto Update(string id, SaveBasUnitRequest request, string user)
    {
        var row = FindActive(id);
        var unitCode = Require(request.UnitCode, "请输入单位符号");
        var unitName = Require(request.UnitName, "请输入单位名称");
        EnsureUnique(unitCode, unitName, id);
        row.Plant = Clean(request.Plant);
        row.UnitCode = unitCode;
        row.UnitName = unitName;
        row.UnitType = request.UnitType ?? row.UnitType ?? 1;
        row.Remark = Clean(request.Remark);
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return Map(row);
    }

    public void Delete(string id, string user)
    {
        var row = FindActive(id);
        var used = db.Queryable<BasMaterial>()
            .Where(item => item.DeleteFlag == 0 && item.BasicUom == row.UnitCode)
            .Any();
        if (used)
        {
            throw new AppException(400, "还有物料在使用这个单位，不能删除");
        }

        row.DeleteFlag = 1;
        row.DeleteTime = DateTime.Now;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
    }

    private BasUnit FindActive(string id)
    {
        return db.Queryable<BasUnit>()
                .Where(item => item.Id == id && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "单位不存在");
    }

    private void EnsureUnique(string unitCode, string unitName, string? excludeId)
    {
        var codeQuery = db.Queryable<BasUnit>().Where(item => item.DeleteFlag == 0 && item.UnitCode == unitCode);
        var nameQuery = db.Queryable<BasUnit>().Where(item => item.DeleteFlag == 0 && item.UnitName == unitName);
        if (!string.IsNullOrWhiteSpace(excludeId))
        {
            codeQuery = codeQuery.Where(item => item.Id != excludeId);
            nameQuery = nameQuery.Where(item => item.Id != excludeId);
        }

        if (codeQuery.Any())
        {
            throw new AppException(400, "单位符号已存在");
        }

        if (nameQuery.Any())
        {
            throw new AppException(400, "单位名称已存在");
        }
    }

    private static BasUnitDto Map(BasUnit row) =>
        new(row.Id, row.Plant, row.UnitCode, row.UnitName, row.UnitType, row.Remark, row.CreateBy, row.CreateTime, row.ModifyBy, row.ModifyTime);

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
