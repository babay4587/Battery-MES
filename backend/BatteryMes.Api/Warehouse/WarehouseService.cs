using BatteryMes.Api.Data;
using BatteryMes.Api.Equipment;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Warehouse;

public sealed class WarehouseService(ISqlSugarClient db)
{
    public const string DefaultWarehouse = "LINE-01";

    public IReadOnlyList<WarehouseDto> ListWarehouses()
    {
        EnsureDefaultWarehouse();
        return db.Queryable<MmWarehouse>()
            .Where(item => item.DeleteFlag == 0)
            .OrderBy(item => item.WarehouseCode)
            .ToList()
            .Select(MapWarehouse)
            .ToList();
    }

    public WarehouseDto CreateWarehouse(SaveWarehouseRequest request, string user)
    {
        var code = Require(request.WarehouseCode, "请输入仓库编码");
        var name = Require(request.WarehouseName, "请输入仓库名称");
        if (db.Queryable<MmWarehouse>().Any(item => item.DeleteFlag == 0 && item.WarehouseCode == code))
        {
            throw new AppException(400, "仓库编码已存在");
        }

        var row = new MmWarehouse
        {
            Nid = Guid.NewGuid().ToString(),
            Types = 1,
            WarehouseCode = code,
            WarehouseName = name,
            WarehouseDesc = Clean(request.WarehouseDesc),
            Area = Clean(request.Area),
            Line = Clean(request.Line),
            System = "MES",
            DeleteFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        db.Insertable(row).ExecuteCommand();
        return MapWarehouse(row);
    }

    public PageResult<WarehouseStockDto> QueryStock(string? warehouseCode, string? materialCode, string? materialName, string? materialBatch, int pageIndex, int pageSize)
    {
        EnsureDefaultWarehouse();
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<MmWarehouseStock>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(warehouseCode))
        {
            var code = warehouseCode.Trim();
            query = query.Where(item => item.WarehouseCode == code);
        }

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

        if (!string.IsNullOrWhiteSpace(materialBatch))
        {
            var batch = materialBatch.Trim();
            query = query.Where(item => item.MaterialBatch != null && item.MaterialBatch.Contains(batch));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.ModifyTime, OrderByType.Desc)
            .OrderBy(item => item.CreateTime, OrderByType.Desc)
            .ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<WarehouseStockDto>(rows.Select(MapStock).ToList(), total, pageIndex, pageSize);
    }

    public IReadOnlyList<WarehouseMaterialOption> MaterialOptions()
    {
        return db.Queryable<BasMaterial>()
            .Where(item => item.DeleteFlag == 0)
            .OrderBy(item => item.MaterialCode)
            .ToList()
            .Where(item => !string.IsNullOrWhiteSpace(item.MaterialCode))
            .Select(item => new WarehouseMaterialOption(item.MaterialCode!, item.MaterialName, item.BasicUom))
            .ToList();
    }

