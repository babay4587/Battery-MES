using System.Text.Json;
using BatteryMes.Api;
using SqlSugar;

namespace BatteryMes.Api.Equipment;

public sealed class OrderFeedbackService(ISqlSugarClient db, ILogger<OrderFeedbackService> logger)
{
    private const string MesOrderNo = "MO-JM";
    private const string JmOrderNo = "JM-TEST-01";
    private const string ProcessNid = "PROC-JM";
    private const string Operation = "OP20";

    public EmOrderSendResp OrderSend(EmOrderSendRep? param)
    {
        var resp = new EmOrderSendResp();
        var equipmentCode = "";
        try
        {
            foreach (var equip in param?.EquipmentInfo ?? [])
            {
                equipmentCode = equip.EquipmentCode ?? "";
                db.Updateable<EmDiPackOrderSend>()
                    .SetColumns(row => row.OperationStatus == 3)
                    .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equip.EquipmentCode && row.OperationId == equip.ReceiptNumber)
                    .ExecuteCommand();
                resp.EquipmentInfo.Add(new EmOrderSendRespEquipmentInfo
                {
                    EquipmentCode = equip.EquipmentCode,
                    ResultFlag = true,
                    Message = "",
                });
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "OrderSend 失败");
            resp.EquipmentInfo.Add(new EmOrderSendRespEquipmentInfo { ResultFlag = false, Message = ex.Message });
        }

