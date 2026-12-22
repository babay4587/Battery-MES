using BatteryMes.Api.Data;
using BatteryMes.Api.Equipment;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Wip;

public sealed class PrdWipExecutionService(ISqlSugarClient db, ProductionService production)
{
    public const string DefaultEquipment = "MANUAL-01";

    public PageResult<WipCellDto> Query(string? orderNo, string? lotNo, string? currOperation, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PrdWipCell>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(orderNo))
        {
            var code = orderNo.Trim();
            query = query.Where(item => item.OrderNo != null && item.OrderNo.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(lotNo))
        {
            var code = lotNo.Trim();
            query = query.Where(item => item.LotNo != null && item.LotNo.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(currOperation))
        {
            var code = currOperation.Trim();
            query = query.Where(item => item.CurrOperation == code);
        }

        var total = 0;
        var rows = query.OrderBy(item => item.ModifyTime, OrderByType.Desc)
            .OrderBy(item => item.CreateTime, OrderByType.Desc)
            .ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<WipCellDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public WipCellDto Get(string lotNo)
    {
        return Map(FindWip(lotNo) ?? throw new AppException(404, "在制品不存在"));
    }

    public IReadOnlyList<WipEquipmentOption> EquipmentOptions()
    {
        var options = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            [DefaultEquipment] = "人工现场",
        };

        foreach (var dev in db.Queryable<EamDev>().Where(item => item.DeleteFlag == 0).ToList())
        {
            if (string.IsNullOrWhiteSpace(dev.DevCode)) continue;
            options[dev.DevCode] = string.IsNullOrWhiteSpace(dev.DevName) ? dev.DevCode : dev.DevName;
        }

        foreach (var node in db.Queryable<FmNode>().Where(item => item.IsDeleted == 0 && item.LevelNid == "EQUIPMENT").ToList())
        {
            if (string.IsNullOrWhiteSpace(node.Name)) continue;
            options.TryAdd(node.Name, node.Name);
        }

        return options
            .OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .Select(item => new WipEquipmentOption(item.Key, item.Value))
            .ToList();
    }

    public IReadOnlyList<WipRouteOperation> Route(string orderNo)
    {
        RequireStartedOrder(orderNo);
        return LoadRoute(orderNo)
            .Select(item => new WipRouteOperation(item.LineNo, item.OperationCode, item.OperationName))
            .ToList();
    }

    public WipCellDto MoveIn(SaveWipMoveRequest request, string user)
    {
        var order = RequireStartedOrder(request.OrderNo);
        var lotNo = RequireLot(request.LotNo);
        var route = LoadRoute(order.OrderNo);
        if (route.Count == 0)
        {
            throw new AppException(400, "工单工艺路线还没有工序");
        }

        var wip = FindWip(lotNo);
        if (wip is not null && !string.IsNullOrWhiteSpace(wip.OrderNo) && wip.OrderNo != order.OrderNo)
        {
            throw new AppException(400, $"电芯 {lotNo} 已在工单 {wip.OrderNo} 上");
        }

        if (wip is { OperationStatus: 1 })
        {
            throw new AppException(400, $"电芯 {lotNo} 已在工序 {wip.CurrOperation} 进站，请先出站");
        }

        var expected = NextInboundOperation(route, wip);
        if (expected is null)
        {
            throw new AppException(400, $"电芯 {lotNo} 已走完工单工艺路线");
        }

        var operation = Clean(request.OperationCode) ?? expected.OperationCode;
        if (!string.Equals(operation, expected.OperationCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(400, $"当前应按工艺路线进入工序 {expected.OperationCode}");
        }

        var equipment = Clean(request.EquipmentCode) ?? DefaultEquipment;
        PrepareStation(order, equipment, expected);

        var response = production.MoveIn(new MoveInRequest
        {
            EquipmentInfo =
            [
                new MoveInEquipment
                {
                    EquipmentCode = equipment,
                    EmployeeNo = user,
                    OprSequenceNo = expected.OperationCode,
                    SerialNos = [new MoveInSerial { SerialNo = lotNo, IsRealFlag = true }],
                },
            ],
        });
        var result = response.EquipmentInfo.FirstOrDefault();
        if (result is null || !result.Result)
        {
            throw new AppException(400, string.IsNullOrWhiteSpace(result?.Message) ? "进站失败" : result.Message);
        }

        var saved = FindWip(lotNo) ?? throw new AppException(500, "进站后没有写到在制品");
        var now = DateTime.Now;
        saved.OrderNo = order.OrderNo;
        saved.MaterialCode = order.MaterialCode;
        saved.MaterialName = order.MaterialName;
        saved.OrderType = order.OrderType;
        saved.ProcessNid = LinkProcessNid(order.OrderNo);
        saved.NextOperation = NextOperationCode(route, expected.OperationCode);
        saved.InTime = now;
        saved.OutTime = null;
        saved.OpType = 3;
        saved.WipStatus = 1;
        saved.ModifyBy = user;
        saved.ModifyTime = now;
        saved.CreateBy ??= user;
        db.Updateable(saved).ExecuteCommand();
        return Map(saved);
    }

    public WipCellDto MoveOut(SaveWipMoveRequest request, string user)
    {
        var order = RequireStartedOrder(request.OrderNo);
        var lotNo = RequireLot(request.LotNo);
        var wip = FindWip(lotNo) ?? throw new AppException(400, $"电芯 {lotNo} 还没有进站");
        if (!string.IsNullOrWhiteSpace(wip.OrderNo) && wip.OrderNo != order.OrderNo)
        {
            throw new AppException(400, $"电芯 {lotNo} 已在工单 {wip.OrderNo} 上");
        }

        if (wip.OperationStatus != 1)
        {
            throw new AppException(400, $"电芯 {lotNo} 当前不是已进站状态，不能出站");
        }

        var route = LoadRoute(order.OrderNo);
        var current = route.FirstOrDefault(item => string.Equals(item.OperationCode, wip.CurrOperation, StringComparison.OrdinalIgnoreCase))
            ?? throw new AppException(400, $"当前工序 {wip.CurrOperation} 不在工单工艺路线上");
        var requested = Clean(request.OperationCode);
        if (requested is not null && !string.Equals(requested, current.OperationCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(400, $"当前应在工序 {current.OperationCode} 出站");
        }

        var equipment = Clean(request.EquipmentCode) ?? wip.EquipmentCode ?? DefaultEquipment;
        PrepareStation(order, equipment, current);

        var response = production.MoveOut(new MoveOutRequest
        {
            EquipmentInfo =
            [
                new MoveOutEquipment
                {
                    EquipmentCode = equipment,
                    EmployeeNo = user,
                    OprSequenceNo = current.OperationCode,
                    Outputs = [new MoveOutOutput { SerialNo = lotNo, IsRealFlag = true, PassFlag = true }],
                },
            ],
        });
        var result = response.EquipmentInfo.FirstOrDefault();
        if (result is null || !result.ResultFlag)
        {
            throw new AppException(400, string.IsNullOrWhiteSpace(result?.Message) ? "出站失败" : result.Message);
        }

        var saved = FindWip(lotNo) ?? throw new AppException(500, "出站后没有写到在制品");
        var now = DateTime.Now;
        saved.NextOperation = NextOperationCode(route, current.OperationCode);
        saved.OutTime = now;
        saved.OpType = 4;
        saved.IsOk = 1;
        saved.ModifyBy = user;
        saved.ModifyTime = now;
        db.Updateable(saved).ExecuteCommand();
        return Map(saved);
    }

    private PomOrderMaster RequireStartedOrder(string? orderNo)
    {
        var code = Clean(orderNo) ?? throw new AppException(400, "请选择已开工工单");
        var order = db.Queryable<PomOrderMaster>()
                .Where(item => item.OrderNo == code && item.DeleteFlag == 0 && item.Type == 1)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "手工工单不存在");
        if (order.MesOrderStatus != 3)
        {
            throw new AppException(400, "只有在制工单可以现场进出站");
        }

        return order;
    }

    private List<RouteStep> LoadRoute(string orderNo)
    {
        var orderOps = db.Queryable<PomOrderOperation>()
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .ToList()
            .Where(item => !string.IsNullOrWhiteSpace(item.OperationCode))
            .OrderBy(item => item.OperationLineNo, StringComparer.OrdinalIgnoreCase)
            .Select(item => new RouteStep(item.OperationLineNo, item.OperationCode!, item.OperationName))
            .ToList();
        if (orderOps.Count > 0)
        {
            return orderOps;
        }

        var processNid = LinkProcessNid(orderNo);
        if (string.IsNullOrWhiteSpace(processNid))
        {
            return [];
        }

        return db.Queryable<PdmProcessOperation>()
            .Where(item => item.DeleteFlag == 0 && item.ProcessNid == processNid)
            .OrderBy(item => item.OperationSequence)
            .ToList()
            .Where(item => !string.IsNullOrWhiteSpace(item.OperationCode))
            .Select(item => new RouteStep(item.OperationSequence.ToString(), item.OperationCode!, item.OperationName))
            .ToList();
    }

    private void PrepareStation(PomOrderMaster order, string equipment, RouteStep operation)
    {
        EnsureDev(equipment, operation.OperationCode);
        EnsureMapping(operation.OperationCode);
        EnsureConfig(equipment);
        EnsureProcessOperations(order.OrderNo);
        UpsertResource(order, equipment, operation);
    }

    private void EnsureDev(string equipment, string? operation)
    {
        var existing = db.Queryable<EamDev>()
            .Where(item => item.DeleteFlag == 0 && item.DevCode == equipment)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new EamDev
            {
                Nid = Guid.NewGuid().ToString(),
                DevCode = equipment,
                DevName = equipment == DefaultEquipment ? "人工现场" : equipment,
                DevStatus = "StandBy",
                Operation = operation,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        if (!string.IsNullOrWhiteSpace(operation) && existing.Operation != operation)
        {
            existing.Operation = operation;
            db.Updateable(existing).ExecuteCommand();
        }
    }

    private void EnsureMapping(string? operation)
    {
        if (string.IsNullOrWhiteSpace(operation)) return;
        if (db.Queryable<PrdOperationMapping>().Any(item => item.DeleteFlag == 0 && item.OperationCode == operation))
        {
            return;
        }

        db.Insertable(new PrdOperationMapping
        {
            Nid = Guid.NewGuid().ToString(),
            OperationCode = operation,
            TableWip = "PRD_WIP_CELL",
            ProductType = "CELL",
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureConfig(string equipment)
    {
        if (db.Queryable<PrdOperationConfiguration>().Any(item => item.DeleteFlag == 0 && item.EquipmentCode == equipment))
        {
            return;
        }

        db.Insertable(new PrdOperationConfiguration
        {
            Nid = Guid.NewGuid().ToString(),
            EquipmentCode = equipment,
            IsCheckInbound = 1,
            IsCheckOutboundDuration = 0,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureProcessOperations(string orderNo)
    {
        var processNid = LinkProcessNid(orderNo);
        if (string.IsNullOrWhiteSpace(processNid))
        {
            throw new AppException(400, "工单还没有工艺路线");
        }

        var existing = db.Queryable<PdmProcessOperation>()
            .Where(item => item.DeleteFlag == 0 && item.ProcessNid == processNid)
            .ToList();
        var route = LoadRoute(orderNo);
        var sequence = 10;
        foreach (var step in route)
        {
            if (existing.Any(item => item.OperationCode == step.OperationCode))
            {
                sequence += 10;
                continue;
            }

            db.Insertable(new PdmProcessOperation
            {
                Nid = Guid.NewGuid().ToString(),
                ProcessOpNid = Guid.NewGuid().ToString(),
                ProcessNid = processNid,
                OperationCode = step.OperationCode,
                OperationName = step.OperationName,
                OperationSequence = sequence,
                DeleteFlag = 0,
            }).ExecuteCommand();
            sequence += 10;
        }
    }

    private void UpsertResource(PomOrderMaster order, string equipment, RouteStep operation)
    {
        var processNid = LinkProcessNid(order.OrderNo);
        var process = string.IsNullOrWhiteSpace(processNid)
            ? null
            : db.Queryable<PdmProcessMaster>().Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0).Take(1).ToList().FirstOrDefault();
        var existing = db.Queryable<PrdResourceContent>()
            .Where(item => item.DeleteFlag == 0 && item.EquipmentCode == equipment)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new PrdResourceContent
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = equipment,
                OrderNo = order.OrderNo,
                MaterialCode = order.MaterialCode,
                MaterialName = order.MaterialName,
                ProcessNid = processNid,
                ProcessVersion = process?.ProcessVersion,
                CurrOperation = operation.OperationCode,
                OperationName = operation.OperationName,
                OrderType = order.OrderType,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        existing.OrderNo = order.OrderNo;
        existing.MaterialCode = order.MaterialCode;
        existing.MaterialName = order.MaterialName;
        existing.ProcessNid = processNid;
        existing.ProcessVersion = process?.ProcessVersion;
        existing.CurrOperation = operation.OperationCode;
        existing.OperationName = operation.OperationName;
        existing.OrderType = order.OrderType;
        db.Updateable(existing).ExecuteCommand();
    }

    private string? LinkProcessNid(string orderNo)
    {
        return db.Queryable<PomOrderLinkMaster>()
            .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0)
            .Take(1)
            .ToList()
            .FirstOrDefault()
            ?.ProcessNid;
    }

    private PrdWipCell? FindWip(string lotNo)
    {
        var code = lotNo.Trim();
        return db.Queryable<PrdWipCell>()
            .Where(item => item.DeleteFlag == 0 && item.LotNo == code)
            .Take(1)
            .ToList()
            .FirstOrDefault();
    }

    private static RouteStep? NextInboundOperation(IReadOnlyList<RouteStep> route, PrdWipCell? wip)
    {
        if (wip is null || string.IsNullOrWhiteSpace(wip.CurrOperation) || wip.OperationStatus == 0)
        {
            return route[0];
        }

        if (wip.OperationStatus != 2)
        {
            return null;
        }

        var index = route.ToList().FindIndex(item => string.Equals(item.OperationCode, wip.CurrOperation, StringComparison.OrdinalIgnoreCase));
        if (index < 0) return route[0];
        return index + 1 < route.Count ? route[index + 1] : null;
    }

    private static string? NextOperationCode(IReadOnlyList<RouteStep> route, string? current)
    {
        var index = route.ToList().FindIndex(item => string.Equals(item.OperationCode, current, StringComparison.OrdinalIgnoreCase));
        if (index < 0 || index + 1 >= route.Count) return null;
        return route[index + 1].OperationCode;
    }

    private static string RequireLot(string? lotNo)
    {
        return Clean(lotNo) ?? throw new AppException(400, "请输入电芯码");
    }

    private static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static WipCellDto Map(PrdWipCell item)
    {
        return new WipCellDto(
            item.Nid,
            item.LotNo,
            item.OrderNo,
            item.MaterialCode,
            item.MaterialName,
            item.ProcessNid,
            item.CurrOperation,
            item.PreOperation,
            item.NextOperation,
            item.OperationStatus,
            item.WipStatus,
            item.IsOk,
            item.EquipmentCode,
            item.InTime,
            item.OutTime,
            item.OpType,
            item.CreateTime,
            item.ModifyTime);
    }

    private sealed record RouteStep(string? LineNo, string OperationCode, string? OperationName);
}