    public WarehouseStockDto Receive(ReceiveStockRequest request, string user)
    {
        EnsureDefaultWarehouse();
        var warehouse = RequireWarehouse(request.WarehouseCode);
        var material = RequireMaterial(request.MaterialCode);
        var batch = Require(request.MaterialBatch, "请输入物料批次");
        var quantity = RequireQuantity(request.Quantity);
        var now = DateTime.Now;
        var existing = db.Queryable<MmWarehouseStock>()
            .Where(item => item.DeleteFlag == 0 && item.MaterialBatch == batch)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        MmWarehouseStock saved;
        db.Ado.BeginTran();
        try
        {
            if (existing is not null)
            {
                if (!string.Equals(existing.WarehouseCode, warehouse.WarehouseCode, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(existing.WarehouseCode))
                {
                    throw new AppException(400, $"批次 {batch} 已在仓库 {existing.WarehouseCode}");
                }

                if (!string.Equals(existing.MaterialCode, material.MaterialCode, StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException(400, $"批次 {batch} 已对应物料 {existing.MaterialCode}");
                }

                existing.WarehouseCode = warehouse.WarehouseCode;
                existing.MaterialName = material.MaterialName;
                existing.Uom = Clean(request.Uom) ?? material.BasicUom ?? existing.Uom;
                existing.InstockQty += quantity;
                existing.RemainQty += quantity;
                existing.ModifyBy = user;
                existing.ModifyTime = now;
                db.Updateable(existing).ExecuteCommand();
                saved = existing;
            }
            else
            {
                saved = new MmWarehouseStock
                {
                    Nid = Guid.NewGuid().ToString(),
                    WarehouseCode = warehouse.WarehouseCode,
                    MaterialCode = material.MaterialCode,
                    MaterialName = material.MaterialName,
                    MaterialBatch = batch,
                    Uom = Clean(request.Uom) ?? material.BasicUom,
                    InstockQty = quantity,
                    RemainQty = quantity,
                    MaterialStatus = 0,
                    DeleteFlag = 0,
                    CreateBy = user,
                    CreateTime = now,
                    ModifyBy = user,
                    ModifyTime = now,
                };
                db.Insertable(saved).ExecuteCommand();
            }

            WriteStockLog("1", quantity, batch, material.MaterialCode);
            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }

        return MapStock(saved);
    }

    public WarehouseReturnDto Return(ReturnStockRequest request, string user)
    {
        var batch = Require(request.MaterialBatch, "请输入物料批次");
        var quantity = RequireQuantity(request.Quantity);
        var stock = db.Queryable<MmWarehouseStock>()
                .Where(item => item.DeleteFlag == 0 && item.MaterialBatch == batch)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "物料批次不存在");
        if (!string.IsNullOrWhiteSpace(request.WarehouseCode)
            && !string.Equals(stock.WarehouseCode, request.WarehouseCode.Trim(), StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(stock.WarehouseCode))
        {
            throw new AppException(400, $"批次 {batch} 不在仓库 {request.WarehouseCode}");
        }

        if (stock.RemainQty < quantity)
        {
            throw new AppException(400, "退料数量不能大于库存数量");
        }

        var now = DateTime.Now;
        var row = new MmReturn
        {
            Nid = Guid.NewGuid().ToString(),
            ReturnNo = NextReturnNo(),
            WarehouseCode = stock.WarehouseCode,
            MaterialCode = stock.MaterialCode,
            MaterialName = stock.MaterialName,
            Uom = stock.Uom,
            ReturnQty = quantity,
            MaterialBatch = stock.MaterialBatch,
            Status = 0,
            SendStatus = "0",
            SendCount = 0,
            Remark = Clean(request.Remark),
            DeleteFlag = 0,
            CreateBy = user,
            CreateTime = now,
        };
        db.Ado.BeginTran();
        try
        {
            stock.RemainQty -= quantity;
            stock.ReturnQty += quantity;
            stock.ModifyBy = user;
            stock.ModifyTime = now;
            db.Updateable(stock).ExecuteCommand();
            db.Insertable(row).ExecuteCommand();
            WriteStockLog("2", quantity, stock.MaterialBatch, stock.MaterialCode);
            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }

        return MapReturn(row);
    }

    public PageResult<WarehouseReturnDto> QueryReturns(string? warehouseCode, string? materialBatch, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<MmReturn>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(warehouseCode))
        {
            var code = warehouseCode.Trim();
            query = query.Where(item => item.WarehouseCode == code);
        }

        if (!string.IsNullOrWhiteSpace(materialBatch))
        {
            var batch = materialBatch.Trim();
            query = query.Where(item => item.MaterialBatch != null && item.MaterialBatch.Contains(batch));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.CreateTime, OrderByType.Desc).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<WarehouseReturnDto>(rows.Select(MapReturn).ToList(), total, pageIndex, pageSize);
    }

    private void EnsureDefaultWarehouse()
    {
        if (db.Queryable<MmWarehouse>().Any(item => item.DeleteFlag == 0))
        {
            return;
        }

        db.Insertable(new MmWarehouse
        {
            Nid = Guid.NewGuid().ToString(),
            Types = 1,
            WarehouseCode = DefaultWarehouse,
            WarehouseName = "默认线边库",
            System = "MES",
            DeleteFlag = 0,
            CreateBy = "system",
            CreateTime = DateTime.Now,
        }).ExecuteCommand();
    }

    private MmWarehouse RequireWarehouse(string? warehouseCode)
    {
        var code = Clean(warehouseCode) ?? DefaultWarehouse;
        return db.Queryable<MmWarehouse>()
                .Where(item => item.DeleteFlag == 0 && item.WarehouseCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "线边库不存在");
    }

    private BasMaterial RequireMaterial(string? materialCode)
    {
        var code = Require(materialCode, "请选择物料");
        return db.Queryable<BasMaterial>()
                .Where(item => item.DeleteFlag == 0 && item.MaterialCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "物料不存在，请先维护物料主数据");
    }

    private string NextReturnNo()
    {
        return "RT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
    }

    private void WriteStockLog(string type, decimal quantity, string? batch, string? materialCode)
    {
        db.Insertable(new MmMaterialStockLog
        {
            Nid = Guid.NewGuid().ToString(),
            Type = type,
            LogQty = quantity,
            DeleteFlag = 0,
            MaterialBatch = batch,
            MaterialCode = materialCode,
            ArchiveFlag = 0,
            SendCount = 0,
        }).ExecuteCommand();
    }

    private static decimal RequireQuantity(decimal? quantity)
    {
        if (quantity is null or <= 0)
        {
            throw new AppException(400, "数量必须大于 0");
        }

        return quantity.Value;
    }

    private static string Require(string? value, string message)
    {
        return Clean(value) ?? throw new AppException(400, message);
    }

    private static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static WarehouseDto MapWarehouse(MmWarehouse item)
    {
        return new WarehouseDto(item.Nid, item.Types, item.Plant, item.WarehouseCode, item.WarehouseName, item.WarehouseDesc, item.Area, item.Line);
    }

    private static WarehouseStockDto MapStock(MmWarehouseStock item)
    {
        return new WarehouseStockDto(
            item.Nid,
            item.WarehouseCode,
            item.MaterialCode,
            item.MaterialName,
            item.MaterialBatch,
            item.Uom,
            item.InstockQty,
            item.RemainQty,
            item.ReturnQty,
            item.ConsumeQty,
            item.CreateTime,
            item.ModifyTime);
    }

    private static WarehouseReturnDto MapReturn(MmReturn item)
    {
        return new WarehouseReturnDto(
            item.Nid,
            item.ReturnNo,
            item.WarehouseCode,
            item.MaterialCode,
            item.MaterialName,
            item.MaterialBatch,
            item.Uom,
            item.ReturnQty,
            item.Status,
            item.Remark,
            item.CreateTime);
    }
}