        WriteLog("OrderSend", param, resp, equipmentCode, resp.EquipmentInfo.All(item => item.ResultFlag), "");
        return resp;
    }

    public EmOrderDelResp OrderDel(EmOrderDelRep? param)
    {
        var resp = new EmOrderDelResp();
        var successed = true;
        var errorMessage = "";
        var equipmentCode = "";
        try
        {
            foreach (var equip in param?.EquipmentInfo ?? [])
            {
                var equipmentInfo = new EmOrderDelRespEquipmentInfo
                {
                    EquipmentCode = equip.EquipmentCode,
                    ResultFlag = true,
                    Message = "",
                };
                equipmentCode = equip.EquipmentCode ?? "";
                if (string.IsNullOrEmpty(equip.EquipmentCode) || string.IsNullOrEmpty(equip.WipOrder))
                {
                    equipmentInfo.Message = equip.EquipmentCode + "返回的设备编码或工单号为空, 请检查";
                    equipmentInfo.ResultFlag = false;
                    successed = false;
                    errorMessage += equipmentInfo.Message;
                    resp.EquipmentInfo.Add(equipmentInfo);
                    break;
                }

                if (equip.ResultFlag)
                {
                    CloseExec(equip.EquipmentCode, equip.ReceiptNumber);
                    db.Updateable<EmDiPackOrderDelete>()
                        .SetColumns(row => row.OperationStatus == 3)
                        .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equip.EquipmentCode && row.OperationId == equip.ReceiptNumber)
                        .ExecuteCommand();
                }

                resp.EquipmentInfo.Add(equipmentInfo);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "OrderDel 失败");
            resp.EquipmentInfo.Add(new EmOrderDelRespEquipmentInfo { ResultFlag = false, Message = ex.Message });
            successed = false;
            errorMessage = ex.Message;
        }

        WriteLog("OrderDel", param, resp, equipmentCode, successed, errorMessage);
        return resp;
    }

    public JMOrderStatusChangeResp JmOrderStatusChange(JMOrderStatusChangeReq? req)
    {
        var resp = new JMOrderStatusChangeResp();
        JMOrderStatusChangeRespItem? respItem = null;
        try
        {
            foreach (var item in req?.EquipmentInfo ?? [])
            {
                respItem = new JMOrderStatusChangeRespItem { EquipmentCode = item.EquipmentCode };
                resp.EquipmentInfo.Add(respItem);
                var jm = db.Queryable<PomJmOrder>().Where(row => row.DeleteFlag == 0 && row.JmOrderNo == item.WipOrder).Take(1).ToList().FirstOrDefault();
                var mesOrderNo = jm?.OrderNo;
                var mesOrder = string.IsNullOrEmpty(mesOrderNo)
                    ? null
                    : db.Queryable<PomOrder>().Where(row => row.DeleteFlag == 0 && row.OrderNo == mesOrderNo).Take(1).ToList().FirstOrDefault();
                var link = string.IsNullOrEmpty(mesOrderNo)
                    ? null
                    : db.Queryable<PomOrderLink>().Where(row => row.DeleteFlag == 0 && row.OrderNo == mesOrderNo).Take(1).ToList().FirstOrDefault();
                if (string.IsNullOrEmpty(mesOrderNo) || mesOrder is null || link is null)
                {
                    respItem.Message = "MES工单不存在或其绑定的MES工单不存在";
                    respItem.ResultFlag = false;
                    continue;
                }

                var status = int.TryParse(item.OrderStatus, out var parsed) ? parsed : 0;
                db.Updateable<PomJmOrder>()
                    .SetColumns(row => row.Status == status)
                    .Where(row => row.DeleteFlag == 0 && row.JmOrderNo == item.WipOrder)
                    .ExecuteCommand();
                if (mesOrder.ActStartDate is null)
                {
                    var now = DateTime.Now;
                    db.Updateable<PomOrder>()
                        .SetColumns(row => row.ActStartDate == now)
                        .SetColumns(row => row.ModifyTime == now)
                        .Where(row => row.OrderNo == mesOrderNo && row.DeleteFlag == 0)
                        .ExecuteCommand();
                }

                respItem.Message = $"工单：{item.WipOrder} 状态{item.OrderStatus}更新成功!";
                respItem.ResultFlag = true;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "JmOrderStatusChange 失败");
            if (respItem is null)
            {
                respItem = new JMOrderStatusChangeRespItem();
                resp.EquipmentInfo.Add(respItem);
            }

            respItem.Message = ex.Message;
            respItem.ResultFlag = false;
        }

        WriteLog("JmOrderStatusChange", req, resp, respItem?.EquipmentCode, resp.EquipmentInfo.Any(item => item.ResultFlag), respItem?.Message);
        return resp;
    }

    public JMOrderStartWorkingResp JmOrderStartWorking(JMOrderStartWorkingReq? req)
    {
        var resp = new JMOrderStartWorkingResp();
        JMOrderStartWorkingRespItem? respItem = null;
        try
        {
            foreach (var item in req?.EquipmentInfo ?? [])
            {
                respItem = new JMOrderStartWorkingRespItem { EquipmentCode = item.EquipmentCode };
                resp.EquipmentInfo.Add(respItem);
                var jm = db.Queryable<PomJmOrder>().Where(row => row.DeleteFlag == 0 && row.JmOrderNo == item.WipOrder).Take(1).ToList().FirstOrDefault();
                var mesOrderNo = jm?.OrderNo;
                var mesOrder = string.IsNullOrEmpty(mesOrderNo)
                    ? null
                    : db.Queryable<PomOrder>().Where(row => row.DeleteFlag == 0 && row.OrderNo == mesOrderNo).Take(1).ToList().FirstOrDefault();
                var link = string.IsNullOrEmpty(mesOrderNo)
                    ? null
                    : db.Queryable<PomOrderLink>().Where(row => row.DeleteFlag == 0 && row.OrderNo == mesOrderNo).Take(1).ToList().FirstOrDefault();
                if (string.IsNullOrEmpty(mesOrderNo) || mesOrder is null || link is null)
                {
                    respItem.Message = $"设备：{item.EquipmentCode}MES工单不存在或其绑定的工单：{item.WipOrder}不存在！";
                    respItem.ResultFlag = false;
                    continue;
                }

                var devices = db.Queryable<VEamDev>()
                    .Where(row => row.DeleteFlag == 0 && row.DevCode == item.EquipmentCode)
                    .ToList();
                var operations = db.Queryable<PdmProcessOperation>()
                    .Where(row => row.DeleteFlag == 0 && row.ProcessNid == link.ProcessNid)
                    .ToList();
                var matched = devices
                    .Where(dev => operations.Any(op => op.OperationCode == dev.Operation))
                    .Select(dev => new { DevCode = dev.DevCode, OperationCode = dev.Operation })
                    .ToList();
                if (!matched.Any(row => row.DevCode == item.EquipmentCode))
                {
                    respItem.Message = $"{item.EquipmentCode}设备未配置当前工单对应的工艺工序";
                    respItem.ResultFlag = false;
                    continue;
                }

                var now = DateTime.Now;
                foreach (var device in matched)
                {
                    var content = db.Queryable<PrdResourceContent>()
                        .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == device.DevCode)
                        .Take(1)
                        .ToList()
                        .FirstOrDefault();
                    if (content is null)
                    {
                        db.Insertable(new PrdResourceContent
                        {
                            Nid = Guid.NewGuid().ToString(),
                            EquipmentCode = device.DevCode,
                            OrderNo = mesOrderNo,
                            CurrOperation = device.OperationCode,
                            OrderType = mesOrder.OrderType,
                            ProcessNid = link.ProcessNid,
                            DeleteFlag = 0,
                        }).ExecuteCommand();
                    }
                    else
                    {
                        db.Updateable<PrdResourceContent>()
                            .SetColumns(row => row.OrderNo == mesOrderNo)
                            .SetColumns(row => row.CurrOperation == device.OperationCode)
                            .SetColumns(row => row.OrderType == mesOrder.OrderType)
                            .SetColumns(row => row.ProcessNid == link.ProcessNid)
                            .Where(row => row.Nid == content.Nid)
                            .ExecuteCommand();
                    }
                }

                respItem.ResultFlag = true;
                respItem.WipOrder = mesOrder.OrderNo;
                respItem.Message = $"设备:【{item.EquipmentCode}】工单:【{mesOrder.OrderNo}】开工成功！";
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "JmOrderStartWorking 失败");
            if (respItem is null)
            {
                respItem = new JMOrderStartWorkingRespItem();
                resp.EquipmentInfo.Add(respItem);
            }

            respItem.ResultFlag = false;
            respItem.Message = ex.Message;
        }

        WriteLog("JmOrderStartWorking", req, resp, resp.EquipmentInfo.FirstOrDefault()?.EquipmentCode, resp.EquipmentInfo.All(item => item.ResultFlag), respItem?.Message);
        return resp;
    }

    public object SeedOrder(string? equipmentCode, string? receiptNumber, string? workOrderNo, string? jmOrderNo)
    {
        var code = RequireCode(equipmentCode);
        var receipt = string.IsNullOrWhiteSpace(receiptNumber) ? "ORD-RCP-01" : receiptNumber.Trim();
        var workOrder = string.IsNullOrWhiteSpace(workOrderNo) ? MesOrderNo : workOrderNo.Trim();
        var jm = string.IsNullOrWhiteSpace(jmOrderNo) ? JmOrderNo : jmOrderNo.Trim();
        EnsureDev(code);
        EnsureOrder(workOrder, jm);
        SeedSend(code, receipt, workOrder);
        SeedDelete(code, receipt + "-DEL", workOrder);
        return new { message = "已放锦明工单、MES 工单、工艺工序，以及待反馈的工单下发和工单删除。工单回执和锦明同步都可以接着发。" };
    }

    public object? TrySnapshot(string? equipmentCode, string? topic)
    {
        var code = equipmentCode?.Trim() ?? "";
        return topic switch
        {
            "order-send" => new { queue = db.Queryable<EmDiPackOrderSend>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.OperationStatus).Take(8).ToList() },
            "order-del" => new
            {
                queue = db.Queryable<EmDiPackOrderDelete>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.OperationStatus).Take(8).ToList(),
                exec = db.Queryable<EmDiExecParam>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.OperationStatus).Take(8).ToList(),
            },
            "jm-order-status" => new
            {
                jm = db.Queryable<PomJmOrder>().Where(row => row.DeleteFlag == 0).Take(8).ToList(),
                order = db.Queryable<PomOrder>().Where(row => row.OrderNo == MesOrderNo).Take(1).ToList(),
            },
            "jm-order-start" => new
            {
                content = db.Queryable<PrdResourceContent>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).Take(4).ToList(),
                jm = db.Queryable<PomJmOrder>().Where(row => row.DeleteFlag == 0).Take(4).ToList(),
            },
            _ => null,
        };
    }

    private void CloseExec(string? equipmentCode, string? receiptNumber)
    {
        var now = DateTime.Now;
        db.Updateable<EmDiExecParam>()
            .SetColumns(row => row.OperationStatus == 3)
            .SetColumns(row => row.OperationTime == now)
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equipmentCode && row.OperationId == receiptNumber && row.OperationStatus == 1)
            .ExecuteCommand();
    }

    private void EnsureDev(string code)
    {
        var existing = db.Queryable<EamDev>().Where(row => row.DeleteFlag == 0 && row.DevCode == code).Take(1).ToList().FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new EamDev
            {
                Nid = Guid.NewGuid().ToString(),
                DevCode = code,
                DevStatus = "StandBy",
                Operation = Operation,
                Line = "LINE1",
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<EamDev>()
            .SetColumns(row => row.Operation == Operation)
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureOrder(string mesOrder, string jmOrder)
    {
        if (!db.Queryable<PomOrder>().Any(row => row.OrderNo == mesOrder))
        {
            db.Insertable(new PomOrder
            {
                OrderNo = mesOrder,
                MaterialCode = "MAT-JM",
                MaterialName = "试验模组",
                OrderType = "0",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        if (!db.Queryable<PomOrderLink>().Any(row => row.DeleteFlag == 0 && row.OrderNo == mesOrder && row.ProcessNid == ProcessNid))
        {
            db.Insertable(new PomOrderLink
            {
                Nid = Guid.NewGuid().ToString(),
                OrderNo = mesOrder,
                ProcessNid = ProcessNid,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        if (!db.Queryable<PdmProcessOperation>().Any(row => row.DeleteFlag == 0 && row.ProcessNid == ProcessNid && row.OperationCode == Operation))
        {
            db.Insertable(new PdmProcessOperation
            {
                Nid = Guid.NewGuid().ToString(),
                ProcessNid = ProcessNid,
                OperationCode = Operation,
                OperationSequence = 20,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        var jm = db.Queryable<PomJmOrder>().Where(row => row.DeleteFlag == 0 && row.JmOrderNo == jmOrder).Take(1).ToList().FirstOrDefault();
        if (jm is null)
        {
            db.Insertable(new PomJmOrder
            {
                Nid = Guid.NewGuid().ToString(),
                JmOrderNo = jmOrder,
                OrderNo = mesOrder,
                Status = 1,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<PomJmOrder>()
                .SetColumns(row => row.OrderNo == mesOrder)
                .SetColumns(row => row.Status == 1)
                .Where(row => row.Nid == jm.Nid)
                .ExecuteCommand();
        }
    }

    private void SeedSend(string code, string receipt, string workOrder)
    {
        var queue = db.Queryable<EmDiPackOrderSend>().Where(row => row.DeleteFlag == 0 && row.EquipmentCode == code && row.OperationId == receipt).Take(1).ToList().FirstOrDefault();
        if (queue is null)
        {
            db.Insertable(new EmDiPackOrderSend
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OperationId = receipt,
                OperationStatus = 2,
                OrderNo = workOrder,
                WorkOrderNo = workOrder,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<EmDiPackOrderSend>()
                .SetColumns(row => row.OperationStatus == 2)
                .SetColumns(row => row.WorkOrderNo == workOrder)
                .Where(row => row.Nid == queue.Nid)
                .ExecuteCommand();
        }
    }

    private void SeedDelete(string code, string receipt, string workOrder)
    {
        var queue = db.Queryable<EmDiPackOrderDelete>().Where(row => row.DeleteFlag == 0 && row.EquipmentCode == code && row.OperationId == receipt).Take(1).ToList().FirstOrDefault();
        if (queue is null)
        {
            db.Insertable(new EmDiPackOrderDelete
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OperationId = receipt,
                OperationStatus = 2,
                WorkOrderNo = workOrder,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<EmDiPackOrderDelete>()
                .SetColumns(row => row.OperationStatus == 2)
                .SetColumns(row => row.WorkOrderNo == workOrder)
                .Where(row => row.Nid == queue.Nid)
                .ExecuteCommand();
        }

        var exec = db.Queryable<EmDiExecParam>().Where(row => row.DeleteFlag == 0 && row.EquipmentCode == code && row.OperationId == receipt).Take(1).ToList().FirstOrDefault();
        if (exec is null)
        {
            db.Insertable(new EmDiExecParam
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OperationId = receipt,
                OperationStatus = 1,
                FlagType = "DEL_ORDER",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<EmDiExecParam>()
                .SetColumns(row => row.OperationStatus == 1)
                .Where(row => row.Nid == exec.Nid)
                .ExecuteCommand();
        }
    }

    private static string RequireCode(string? equipmentCode)
    {
        var code = equipmentCode?.Trim() ?? "";
        if (code.Length == 0)
        {
            throw new AppException(400, "请填写设备号");
        }

        return code;
    }

    private void WriteLog(string messageType, object? request, object response, string? equipmentCode, bool success, string? error)
    {
        try
        {
            var now = DateTime.Now;
            db.Insertable(new MessageInMesEc
            {
                Nid = Guid.NewGuid().ToString(),
                MessageId = "",
                MessageType = messageType,
                Content = JsonSerializer.Serialize(request, HeartbeatJson.Options),
                ReturnContent = JsonSerializer.Serialize(response, HeartbeatJson.Options),
                ReceiveTime = now,
                DoTime = now,
                RetryNum = 0,
                System = equipmentCode,
                DoStatus = success ? 1 : -1,
                ErrorMessage = error ?? "",
            }).ExecuteCommand();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{MessageType} 日志写入失败", messageType);
        }
    }
}
