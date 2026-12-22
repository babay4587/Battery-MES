using BatteryMes.Api.Data;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Orders;

public sealed class PomOrderReportService(ISqlSugarClient db)
{
    public const string LocalSapNote = "MES本地报工，未走SAP";

    public OrderReportDto Report(string orderNo, OrderReportRequest request, string user)
    {
        var order = FindStartedOrder(orderNo);
        var operationCode = Require(request.OperationCode, "请选择工序");
        var operation = db.Queryable<PomOrderOperation>()
                .Where(item => item.OrderNo == order.OrderNo && item.DeleteFlag == 0 && item.OperationCode == operationCode)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "工单上没有这道工序");

        var quantityGood = request.QuantityGood ?? 0;
        var quantityScrap = request.QuantityScrap ?? 0;
        if (quantityGood < 0 || quantityScrap < 0)
        {
            throw new AppException(400, "报工数量不能为负数");
        }

        if (quantityGood + quantityScrap <= 0)
        {
            throw new AppException(400, "良品数量和报废数量至少填一项");
        }

        var planned = operation.OperationQuantity ?? (double)(order.Quantity ?? 0);
        var already = (operation.ConfirmedQtyGood ?? 0) + (operation.ConfirmedQtyScrap ?? 0);
        if (planned > 0 && already + quantityGood + quantityScrap > planned + 0.0001)
        {
            throw new AppException(400, $"报工数量超过工序计划数量 {planned}");
        }

        var now = DateTime.Now;
        var headNid = Guid.NewGuid().ToString();
        var detailNid = Guid.NewGuid().ToString();
        var reportNo = "RP" + now.ToString("yyyyMMddHHmmssfff");
        var remark = Clean(request.Text);
        var text = string.IsNullOrWhiteSpace(remark) ? LocalSapNote : $"{remark}；{LocalSapNote}";

        db.Ado.BeginTran();
        try
        {
            db.Insertable(new PomOrderConfirmHead
            {
                Nid = headNid,
                ReportNo = reportNo,
                Plant = order.Plant,
                OrderNo = order.OrderNo,
                DoStatus = 1,
                DoTime = now,
                DeleteFlag = 0,
                ArchiveFlag = 0,
                CreateBy = user,
                CreateTime = now,
                RetryNum = 0,
                ErpOrder = order.BaseOrderNo,
            }).ExecuteCommand();

            db.Insertable(new PomOrderConfirmDetail
            {
                Nid = detailNid,
                HeadNid = headNid,
                Plant = order.Plant,
                OrderNo = order.OrderNo,
                OperationLineNo = operation.OperationLineNo,
                OperationCode = operation.OperationCode,
                QuantityGood = quantityGood,
                QuantityScrap = quantityScrap,
                BasicUom = operation.BasicUom ?? order.BasicUom,
                SystemDate = now,
                PostDate = now.Date,
                Text = text,
                SchedulingTime = 0,
                SchedulingTimeUom = operation.SchedulingTimeUom ?? "MIN",
                DirectLabour = 0,
                DirectLabourUom = operation.DirectLabourUom ?? "MIN",
                IndirectLabour = 0,
                IndirectLabourUom = operation.IndirectLabourUom ?? "MIN",
                Depreciation = 0,
                DepreciationUom = operation.DepreciationUom ?? "MIN",
                FuelPower = 0,
                FuelPowerUom = operation.FuelPowerUom ?? "MIN",
                OtherExpenses = 0,
                OtherExpensesUom = operation.OtherExpensesUom ?? "MIN",
                ReturnCode = "MES",
                ReturnMsg = LocalSapNote,
                ConfirmNumber = null,
                ConfirmCounter = null,
                TransTime = null,
                RetryNum = 0,
                DoStatus = 1,
                DoTime = now,
                DeleteFlag = 0,
                ArchiveFlag = 0,
                CreateBy = user,
                CreateTime = now,
            }).ExecuteCommand();

            operation.ConfirmedQtyGood = (operation.ConfirmedQtyGood ?? 0) + quantityGood;
            operation.ConfirmedQtyScrap = (operation.ConfirmedQtyScrap ?? 0) + quantityScrap;
            operation.ModifyBy = user;
            operation.ModifyTime = now;
            db.Updateable(operation).ExecuteCommand();

            var link = db.Queryable<PomOrderOperationLink>()
                .Where(item => item.OrderNo == order.OrderNo && item.DeleteFlag == 0 && item.OperationCode == operationCode)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (link is not null)
            {
                link.ReportedQuantity += (decimal)(quantityGood + quantityScrap);
                link.OkQuantity += (decimal)quantityGood;
                link.ScrapQuantity += (decimal)quantityScrap;
                link.ModifyBy = user;
                link.ModifyTime = now;
                db.Updateable(link).ExecuteCommand();
            }

            var orderLink = db.Queryable<PomOrderLinkMaster>()
                .Where(item => item.OrderNo == order.OrderNo && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (orderLink is not null)
            {
                orderLink.OkQuantity += (decimal)quantityGood;
                orderLink.ScrapQuantity += (decimal)quantityScrap;
                orderLink.CompletedQuantity += (decimal)(quantityGood + quantityScrap);
                orderLink.ModifyBy = user;
                orderLink.ModifyTime = now;
                db.Updateable(orderLink).ExecuteCommand();
            }

            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }

        return Query(order.OrderNo, operationCode, 1, 1).Items.First();
    }

