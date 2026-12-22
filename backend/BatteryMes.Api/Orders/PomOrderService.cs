using BatteryMes.Api.Data;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Orders;

public sealed class PomOrderService(ISqlSugarClient db)
{
    public PageResult<PomOrderDto> Query(string? orderNo, string? materialCode, string? materialName, int? mesOrderStatus, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PomOrderMaster>().Where(item => item.DeleteFlag == 0 && item.Type == 1);
        if (!string.IsNullOrWhiteSpace(orderNo))
        {
            var code = orderNo.Trim();
            query = query.Where(item => item.OrderNo.Contains(code));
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

        if (mesOrderStatus.HasValue)
        {
            query = query.Where(item => item.MesOrderStatus == mesOrderStatus.Value);
        }

        var total = 0;
        var rows = query.OrderBy(item => item.CreateTime, OrderByType.Desc).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<PomOrderDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public PomOrderDto Get(string orderNo)
    {
        return Map(FindActive(orderNo));
    }

    public PomOrderDto Create(SavePomOrderRequest request, string user)
    {
        var material = RequireMaterial(request.MaterialCode);
        var process = RequireProcess(request.ProcessNid, material.MaterialCode);
        var quantity = RequireQuantity(request.Quantity);
        var orderNo = Clean(request.OrderNo) ?? NextOrderNo();
        if (db.Queryable<PomOrderMaster>().Any(item => item.OrderNo == orderNo && item.DeleteFlag == 0))
        {
            throw new AppException(400, "工单号已存在");
        }

        var nid = Guid.NewGuid().ToString();
        var now = DateTime.Now;
        var order = new PomOrderMaster
        {
            Nid = nid,
            OrderNo = orderNo,
            Type = 1,
            MesOrderStatus = 0,
            DoStatus = 0,
            RetryNum = 0,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = now,
        };
        Apply(order, request, material, process, quantity);
        db.Insertable(order).ExecuteCommand();
        UpsertLink(order, process.ProcessNid, user, now);
        RebuildDetails(order, process, user, now);
        return Map(order);
    }

    public PomOrderDto Update(string orderNo, SavePomOrderRequest request, string user)
    {
        var order = FindActive(orderNo);
        EnsureDraft(order);
        var material = RequireMaterial(request.MaterialCode);
        var process = RequireProcess(request.ProcessNid, material.MaterialCode);
        var quantity = RequireQuantity(request.Quantity);
        Apply(order, request, material, process, quantity);
        order.ModifyBy = user;
        order.ModifyTime = DateTime.Now;
        db.Updateable(order).ExecuteCommand();
        UpsertLink(order, process.ProcessNid, user, DateTime.Now);
        RebuildDetails(order, process, user, DateTime.Now);
        return Map(order);
    }

    public void Delete(string orderNo, string user)
    {
        var order = FindActive(orderNo);
        EnsureDraft(order);
        var now = DateTime.Now;
        order.DeleteFlag = 1;
        order.DeleteTime = now;
        order.ModifyBy = user;
        order.ModifyTime = now;
        db.Updateable(order).ExecuteCommand();
        SoftDeleteChildren(orderNo, user, now);
    }

    public PomOrderDto Publish(string orderNo, string user)
    {
        var order = FindActive(orderNo);
        if (order.MesOrderStatus != 0)
        {
            throw new AppException(400, "工单状态非新建，不允许发布");
        }

        var link = FindLink(orderNo) ?? throw new AppException(400, "工单还没有工艺路线，不能发布");
        if (string.IsNullOrWhiteSpace(link.ProcessNid))
        {
            throw new AppException(400, "请先选择工艺路线再发布");
        }

        var hasOperation = db.Queryable<PomOrderOperation>().Any(item => item.OrderNo == orderNo && item.DeleteFlag == 0);
        if (!hasOperation)
        {
            throw new AppException(400, "工艺路线还没有工序，不能发布");
        }

        var now = DateTime.Now;
        order.MesOrderStatus = 1;
        order.ModifyBy = user;
        order.ModifyTime = now;
        db.Updateable(order).ExecuteCommand();
        link.MesOrderStatus = 1;
        link.ModifyBy = user;
        link.ModifyTime = now;
        db.Updateable(link).ExecuteCommand();
        return Map(order);
    }

    public PomOrderDto Start(string orderNo, string user)
    {
        var order = FindActive(orderNo);
        if (order.MesOrderStatus != 1)
        {
            throw new AppException(400, "工单状态非发布，不允许开工");
        }

        var link = FindLink(orderNo) ?? throw new AppException(400, "工单还没有工艺路线，不能开工");
        if (string.IsNullOrWhiteSpace(link.ProcessNid))
        {
            throw new AppException(400, "请先选择工艺路线再开工");
        }

        if (link.IsStop == 1)
        {
            throw new AppException(400, "工单已暂停，不能开工");
        }

        var hasOperation = db.Queryable<PomOrderOperation>().Any(item => item.OrderNo == orderNo && item.DeleteFlag == 0);
        if (!hasOperation)
        {
            throw new AppException(400, "工艺路线还没有工序，不能开工");
        }

        var now = DateTime.Now;
        order.MesOrderStatus = 3;
        order.ActStartDate ??= now;
        order.ModifyBy = user;
        order.ModifyTime = now;
        db.Updateable(order).ExecuteCommand();
        link.MesOrderStatus = 3;
        link.ModifyBy = user;
        link.ModifyTime = now;
        db.Updateable(link).ExecuteCommand();
        return Map(order);
    }

    public IReadOnlyList<PomOrderOperationDto> Operations(string orderNo)
    {
        FindActive(orderNo);
        return db.Queryable<PomOrderOperation>()
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .OrderBy(item => item.OperationLineNo)
            .ToList()
            .Select(item => new PomOrderOperationDto(item.Nid, item.OperationLineNo, item.OperationCode, item.OperationName, item.OperationQuantity, item.ConfirmedQtyGood, item.ConfirmedQtyScrap, item.WorkCenterCode, item.WorkCenterName))
            .ToList();
    }

    public IReadOnlyList<PomOrderBomDto> Boms(string orderNo)
    {
        FindActive(orderNo);
        return db.Queryable<PomOrderBomMaster>()
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .OrderBy(item => item.LineNo)
            .ToList()
            .Select(item => new PomOrderBomDto(item.Nid, item.LineNo, item.MaterialCode, item.MaterialName, item.BomQuantity, item.BomUom))
            .ToList();
    }

    public IReadOnlyList<ProcessOptionDto> ProcessOptions(string? materialCode)
    {
        var query = db.Queryable<PdmProcessMaster>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(materialCode))
        {
            var code = materialCode.Trim();
            query = query.Where(item => item.MaterialCode == code);
        }

        return query.OrderBy(item => item.ProcessCode)
            .ToList()
            .Select(item => new ProcessOptionDto(item.ProcessNid, item.ProcessCode, item.ProcessVersion, item.MaterialCode, item.BomVersion))
            .ToList();
    }

    public IReadOnlyList<BomOptionDto> BomOptions(string? materialCode)
    {
        var query = db.Queryable<PdmMaterialBom>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(materialCode))
        {
            var code = materialCode.Trim();
            query = query.Where(item => item.MaterialCode == code);
        }

        return query.OrderBy(item => item.BomVersion)
            .ToList()
            .Select(item => new BomOptionDto(item.MaterialBomNid, item.MaterialCode, item.BomVersion))
            .ToList();
    }

