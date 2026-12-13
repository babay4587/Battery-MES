using System.Text.Json;
using BatteryMes.Api;
using SqlSugar;

namespace BatteryMes.Api.Equipment;

public sealed class ProcessQueryService(ISqlSugarClient db, ILogger<ProcessQueryService> logger)
{
    private const string OrderNo = "MO-PROC";
    private const string MaterialCode = "MAT-PROC";
    private const string MaterialName = "试验浆料";
    private const string ProcessNid = "PROC-QUERY";
    private const string ProcessOpNid = "PROC-OP-20";
    private const string Operation = "OP20";
    private const string OperationName = "匀浆";
    private const string RecipeNid = "RECIPE-01";
    private const string RecipeCode = "RCP-01";
    private const string LotA = "LOT-A-01";
    private const string LotB = "LOT-B-01";
    private const string Category = "CAT-PROC";
    private const string RepairSerial = "CELL-REPAIR-01";
    private static readonly string[] RepairCodes = ["PCHARGE2005", "PCHARGE2006", "PCHARGE2007", "PCHARGE2008"];

    public RecipeInfoDownLoadReq RecipeGet(ParameterReq? param)
    {
        var result = new RecipeInfoDownLoadReq();
        var equipmentCode = "";
        var errorMessage = "";
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0)
            {
                return result;
            }

            foreach (var item in param.EquipmentInfo)
            {
                equipmentCode = item.EquipmentCode ?? "";
                CloseExec(item.EquipmentCode, item.ReceiptNumber, "GET_RECIPE_FLAG");
            }

            foreach (var item in param.EquipmentInfo)
            {
                result.EquipmentInfo.Add(BuildRecipe(item.EquipmentCode));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RecipeGet 失败");
            result.EquipmentInfo.Add(new RecipeEquipmentInfoItem { ResultFlag = false, Message = ex.Message });
            errorMessage = ex.Message;
        }