    public PageResult<OrderReportDto> Query(string? orderNo, string? operationCode, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PomOrderConfirmDetail>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(orderNo))
        {
            var code = orderNo.Trim();
            query = query.Where(item => item.OrderNo != null && item.OrderNo.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(operationCode))
        {
            var code = operationCode.Trim();
            query = query.Where(item => item.OperationCode != null && item.OperationCode.Contains(code));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.CreateTime, OrderByType.Desc).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<OrderReportDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public IReadOnlyList<OrderReportDto> ConfirmDetails(string orderNo, string? operationCode)
    {
        FindActiveOrder(orderNo);
        var query = db.Queryable<PomOrderConfirmDetail>()
            .Where(item => item.DeleteFlag == 0 && item.OrderNo == orderNo);
        if (!string.IsNullOrWhiteSpace(operationCode))
        {
            var code = operationCode.Trim();
            query = query.Where(item => item.OperationCode == code);
        }

        return query.OrderBy(item => item.CreateTime, OrderByType.Desc).ToList().Select(Map).ToList();
    }

    private PomOrderMaster FindStartedOrder(string orderNo)
    {
        var order = FindActiveOrder(orderNo);
        if (order.MesOrderStatus != 3)
        {
            throw new AppException(400, "只有已开工的手工工单可以报工");
        }

        return order;
    }

    private PomOrderMaster FindActiveOrder(string orderNo)
    {
        return db.Queryable<PomOrderMaster>()
                .Where(item => item.OrderNo == orderNo && item.DeleteFlag == 0 && item.Type == 1)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "手工工单不存在");
    }

    private OrderReportDto Map(PomOrderConfirmDetail detail)
    {
        var head = string.IsNullOrWhiteSpace(detail.HeadNid)
            ? null
            : db.Queryable<PomOrderConfirmHead>()
                .Where(item => item.Nid == detail.HeadNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault();
        var order = string.IsNullOrWhiteSpace(detail.OrderNo)
            ? null
            : db.Queryable<PomOrderMaster>()
                .Where(item => item.OrderNo == detail.OrderNo)
                .Take(1)
                .ToList()
                .FirstOrDefault();
        var operation = string.IsNullOrWhiteSpace(detail.OrderNo) || string.IsNullOrWhiteSpace(detail.OperationCode)
            ? null
            : db.Queryable<PomOrderOperation>()
                .Where(item => item.OrderNo == detail.OrderNo && item.OperationCode == detail.OperationCode && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault();

        return new OrderReportDto(
            detail.Nid,
            detail.HeadNid ?? "",
            head?.ReportNo,
            detail.OrderNo,
            order?.MaterialCode,
            order?.MaterialName,
            detail.OperationLineNo,
            detail.OperationCode,
            operation?.OperationName,
            detail.QuantityGood,
            detail.QuantityScrap,
            detail.BasicUom,
            detail.Text,
            detail.DoStatus,
            detail.ReturnCode,
            detail.ReturnMsg,
            detail.ConfirmNumber,
            detail.CreateTime,
            detail.CreateBy);
    }

    private static string Require(string? value, string message)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text)) throw new AppException(400, message);
        return text;
    }

    private static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