    private PomOrderMaster FindActive(string orderNo)
    {
        return db.Queryable<PomOrderMaster>()
                .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0 && item.Type == 1)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "手工工单不存在");
    }

    private PomOrderLinkMaster? FindLink(string orderNo)
    {
        return db.Queryable<PomOrderLinkMaster>()
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .Take(1)
            .ToList()
            .FirstOrDefault();
    }

    private static void EnsureDraft(PomOrderMaster order)
    {
        if (order.MesOrderStatus != 0)
        {
            throw new AppException(400, "已发布的工单不能再改");
        }
    }

    private BasMaterial RequireMaterial(string? materialCode)
    {
        var code = (materialCode ?? "").Trim();
        if (code.Length == 0) throw new AppException(400, "请选择产品物料");
        return db.Queryable<BasMaterial>()
                .Where(item => item.DeleteFlag == 0 && item.MaterialCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "产品物料不存在，请先维护物料主数据");
    }

    private PdmProcessMaster RequireProcess(string? processNid, string? materialCode)
    {
        var nid = (processNid ?? "").Trim();
        if (nid.Length == 0) throw new AppException(400, "请选择工艺路线");
        var process = db.Queryable<PdmProcessMaster>()
                .Where(item => item.ProcessNid == nid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "工艺路线不存在");
        if (!string.Equals(process.MaterialCode, materialCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(400, "工艺路线和产品物料不一致");
        }

        return process;
    }

    private static decimal RequireQuantity(decimal? quantity)
    {
        if (quantity is null or <= 0) throw new AppException(400, "工单数量必须大于 0");
        return quantity.Value;
    }

    private string NextOrderNo()
    {
        return "MO" + DateTime.Now.ToString("yyyyMMddHHmmss");
    }

    private void Apply(PomOrderMaster order, SavePomOrderRequest request, BasMaterial material, PdmProcessMaster process, decimal quantity)
    {
        order.Plant = Clean(request.Plant);
        order.OrderType = Clean(request.OrderType) ?? "ZP10";
        order.MaterialCode = material.MaterialCode;
        order.MaterialName = Clean(request.MaterialName) ?? material.MaterialName;
        order.Quantity = quantity;
        order.BasicUom = Clean(request.BasicUom) ?? material.BasicUom;
        order.PlanStartDate = request.PlanStartDate;
        order.PlanEndDate = request.PlanEndDate;
        order.BomVersion = Clean(request.BomVersion) ?? process.BomVersion;
        order.LineCode = Clean(request.LineCode) ?? process.ProductionLine;
        order.SaleOrder = Clean(request.SaleOrder);
        order.CustomerName = Clean(request.CustomerName);
        order.Type = 1;
    }

    private void UpsertLink(PomOrderMaster order, string processNid, string user, DateTime now)
    {
        var link = FindLink(order.OrderNo);
        if (link is null)
        {
            var nid = Guid.NewGuid().ToString();
            db.Insertable(new PomOrderLinkMaster
            {
                Nid = nid,
                Id = nid,
                OrderNo = order.OrderNo,
                ProcessNid = processNid,
                MesOrderStatus = 0,
                IsStop = 0,
                PlannedOutput = order.Quantity ?? 0,
                DeleteFlag = 0,
                ArchiveFlag = 0,
                CreateBy = user,
                CreateTime = now,
            }).ExecuteCommand();
            return;
        }

        link.ProcessNid = processNid;
        link.PlannedOutput = order.Quantity ?? 0;
        link.ModifyBy = user;
        link.ModifyTime = now;
        db.Updateable(link).ExecuteCommand();
    }

    private void RebuildDetails(PomOrderMaster order, PdmProcessMaster process, string user, DateTime now)
    {
        SoftDeleteDetails(order.OrderNo, user, now);
        var operations = db.Queryable<PdmProcessOperationMaster>()
            .Where(item => item.ProcessNid == process.ProcessNid && item.DeleteFlag == 0)
            .OrderBy(item => item.OperationSequence)
            .ToList();
        foreach (var operation in operations)
        {
            db.Insertable(new PomOrderOperation
            {
                Nid = Guid.NewGuid().ToString(),
                Plant = order.Plant,
                OrderNo = order.OrderNo,
                OperationLineNo = operation.OperationSequence.ToString("0000"),
                WorkCenterCode = operation.WorkCenterCode,
                WorkCenterName = operation.WorkCenterName,
                ControlCode = operation.ControlCode,
                OperationName = operation.OperationName,
                OperationQuantity = (double)(order.Quantity ?? 0),
                OperationCode = operation.OperationCode,
                BasicUom = order.BasicUom,
                DeleteFlag = 0,
                ArchiveFlag = 0,
                CreateBy = user,
                CreateTime = now,
            }).ExecuteCommand();
            db.Insertable(new PomOrderOperationLink
            {
                Id = Guid.NewGuid().ToString(),
                OrderNo = order.OrderNo,
                OperationCode = operation.OperationCode,
                PlannedOutput = order.Quantity ?? 0,
                DeleteFlag = 0,
                ArchiveFlag = 0,
                CreateBy = user,
                CreateTime = now,
            }).ExecuteCommand();
        }

        if (string.IsNullOrWhiteSpace(order.BomVersion) || string.IsNullOrWhiteSpace(order.MaterialCode))
        {
            return;
        }

        var bom = db.Queryable<PdmMaterialBom>()
            .Where(item => item.DeleteFlag == 0 && item.MaterialCode == order.MaterialCode && item.BomVersion == order.BomVersion)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (bom is null) return;

        var items = db.Queryable<PdmMaterialBomItem>()
            .Where(item => item.MaterialBomNid == bom.MaterialBomNid && item.DeleteFlag == 0)
            .OrderBy(item => item.MaterialItemNo)
            .ToList();
        var qty = (double)(order.Quantity ?? 0);
        var basicQty = bom.BasicQty is > 0 ? bom.BasicQty.Value : 1;
        foreach (var item in items)
        {
            var unitQty = item.Quantity ?? 0;
            var need = unitQty * qty / basicQty;
            db.Insertable(new PomOrderBomMaster
            {
                Nid = Guid.NewGuid().ToString(),
                OrderNo = order.OrderNo,
                LineNo = item.MaterialItemNo,
                MaterialCode = item.MaterialCode,
                MaterialName = item.MaterialName,
                BasicQuantity = need,
                BasicUom = item.BasicUom,
                BomQuantity = need,
                BomUom = item.BasicUom,
                AttritionRate = item.LossRate,
                DeleteFlag = 0,
                ArchiveFlag = 0,
                CreateBy = user,
                CreateTime = now,
            }).ExecuteCommand();
        }
    }

    private void SoftDeleteChildren(string orderNo, string user, DateTime now)
    {
        db.Updateable<PomOrderLinkMaster>()
            .SetColumns(item => new PomOrderLinkMaster { DeleteFlag = 1, DeleteTime = now, ModifyBy = user, ModifyTime = now })
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .ExecuteCommand();
        SoftDeleteDetails(orderNo, user, now);
    }

    private void SoftDeleteDetails(string orderNo, string user, DateTime now)
    {
        db.Updateable<PomOrderOperation>()
            .SetColumns(item => new PomOrderOperation { DeleteFlag = 1, DeleteTime = now, ModifyBy = user, ModifyTime = now })
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .ExecuteCommand();
        db.Updateable<PomOrderBomMaster>()
            .SetColumns(item => new PomOrderBomMaster { DeleteFlag = 1, DeleteTime = now, ModifyBy = user, ModifyTime = now })
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .ExecuteCommand();
        db.Updateable<PomOrderOperationLink>()
            .SetColumns(item => new PomOrderOperationLink { DeleteFlag = 1, DeleteTime = now, ModifyBy = user, ModifyTime = now })
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .ExecuteCommand();
    }

    private PomOrderDto Map(PomOrderMaster order)
    {
        var link = FindLink(order.OrderNo);
        PdmProcessMaster? process = null;
        if (!string.IsNullOrWhiteSpace(link?.ProcessNid))
        {
            process = db.Queryable<PdmProcessMaster>()
                .Where(item => item.ProcessNid == link.ProcessNid)
                .Take(1)
                .ToList()
                .FirstOrDefault();
        }

        return new PomOrderDto(
            order.Nid ?? order.OrderNo,
            order.OrderNo,
            order.Plant,
            order.OrderType,
            order.MaterialCode,
            order.MaterialName,
            order.Quantity,
            order.BasicUom,
            order.PlanStartDate,
            order.PlanEndDate,
            order.BomVersion,
            order.LineCode,
            order.SaleOrder,
            order.CustomerName,
            order.Type,
            order.MesOrderStatus,
            order.ActStartDate,
            link?.ProcessNid,
            process?.ProcessCode,
            process?.ProcessVersion);
    }

    private static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