        WriteLog("GET_RECIPE_FLAG", param, result, equipmentCode, string.IsNullOrEmpty(errorMessage) && result.EquipmentInfo.All(item => item.ResultFlag), errorMessage);
        return result;
    }

    public A017ParamResp EqptGetPara(ParameterReq? param)
    {
        var result = new A017ParamResp();
        var equipmentCode = "";
        var errorMessage = "";
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0)
            {
                return result;
            }

            foreach (var item in param.EquipmentInfo)
            {
                equipmentCode = item.EquipmentCode ?? "";
                CloseExec(item.EquipmentCode, item.ReceiptNumber, "GET_PARA_FLAG");
            }

            foreach (var item in param.EquipmentInfo)
            {
                result.EquipmentInfo.Add(GetParamInfo(item.EquipmentCode, item.Container, item.ChannelCode));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "EqptGetPara 失败");
            result.EquipmentInfo.Add(new A017EquipmentInfoItem { ResultFlag = false, Message = ex.Message });
            errorMessage = ex.Message;
        }

        WriteLog("GET_PARA_FLAG", param, result, equipmentCode, string.IsNullOrEmpty(errorMessage) && result.EquipmentInfo.All(item => item.ResultFlag), errorMessage);
        return result;
    }

    public BatchCreateReq EqptGetBatch(ParameterReq? param)
    {
        var result = new BatchCreateReq();
        var equipmentCode = "";
        var errorMessage = "";
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0)
            {
                return result;
            }

            foreach (var item in param.EquipmentInfo)
            {
                equipmentCode = item.EquipmentCode ?? "";
                CloseExec(item.EquipmentCode, item.ReceiptNumber, "GET_BATCH_FLAG");
            }

            foreach (var item in param.EquipmentInfo)
            {
                result.EquipmentInfo.Add(GetParamBatchInfo(item.EquipmentCode));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "EqptGetBatch 失败");
            result.EquipmentInfo.Add(new BCReqEquipmentInfoItem { ResultFlag = false, Message = ex.Message });
            errorMessage = ex.Message;
        }

        WriteLog("GET_BATCH_FLAG", param, result, equipmentCode, string.IsNullOrEmpty(errorMessage) && result.EquipmentInfo.All(item => item.ResultFlag), errorMessage);
        return result;
    }

    public EmBatchDeleteResp BatchDelete(EmBatchDeleteReq? param)
    {
        var resp = new EmBatchDeleteResp();
        var successed = true;
        var errorMessage = "";
        var equipmentCode = "";
        try
        {
            foreach (var equip in param?.EquipmentInfo ?? [])
            {
                var equipmentInfo = new BatchDeleteRespEquipmentInfo
                {
                    EquipmentCode = equip.EquipmentCode,
                    ResultFlag = true,
                    Message = "",
                };
                equipmentCode = equip.EquipmentCode ?? "";
                if (string.IsNullOrEmpty(equip.EquipmentCode) || string.IsNullOrEmpty(equip.CreateBatchNo))
                {
                    equipmentInfo.Message = equip.EquipmentCode + "返回的设备编码或批次编码为空, 请检查";
                    equipmentInfo.ResultFlag = false;
                    successed = false;
                    errorMessage += equipmentInfo.Message;
                }

                if (equip.ISDeleted)
                {
                    CloseExec(equip.EquipmentCode, equip.ReceiptNumber, "");
                    db.Updateable<EmDiBatchDelete>()
                        .SetColumns(row => row.OperationStatus == 3)
                        .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equip.EquipmentCode && row.OperationId == equip.ReceiptNumber)
                        .ExecuteCommand();
                }

                resp.EquipmentInfo.Add(equipmentInfo);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "BatchDelete 失败");
            resp.EquipmentInfo.Add(new BatchDeleteRespEquipmentInfo { ResultFlag = false, Message = ex.Message });
            successed = false;
            errorMessage = ex.Message;
        }

        WriteLog("BatchDelete", param, resp, equipmentCode, successed, errorMessage);
        return resp;
    }

    public EqptGetRepairParaResp EqptGetRepairPara(EqptGetRepairParaReq? param)
    {
        var result = new EqptGetRepairParaResp();
        var equipmentInfo = new EqptGetRepairParaRespEquipmentInfo();
        result.EquipmentInfo.Add(equipmentInfo);
        var equipmentCode = "";
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0 || param.EquipmentInfo[0].SerialNos is null)
            {
                equipmentInfo.ResultFlag = false;
                equipmentInfo.Message = "数据错误，请确认！";
            }
            else
            {
                equipmentCode = param.EquipmentInfo[0].EquipmentCode ?? "";
                equipmentInfo.EquipmentCode = equipmentCode;
                equipmentInfo.ResultFlag = true;
                equipmentInfo.Message = "";
                var serialNos = param.EquipmentInfo[0].SerialNos!.Select(row => row.SerialNo).Where(row => !string.IsNullOrEmpty(row)).Select(row => row!).ToList();
                var repairCodes = RepairCodes.ToList();
                var since = DateTime.Now.AddDays(-15);
                var paramData = db.Queryable<PrdParaCell>()
                    .Where(row => serialNos.Contains(row.LotNo!) && row.DeleteFlag == 0 && row.OperationCode == "PCHARGE" && repairCodes.Contains(row.ParamCode!) && row.CreateTime > since)
                    .OrderBy(row => row.LotNo)
                    .ToList();
                var grouped = new Dictionary<string, EqptGetRepairParaRespSerialNo>(StringComparer.Ordinal);
                foreach (var item in paramData)
                {
                    var lot = item.LotNo ?? "";
                    if (!grouped.TryGetValue(lot, out var serial))
                    {
                        serial = new EqptGetRepairParaRespSerialNo { SerialNo = lot };
                        grouped[lot] = serial;
                        equipmentInfo.SerialNos.Add(serial);
                    }

                    serial.Parameters.Add(new EqptGetRepairParaRespParameter
                    {
                        LowerControlLit = item.LowerControlLimit ?? "",
                        LowerValueLit = item.LowerValue ?? "",
                        ParameterDescription = item.ParamName,
                        ParamterCode = item.ParamCode,
                        TargetValue = item.TargetValue,
                        UpperControlLit = item.UpperControlLimit ?? "",
                        UpperValueLit = item.UpperValue ?? "",
                        Value = item.CollectValue,
                    });
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "EqptGetRepairPara 失败");
            equipmentInfo.ResultFlag = false;
            equipmentInfo.Message = ex.Message;
        }

        WriteLog("EqptGetRepairPara", param, result, equipmentCode, equipmentInfo.ResultFlag, equipmentInfo.Message);
        return result;
    }

    public object SeedProcessQuery(string? equipmentCode, string? container, string? serialNo, string? receiptNumber, string? createBatchNo)
    {
        var code = RequireCode(equipmentCode);
        var tray = string.IsNullOrWhiteSpace(container) ? "TRAY-PROC-01" : container.Trim();
        var lot = string.IsNullOrWhiteSpace(serialNo) ? RepairSerial : serialNo.Trim();
        var receipt = string.IsNullOrWhiteSpace(receiptNumber) ? "RCP-DEL-01" : receiptNumber.Trim();
        var batch = string.IsNullOrWhiteSpace(createBatchNo) ? LotA : createBatchNo.Trim();
        EnsureDev(code);
        EnsureOrder();
        EnsureProcess();
        UpsertContent(code);
        EnsureLots();
        EnsureRecipe();
        EnsureParams();
        EnsureContainer(tray, lot);
        EnsureRepair(lot, code);
        SeedBatchDelete(code, receipt, batch);
        return new { message = "已放工艺在制、配方、参数、批次、托盘、返工参数和一条待反馈删批。配方、参数、批次、返工参数、删批都可以接着发。" };
    }

    public object? TrySnapshot(string? equipmentCode, string? topic)
    {
        var code = equipmentCode?.Trim() ?? "";
        return topic switch
        {
            "recipe-get" => new
            {
                content = FindContent(code),
                steps = db.Queryable<PdmRecipeStep>().Where(row => row.RecipeNid == RecipeNid && row.DeleteFlag == 0).OrderBy(row => row.StepSequence).ToList(),
            },
            "eqpt-get-para" or "eqpt-get-batch" => new
            {
                content = FindContent(code),
                parameters = db.Queryable<PdmProcessOperationParam>().Where(row => row.ProcessOpNid == ProcessOpNid && row.DeleteFlag == 0).ToList(),
            },
            "batch-delete" => new
            {
                queue = db.Queryable<EmDiBatchDelete>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.OperationStatus).Take(8).ToList(),
                exec = db.Queryable<EmDiExecParam>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.OperationStatus).Take(8).ToList(),
            },
            "eqpt-get-repair" => new
            {
                paras = db.Queryable<PrdParaCell>().Where(row => row.DeleteFlag == 0 && row.OperationCode == "PCHARGE").OrderByDescending(row => row.CreateTime).Take(12).ToList(),
            },
            _ => null,
        };
    }

    private RecipeEquipmentInfoItem BuildRecipe(string? devCode)
    {
        var item = new RecipeEquipmentInfoItem { ResultFlag = true };
        var resource = FindContent(devCode);
        if (resource is null)
        {
            item.ResultFlag = false;
            item.Message = $"未找到设备当前加工信息：设备编号: {devCode}";
            return item;
        }

        if (resource.RecipeCode is null)
        {
            item.ResultFlag = false;
            item.Message = "未找到配方或配方未激活";
            return item;
        }

        if (resource.RevisionStatus != 1)
        {
            item.ResultFlag = false;
            item.Message = "未找到工艺路径或工艺路径不是发布状态";
            return item;
        }

        item.EquipmentCode = devCode;
        item.WipOrder = resource.OrderNo;
        item.WipOrderType = resource.OrderType;
        item.Customer = resource.CustomerName;
        item.ProductNo = resource.MaterialCode;
        item.ProductDesc = resource.MaterialName;
        item.ProcessID = resource.ProcessNid;
        item.Version = resource.ProcessVersion;
        item.OperationCode = resource.CurrOperation;
        item.OprSequenceDesc = resource.OperationName;
        item.RecipeNo = resource.RecipeCode;
        FillLots(item, resource);
        var steps = db.Queryable<VPdmRecipeStep>()
            .Where(row => row.RecipeNid == resource.RecipeNid)
            .OrderBy(row => row.StepSequence)
            .ToList();
        foreach (var step in steps.Select(row => new { StepID = row.StepSequence, StepType = row.StepClass }).Distinct())
        {
            var materials = steps.Where(row => row.StepType == 0 && row.StepSequence == step.StepID).ToList();
            var parameters = steps.Where(row => row.StepType == 1 && row.StepSequence == step.StepID).ToList();
            item.StepInfo.Add(new RecipeStepInfoItem
            {
                StepID = step.StepID.ToString(),
                StepType = step.StepType,
                InputMaterialInfo = materials.Select(row => new RecipeInputMaterialInfoItem
                {
                    StepID = row.StepSequence.ToString(),
                    ProductNo = row.MaterialCode,
                    ProductDesc = row.MaterialName,
                    Quantity = row.Quantity,
                    UomCode = row.BasicUom,
                    FeedingPortNo = row.FeedingPortNo,
                }).ToList(),
                ParameterInfo = parameters.Select(row => new RecipeParameterInfoItem
                {
                    StepID = row.StepSequence.ToString(),
                    ParameterCode = row.ParamCode,
                    TargetValue = row.TargetValue,
                    UOMCode = row.BasicUom,
                    UpperValueLit = row.UpperValue,
                    LowerValueLit = row.LowerValue,
                    UpperControlLit = row.UpperControlLimit,
                    LowerControlLit = row.LowerControlLimit,
                    Description = row.ParamName,
                    UploadFlag = row.IsUpload == 1,
                }).ToList(),
            });
        }

        return item;
    }

    private A017EquipmentInfoItem GetParamInfo(string? devCode, string? container, string? channelCode)
    {
        var item = new A017EquipmentInfoItem
        {
            EquipmentCode = devCode,
            ChannelCode = channelCode,
            ResultFlag = true,
        };
        var dev = FindDev(devCode);
        if (dev is null)
        {
            item.ResultFlag = false;
            item.Message = $"设备编号{devCode}，未在MES设备主数据内！";
            return item;
        }

        item.OperationCode = dev.Operation;
        var processOpNid = "";
        PrdContainerWip? bound = null;
        if (string.IsNullOrEmpty(container))
        {
            var resource = FindContent(devCode);
            if (resource is null)
            {
                item.ResultFlag = false;
                item.Message = $"未查询到设备的在制工单,请先开工，设备编号{devCode}";
                return item;
            }

            item.WipOrder = resource.OrderNo;
            item.WipOrderType = resource.OrderType;
            item.Customer = resource.CustomerName;
            item.ProductNo = resource.MaterialCode;
            item.ProductDesc = resource.MaterialName;
            item.ProcessID = resource.ProcessNid;
            item.Version = resource.ProcessVersion;
            item.OprSequenceDesc = resource.OperationName;
            processOpNid = resource.ProcessOpNid ?? "";
        }
        else
        {
            var since = DateTime.Now.AddDays(-90);
            bound = db.Queryable<PrdContainerWip>()
                .Where(row => row.DeleteFlag == 0 && row.ContainerCode == container && row.Type == 1 && row.RealFlag == 1 && row.CreateTime >= since)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (bound is null)
            {
                item.ResultFlag = false;
                item.Message = $"未查询到真电芯的组盘信息:容器号 {container}";
                return item;
            }

            item.WipOrder = bound.OrderNo;
            var order = db.Queryable<PomOrder>().Where(row => row.DeleteFlag == 0 && row.OrderNo == item.WipOrder).Take(1).ToList().FirstOrDefault();
            var link = db.Queryable<PomOrderLink>().Where(row => row.DeleteFlag == 0 && row.OrderNo == item.WipOrder).Take(1).ToList().FirstOrDefault();
            if (order is null || link is null)
            {
                item.ResultFlag = false;
                item.Message = $"未查询到订单及工艺:订单号 {item.WipOrder}";
                return item;
            }

            item.WipOrderType = order.OrderType;
            item.Customer = order.CustomerName;
            item.ProductNo = order.MaterialCode;
            item.ProductDesc = order.MaterialName;
            var process = db.Queryable<PdmProcess>()
                .Where(row => row.RevisionStatus == 1 && row.DeleteFlag == 0 && row.MaterialCode == item.ProductNo && row.ProcessNid == link.ProcessNid)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (process is null)
            {
                item.ResultFlag = false;
                item.Message = $"未查询到有效的工艺路径:物料编码 {item.ProductNo}";
                return item;
            }

            item.ProcessID = process.ProcessNid;
            item.Version = process.ProcessVersion;
            var processOp = db.Queryable<PdmProcessOperation>()
                .Where(row => row.ProcessNid == item.ProcessID && row.OperationCode == item.OperationCode && row.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (processOp is null)
            {
                item.ResultFlag = false;
                item.Message = $"未查询到工艺工序信息:工序 {item.OperationCode}";
                return item;
            }

            processOpNid = processOp.ProcessOpNid ?? processOp.Nid;
            item.OprSequenceDesc = processOp.OperationName;
        }

        var propData = db.Queryable<PdmProcessOperationParam>()
            .Where(row => row.ProcessOpNid == processOpNid && row.IsDownload == 1 && row.DeleteFlag == 0)
            .ToList();
        var category = (dev.DevCategoryId ?? "").Trim();
        var matched = propData.Where(row => (row.DevCategory ?? "").Trim() == category).ToList();
        if (matched.Count > 0)
        {
            propData = matched;
        }

        PrdWipCell? cell = null;
        foreach (var row in propData)
        {
            var param = new A017ParameterInfoItem
            {
                ParameterCode = row.ParamCode,
                TargetValue = row.TargetValue,
                UOMCode = row.ValueUnit,
                UpperValueLit = row.UpperValue,
                LowerValueLit = row.LowerValue,
                UpperControlLit = row.UpperControlLimit,
                LowerControlLit = row.LowerControlLimit,
                Description = row.ParamName,
                UploadFlag = row.IsUpload == 1,
                IsDownLoad = row.IsDownload == 1 ? "是" : "否",
            };
            if (param.ParameterCode is "GRADING3003" or "ADJUOCV3003" or "PCHARGE2001" or "DCIRTES2005")
            {
                if (cell is null && bound is not null)
                {
                    cell = db.Queryable<PrdWipCell>().Where(itemRow => itemRow.LotNo == bound.LotNo).Take(1).ToList().FirstOrDefault();
                }

                if (cell is { IsRework: 1 } && bound is not null)
                {
                    if (param.ParameterCode == "GRADING3003" && !string.IsNullOrEmpty(bound.FrRcp) && bound.FrRcp != "/")
                    {
                        param.TargetValue = bound.FrRcp;
                    }
                    else if (param.ParameterCode == "ADJUOCV3003" && !string.IsNullOrEmpty(bound.ThRcp) && bound.ThRcp != "/")
                    {
                        param.TargetValue = bound.ThRcp;
                    }
                    else if (param.ParameterCode == "PCHARGE2001" && !string.IsNullOrEmpty(bound.HcRcp) && bound.HcRcp != "/")
                    {
                        param.TargetValue = bound.HcRcp;
                    }
                    else if (param.ParameterCode == "DCIRTES2005" && !string.IsNullOrEmpty(bound.DcirRcp) && bound.DcirRcp != "/")
                    {
                        param.TargetValue = bound.DcirRcp;
                    }
                }
            }

            item.ParameterInfo.Add(param);
        }

        return item;
    }

    private BCReqEquipmentInfoItem GetParamBatchInfo(string? devCode)
    {
        var item = new BCReqEquipmentInfoItem { ResultFlag = true };
        var resource = FindContent(devCode);
        if (resource is null)
        {
            item.ResultFlag = false;
            item.Message = $"未查询到设备当前加工信息：设备编号: {devCode}";
            return item;
        }

        if (string.IsNullOrEmpty(resource.LotNo1))
        {
            item.ResultFlag = false;
            item.Message = $"设备当前加工批次为空：设备编号: {devCode}";
            return item;
        }

        item.EquipmentCode = devCode;
        item.WipOrder = resource.OrderNo;
        item.WipOrderType = resource.OrderType;
        item.Customer = resource.CustomerName;
        item.ProductNo = resource.MaterialCode;
        item.ProductDesc = resource.MaterialName;
        item.ProcessID = resource.ProcessNid;
        item.Version = resource.ProcessVersion;
        item.OperationCode = resource.CurrOperation;
        item.OprSequenceDesc = resource.OperationName;
        item.CreateBatchNoA = resource.LotNo1;
        item.CreateBatchNoB = resource.LotNo2;
        var propData = db.Queryable<PdmProcessOperationParam>()
            .Where(row => row.ProcessOpNid == resource.ProcessOpNid && row.IsDownload == 1 && row.DeleteFlag == 0)
            .ToList();
        if (propData.Count == 0)
        {
            item.ResultFlag = false;
            item.Message = "未查询到工艺参数";
            return item;
        }

        var category = FindDev(devCode)?.DevCategoryId;
        var matched = propData.Where(row => row.DevCategory == category).ToList();
        if (matched.Count > 0)
        {
            propData = matched;
        }

        item.ParameterInfo = propData.Select(row => new BCReqParameterInfoItem
        {
            ParameterCode = row.ParamCode,
            TargetValue = row.TargetValue,
            UOMCode = row.ValueUnit,
            UpperValueLit = row.UpperValue,
            LowerValueLit = row.LowerValue,
            UpperControlLit = row.UpperControlLimit,
            LowerControlLit = row.LowerControlLimit,
            Description = row.ParamName,
            UploadFlag = row.IsUpload == 1,
        }).ToList();
        return item;
    }

    private void FillLots(RecipeEquipmentInfoItem item, VPrdResourceContent resource)
    {
        if (string.IsNullOrEmpty(resource.LotNo1) && !string.IsNullOrEmpty(resource.LotNo2))
        {
            item.CreateBatchNoA = resource.LotNo2;
            item.CreateBatchNoB = resource.LotNo1;
            return;
        }

        if (!string.IsNullOrEmpty(resource.LotNo1) && string.IsNullOrEmpty(resource.LotNo2))
        {
            item.CreateBatchNoA = resource.LotNo1;
            item.CreateBatchNoB = resource.LotNo2;
            return;
        }

        if (string.IsNullOrEmpty(resource.LotNo1) || string.IsNullOrEmpty(resource.LotNo2))
        {
            return;
        }

        var lots = new[] { resource.LotNo1, resource.LotNo2 };
        var created = db.Queryable<PrdNewLotNo>()
            .Where(row => row.DeleteFlag == 0 && lots.Contains(row.LotNo))
            .OrderBy(row => row.CreateTime)
            .ToList();
        if (created.Count == 2)
        {
            item.CreateBatchNoA = created[1].LotNo;
            item.CreateBatchNoB = created[0].LotNo;
        }
    }

    private void CloseExec(string? equipmentCode, string? receiptNumber, string flagType)
    {
        var byReceipt = !string.IsNullOrEmpty(receiptNumber) && !receiptNumber.ToUpperInvariant().Contains("BBBBBBBB");
        var query = db.Queryable<EmDiExecParam>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equipmentCode && row.OperationStatus == 1);
        query = byReceipt
            ? query.Where(row => row.OperationId == receiptNumber)
            : query.Where(row => row.FlagType == flagType);
        var rows = query.ToList();
        var now = DateTime.Now;
        foreach (var row in rows)
        {
            db.Updateable<EmDiExecParam>()
                .SetColumns(item => item.OperationStatus == 3)
                .SetColumns(item => item.OperationTime == now)
                .Where(item => item.Nid == row.Nid)
                .ExecuteCommand();
        }
    }

    private VPrdResourceContent? FindContent(string? equipmentCode)
    {
        return db.Queryable<VPrdResourceContent>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equipmentCode)
            .Take(1)
            .ToList()
            .FirstOrDefault();
    }

    private EamDev? FindDev(string? equipmentCode)
    {
        return db.Queryable<EamDev>()
            .Where(row => row.DeleteFlag == 0 && row.DevCode == equipmentCode)
            .Take(1)
            .ToList()
            .FirstOrDefault();
    }

    private void EnsureDev(string code)
    {
        var existing = FindDev(code);
        if (existing is null)
        {
            db.Insertable(new EamDev
            {
                Nid = Guid.NewGuid().ToString(),
                DevCode = code,
                DevStatus = "StandBy",
                Operation = Operation,
                Line = "LINE1",
                DevCategoryId = Category,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<EamDev>()
            .SetColumns(row => row.Operation == Operation)
            .SetColumns(row => row.DevCategoryId == Category)
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureOrder()
    {
        var order = db.Queryable<PomOrder>().Where(row => row.OrderNo == OrderNo).Take(1).ToList().FirstOrDefault();
        if (order is null)
        {
            db.Insertable(new PomOrder
            {
                OrderNo = OrderNo,
                MaterialCode = MaterialCode,
                MaterialName = MaterialName,
                OrderType = "0",
                CustomerName = "试验客户",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<PomOrder>()
                .SetColumns(row => row.MaterialCode == MaterialCode)
                .SetColumns(row => row.MaterialName == MaterialName)
                .SetColumns(row => row.CustomerName == "试验客户")
                .Where(row => row.OrderNo == OrderNo)
                .ExecuteCommand();
        }

        if (!db.Queryable<PomOrderLink>().Any(row => row.DeleteFlag == 0 && row.OrderNo == OrderNo && row.ProcessNid == ProcessNid))
        {
            db.Insertable(new PomOrderLink
            {
                Nid = Guid.NewGuid().ToString(),
                OrderNo = OrderNo,
                ProcessNid = ProcessNid,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
    }

    private void EnsureProcess()
    {
        var process = db.Queryable<PdmProcess>().Where(row => row.ProcessNid == ProcessNid).Take(1).ToList().FirstOrDefault();
        if (process is null)
        {
            db.Insertable(new PdmProcess
            {
                ProcessNid = ProcessNid,
                MaterialCode = MaterialCode,
                ProcessVersion = "A",
                RevisionStatus = 1,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<PdmProcess>()
                .SetColumns(row => row.MaterialCode == MaterialCode)
                .SetColumns(row => row.ProcessVersion == "A")
                .SetColumns(row => row.RevisionStatus == 1)
                .SetColumns(row => row.DeleteFlag == 0)
                .Where(row => row.ProcessNid == ProcessNid)
                .ExecuteCommand();
        }

        var operation = db.Queryable<PdmProcessOperation>()
            .Where(row => row.DeleteFlag == 0 && row.ProcessNid == ProcessNid && row.OperationCode == Operation)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (operation is null)
        {
            db.Insertable(new PdmProcessOperation
            {
                Nid = ProcessOpNid,
                ProcessNid = ProcessNid,
                OperationCode = Operation,
                OperationSequence = 20,
                ProcessOpNid = ProcessOpNid,
                OperationName = OperationName,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<PdmProcessOperation>()
                .SetColumns(row => row.ProcessOpNid == ProcessOpNid)
                .SetColumns(row => row.OperationName == OperationName)
                .Where(row => row.Nid == operation.Nid)
                .ExecuteCommand();
        }
    }

    private void UpsertContent(string code)
    {
        var existing = db.Queryable<PrdResourceContent>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == code)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new PrdResourceContent
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OrderNo = OrderNo,
                MaterialCode = MaterialCode,
                MaterialName = MaterialName,
                ProcessNid = ProcessNid,
                ProcessVersion = "A",
                ProcessOpNid = ProcessOpNid,
                CurrOperation = Operation,
                OperationName = OperationName,
                OrderType = "0",
                CustomerName = "试验客户",
                RecipeNid = RecipeNid,
                RecipeCode = RecipeCode,
                RevisionStatus = 1,
                LotNo1 = LotA,
                LotNo2 = LotB,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<PrdResourceContent>()
            .SetColumns(row => row.OrderNo == OrderNo)
            .SetColumns(row => row.MaterialCode == MaterialCode)
            .SetColumns(row => row.MaterialName == MaterialName)
            .SetColumns(row => row.ProcessNid == ProcessNid)
            .SetColumns(row => row.ProcessVersion == "A")
            .SetColumns(row => row.ProcessOpNid == ProcessOpNid)
            .SetColumns(row => row.CurrOperation == Operation)
            .SetColumns(row => row.OperationName == OperationName)
            .SetColumns(row => row.OrderType == "0")
            .SetColumns(row => row.CustomerName == "试验客户")
            .SetColumns(row => row.RecipeNid == RecipeNid)
            .SetColumns(row => row.RecipeCode == RecipeCode)
            .SetColumns(row => row.RevisionStatus == 1)
            .SetColumns(row => row.LotNo1 == LotA)
            .SetColumns(row => row.LotNo2 == LotB)
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureLots()
    {
        var now = DateTime.Now;
        EnsureLot(LotB, now.AddMinutes(-10));
        EnsureLot(LotA, now);
    }

    private void EnsureLot(string lot, DateTime created)
    {
        if (db.Queryable<PrdNewLotNo>().Any(row => row.DeleteFlag == 0 && row.LotNo == lot))
        {
            return;
        }

        db.Insertable(new PrdNewLotNo
        {
            Nid = Guid.NewGuid().ToString(),
            LotNo = lot,
            DeleteFlag = 0,
            CreateTime = created,
        }).ExecuteCommand();
    }

    private void EnsureRecipe()
    {
        if (!db.Queryable<PdmRecipeStep>().Any(row => row.DeleteFlag == 0 && row.RecipeNid == RecipeNid && row.StepType == 0))
        {
            db.Insertable(new PdmRecipeStep
            {
                Nid = Guid.NewGuid().ToString(),
                RecipeNid = RecipeNid,
                StepSequence = 1,
                StepClass = "FEED",
                StepType = 0,
                MaterialCode = "MAT-FEED",
                MaterialName = "试验粉料",
                Quantity = "12.5",
                BasicUom = "KG",
                FeedingPortNo = "P1",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        if (!db.Queryable<PdmRecipeStep>().Any(row => row.DeleteFlag == 0 && row.RecipeNid == RecipeNid && row.StepType == 1))
        {
            db.Insertable(new PdmRecipeStep
            {
                Nid = Guid.NewGuid().ToString(),
                RecipeNid = RecipeNid,
                StepSequence = 1,
                StepClass = "FEED",
                StepType = 1,
                ParamCode = "MIX2001",
                ParamName = "搅拌转速",
                TargetValue = "800",
                BasicUom = "rpm",
                UpperValue = "900",
                LowerValue = "700",
                UpperControlLimit = "880",
                LowerControlLimit = "720",
                IsUpload = 1,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
    }

    private void EnsureParams()
    {
        if (db.Queryable<PdmProcessOperationParam>().Any(row => row.DeleteFlag == 0 && row.ProcessOpNid == ProcessOpNid && row.ParamCode == "MIX2001"))
        {
            return;
        }

        db.Insertable(new PdmProcessOperationParam
        {
            Nid = Guid.NewGuid().ToString(),
            ProcessOpNid = ProcessOpNid,
            ParamCode = "MIX2001",
            ParamName = "搅拌转速",
            TargetValue = "800",
            ValueUnit = "rpm",
            UpperValue = "900",
            LowerValue = "700",
            UpperControlLimit = "880",
            LowerControlLimit = "720",
            DevCategory = Category,
            IsDownload = 1,
            IsUpload = 1,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureContainer(string tray, string lot)
    {
        if (!db.Queryable<BasContainer>().Any(row => row.DeleteFlag == 0 && row.ContainerCode == tray))
        {
            db.Insertable(new BasContainer
            {
                Nid = Guid.NewGuid().ToString(),
                ContainerCode = tray,
                QuantityMax = 50,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        var bound = db.Queryable<PrdContainerWip>()
            .Where(row => row.DeleteFlag == 0 && row.ContainerCode == tray && row.Type == 1 && row.RealFlag == 1)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (bound is null)
        {
            db.Insertable(new PrdContainerWip
            {
                Nid = Guid.NewGuid().ToString(),
                ContainerCode = tray,
                ContainerType = 1,
                Slot = "01",
                LotNo = lot,
                OrderNo = OrderNo,
                Type = 1,
                QuantityMax = 50,
                RealFlag = 1,
                DeleteFlag = 0,
                CreateBy = "bench",
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<PrdContainerWip>()
                .SetColumns(row => row.LotNo == lot)
                .SetColumns(row => row.OrderNo == OrderNo)
                .SetColumns(row => row.CreateTime == DateTime.Now)
                .Where(row => row.Nid == bound.Nid)
                .ExecuteCommand();
        }

        var wip = db.Queryable<PrdWipCell>().Where(row => row.DeleteFlag == 0 && row.LotNo == lot).Take(1).ToList().FirstOrDefault();
        if (wip is null)
        {
            db.Insertable(new PrdWipCell
            {
                Nid = Guid.NewGuid().ToString(),
                LotNo = lot,
                OrderNo = OrderNo,
                MaterialCode = MaterialCode,
                ProcessNid = ProcessNid,
                CurrOperation = Operation,
                OperationStatus = 1,
                WipStatus = 1,
                IsOk = 1,
                DeleteFlag = 0,
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
        }
    }

    private void EnsureRepair(string lot, string code)
    {
        var now = DateTime.Now;
        foreach (var paramCode in RepairCodes)
        {
            var existing = db.Queryable<PrdParaCell>()
                .Where(row => row.DeleteFlag == 0 && row.LotNo == lot && row.ParamCode == paramCode && row.OperationCode == "PCHARGE")
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (existing is null)
            {
                db.Insertable(new PrdParaCell
                {
                    Nid = Guid.NewGuid().ToString(),
                    LotNo = lot,
                    OperationCode = "PCHARGE",
                    EquipmentCode = code,
                    ParamCode = paramCode,
                    ParamName = paramCode,
                    CollectValue = "3.2",
                    TargetValue = "3.2",
                    UpperValue = "3.4",
                    LowerValue = "3.0",
                    UpperControlLimit = "3.35",
                    LowerControlLimit = "3.05",
                    CreateTime = now,
                    DeleteFlag = 0,
                }).ExecuteCommand();
            }
            else
            {
                db.Updateable<PrdParaCell>()
                    .SetColumns(row => row.CollectValue == "3.2")
                    .SetColumns(row => row.ParamName == paramCode)
                    .SetColumns(row => row.CreateTime == now)
                    .Where(row => row.Nid == existing.Nid)
                    .ExecuteCommand();
            }
        }
    }

    private void SeedBatchDelete(string code, string receipt, string batch)
    {
        var queue = db.Queryable<EmDiBatchDelete>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == code && row.OperationId == receipt)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (queue is null)
        {
            db.Insertable(new EmDiBatchDelete
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OperationId = receipt,
                OperationStatus = 2,
                CreateBatchNo = batch,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<EmDiBatchDelete>()
                .SetColumns(row => row.OperationStatus == 2)
                .SetColumns(row => row.CreateBatchNo == batch)
                .Where(row => row.Nid == queue.Nid)
                .ExecuteCommand();
        }

        var exec = db.Queryable<EmDiExecParam>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == code && row.OperationId == receipt)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (exec is null)
        {
            db.Insertable(new EmDiExecParam
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OperationId = receipt,
                OperationStatus = 1,
                FlagType = "DEL_BATCH_FLAG",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<EmDiExecParam>()
                .SetColumns(row => row.OperationStatus == 1)
                .SetColumns(row => row.FlagType == "DEL_BATCH_FLAG")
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
