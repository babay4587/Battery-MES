using System.Globalization;
using System.Text.Json;
using BatteryMes.Api;
using SqlSugar;

namespace BatteryMes.Api.Equipment;

public sealed class QualityProcessService(ISqlSugarClient db, MaterialHandlingService material, ILogger<QualityProcessService> logger)
{
    private const string OrderNo = "MO-QC";
    private const string MaterialCode = "MAT-QC";
    private const string ProcessNid = "PROC-QC";
    private const string ProcessOpNid = "PROC-QC-OP";
    private const string Operation = "OP20";
    private const string Category = "CAT-QC";
    private const string WaterParam = "WATER2001";
    private const string MasterParam = "MASTER2001";

    public QualityDataResp QualityData(QualityDataReq? param)
    {
        var resp = new QualityDataResp();
        var first = param?.EquipmentInfo?.FirstOrDefault();
        resp.EquipmentInfo.Add(new QualityDataEquipmentInfo
        {
            EquipmentCode = first?.EquipmentCode,
            ResultFlag = true,
            Message = "",
        });
        try
        {
            var rows = new List<PrdParaPack>();
            foreach (var equItem in param?.EquipmentInfo ?? [])
            {
                foreach (var paramItem in equItem.ParametersList ?? [])
                {
                    var collected = ParseTime(paramItem.CollectionTime);
                    foreach (var paramValue in paramItem.Parameters ?? [])
                    {
                        rows.Add(new PrdParaPack
                        {
                            Nid = Guid.NewGuid().ToString(),
                            LotNo = equItem.LotNO,
                            ParamCode = paramValue.ParamterCode,
                            CollectValue = paramValue.Value,
                            StartTime = collected,
                            FinishTime = collected,
                            EquipmentCode = equItem.EquipmentCode,
                            CreateTime = DateTime.Now,
                            DeleteFlag = 0,
                            OperationCode = "QualityData",
                        });
                    }
                }
            }

            if (rows.Count > 0)
            {
                db.Insertable(rows).ExecuteCommand();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "QualityData 失败");
            resp.EquipmentInfo.Add(new QualityDataEquipmentInfo
            {
                EquipmentCode = first?.EquipmentCode,
                ResultFlag = false,
                Message = ex.Message,
            });
        }

        WriteLog("QualityData", param, resp, first?.EquipmentCode, resp.EquipmentInfo.All(item => item.ResultFlag), resp.EquipmentInfo.LastOrDefault()?.Message);
        return resp;
    }

    public OCVUploadResp OCVUpload(OCVUploadReq? req)
    {
        var resp = new OCVUploadResp();
        var respItem = new OCVUploadRespItem();
        try
        {
            var partLife = material.PartLife(new PartLifeRequest
            {
                Software = req?.Software,
                EquipmentInfo = (req?.EquipmentInfo ?? []).Select(item => new PartLifeEquipment
                {
                    EquipmentCode = item.EquipmentCode,
                    EmployeeNo = "siemens",
                    Partlifetimeinfo =
                    [
                        new PartLifeItem { PartNo = item.CellProbeNo, UseLifetime = item.CellProbeCount },
                    ],
                }).ToList(),
            });
            if (partLife.EquipmentInfo.Any(item => !item.ResultFlag))
            {
                resp.EquipmentInfo = partLife.EquipmentInfo
                    .Where(item => !item.ResultFlag)
                    .Select(item => new OCVUploadRespItem
                    {
                        EquipmentCode = item.EquipmentCode,
                        ResultFlag = item.ResultFlag,
                        Message = $"零部件寿命上传: {item.Message}",
                    })
                    .ToList();
                WriteLog("OCVUpload", req, resp, req?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode, false, resp.EquipmentInfo.FirstOrDefault()?.Message);
                return resp;
            }

            var error = "";
            var kValue = 0d;
            var now = DateTime.Now;
            foreach (var equ in req?.EquipmentInfo ?? [])
            {
                respItem.EquipmentCode = equ.EquipmentCode;
                foreach (var output in equ.Outputs ?? [])
                {
                    var product = new OCVUploadRespItemProduct();
                    var collect = db.Queryable<RpParamCollect>()
                        .Where(row => row.DeleteFlag == 0 && row.LotNo == output.SerialNo && row.OperationCode == "CELLSORTING")
                        .Take(1)
                        .ToList()
                        .FirstOrDefault();
                    if (collect is null)
                    {
                        error += $"电芯：{output.SerialNo}，未获取到参数数据，RP_PARAM_COLLECT；";
                        continue;
                    }

                    var ocv5 = ParseDouble(output.CellVoltage);
                    var ocv5TimeOk = DateTime.TryParse(output.CollectTime, out var ocv5Time);
                    if (collect.Ocv4Voltage is not null && collect.Ocv4Time is not null && ocv5 != 0 && ocv5TimeOk)
                    {
                        var hours = (ocv5Time - collect.Ocv4Time.Value).TotalHours;
                        if (hours != 0)
                        {
                            kValue = Math.Round(((double)collect.Ocv4Voltage.Value - ocv5) / hours, 6);
                        }

                        var existing = db.Queryable<PrdCellKValue>()
                            .Where(row => row.DeleteFlag == 0 && row.LotNo == output.SerialNo)
                            .Take(1)
                            .ToList()
                            .FirstOrDefault();
                        if (existing is not null)
                        {
                            db.Updateable<PrdCellKValue>()
                                .SetColumns(row => row.DeleteFlag == 1)
                                .Where(row => row.Nid == existing.Nid)
                                .ExecuteCommand();
                        }

                        db.Insertable(new PrdCellKValue
                        {
                            Nid = Guid.NewGuid().ToString(),
                            LotNo = output.SerialNo,
                            V1 = collect.Ocv4Voltage,
                            V1Time = collect.Ocv4Time,
                            V2 = (decimal)ocv5,
                            V2Time = ocv5Time,
                            KValue = (decimal)Math.Abs(kValue),
                            DeleteFlag = 0,
                            CreateTime = now,
                        }).ExecuteCommand();
                    }

                    db.Updateable<RpParamCollect>()
                        .SetColumns(row => row.KValue == (decimal)Math.Abs(kValue))
                        .Where(row => row.Id == collect.Id)
                        .ExecuteCommand();

                    product.SerialNo = output.SerialNo;
                    product.KValue = Math.Abs(kValue).ToString(CultureInfo.InvariantCulture);
                    product.LevelResult = true;
                    product.BatchResult = true;
                    product.KValueResult = true;
                    product.ResistanceResult = true;
                    product.VoltageResult = true;
                    respItem.Products.Add(product);
                }
            }

            respItem.Message = error;
            respItem.ResultFlag = string.IsNullOrEmpty(error);
            resp.EquipmentInfo.Add(respItem);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "OCVUpload 失败");
            respItem.Message = $"OCVUpload save {ex.Message}";
            respItem.ResultFlag = false;
            resp.EquipmentInfo.Add(respItem);
        }

        WriteLog("OCVUpload", req, resp, req?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode, resp.EquipmentInfo.All(item => item.ResultFlag), respItem.Message);
        return resp;
    }

    public FenXuanParamResp FenXuanParam(FenXuanParamReq? req)
    {
        var resp = new FenXuanParamResp
        {
            ResultFlag = true,
            EquipmentCode = req?.EquipmentCode,
            Message = "",
        };
        var now = DateTime.Now;
        try
        {
            foreach (var item in req?.SerialNoInfo ?? [])
            {
                var cell = db.Queryable<PrdCellKValue>()
                    .Where(row => row.DeleteFlag == 0 && row.LotNo == item.BATTERY_BARCODE)
                    .Take(1)
                    .ToList()
                    .FirstOrDefault();
                var ocv4Time = ParseTime(item.BATTERY_PARAMETER80);
                var ocv5Time = ParseTime(item.BATTERY_PARAMETER85);
                if (cell is null)
                {
                    db.Insertable(new PrdCellKValue
                    {
                        Nid = Guid.NewGuid().ToString(),
                        LotNo = item.BATTERY_BARCODE,
                        Sorting9002 = item.STOCK_BARCODE,
                        Sorting9090 = (decimal)item.BATTERY_PARAMETER76,
                        Sorting9094 = ocv4Time,
                        Sorting9095 = (decimal)item.BATTERY_PARAMETER81,
                        Sorting9099 = ocv5Time,
                        V1 = (decimal)item.BATTERY_PARAMETER76,
                        V1Time = ocv4Time,
                        V2 = (decimal)item.BATTERY_PARAMETER81,
                        V2Time = ocv5Time,
                        DeleteFlag = 0,
                        CreateBy = "EC",
                        CreateTime = now,
                        ModifyTime = now,
                    }).ExecuteCommand();
                }
                else
                {
                    db.Updateable<PrdCellKValue>()
                        .SetColumns(row => row.Sorting9002 == item.STOCK_BARCODE)
                        .SetColumns(row => row.Sorting9090 == (decimal)item.BATTERY_PARAMETER76)
                        .SetColumns(row => row.Sorting9094 == ocv4Time)
                        .SetColumns(row => row.Sorting9095 == (decimal)item.BATTERY_PARAMETER81)
                        .SetColumns(row => row.Sorting9099 == ocv5Time)
                        .SetColumns(row => row.V1 == (decimal)item.BATTERY_PARAMETER76)
                        .SetColumns(row => row.V1Time == ocv4Time)
                        .SetColumns(row => row.V2 == (decimal)item.BATTERY_PARAMETER81)
                        .SetColumns(row => row.V2Time == ocv5Time)
                        .SetColumns(row => row.ModifyBy == "EC")
                        .SetColumns(row => row.ModifyTime == now)
                        .Where(row => row.Nid == cell.Nid)
                        .ExecuteCommand();
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "FenXuanParam 失败");
            resp.ResultFlag = false;
            resp.Message = ex.Message;
        }

        WriteLog("FenXuanParam", req, resp, req?.EquipmentCode, resp.ResultFlag, resp.Message);
        return resp;
    }

    public EMMasterCheckResp MasterCheck(EMMasterCheckReq? param)
    {
        var result = new EMMasterCheckResp();
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0)
            {
                result.EquipmentInfo.Add(new EMMasterCheckRespEquipInfo { ResultFlag = false, Message = "参数不能为空，最少有1台设备！" });
                WriteLog("MasterCheck", param, result, null, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var codes = param.EquipmentInfo
                .Select(item => item.EquipmentCode)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => item!)
                .ToList();
            var equipmentList = db.Queryable<EamDev>()
                .Where(row => row.DeleteFlag == 0 && row.DevCode != null && codes.Contains(row.DevCode))
                .ToList();
            if (equipmentList.Count == 0)
            {
                result.EquipmentInfo.Add(new EMMasterCheckRespEquipInfo
                {
                    ResultFlag = false,
                    Message = $"未查询到参数中【{JsonSerializer.Serialize(codes)}】对应的设备主数据！",
                });
                WriteLog("MasterCheck", param, result, codes.FirstOrDefault(), false, result.EquipmentInfo[0].Message);
                return result;
            }

            var categories = equipmentList
                .Select(row => row.DevCategoryId)
                .Where(row => !string.IsNullOrWhiteSpace(row))
                .Select(row => row!)
                .Distinct()
                .ToList();
            var paramList = db.Queryable<PdmParam>()
                .Where(row => row.DeleteFlag == 0 && row.DevCategoryId != null && categories.Contains(row.DevCategoryId))
                .ToList();
            if (paramList.Count == 0)
            {
                result.EquipmentInfo.Add(new EMMasterCheckRespEquipInfo { ResultFlag = false, Message = "未查询到参数中的参数主数据！" });
                WriteLog("MasterCheck", param, result, codes.FirstOrDefault(), false, result.EquipmentInfo[0].Message);
                return result;
            }

            var rows = new List<PrdMasterCheck>();
            var now = DateTime.Now;
            var allMsg = "";
            foreach (var dev in param.EquipmentInfo)
            {
                var devRes = new EMMasterCheckRespEquipInfo { EquipmentCode = dev.EquipmentCode };
                var devModel = equipmentList.FirstOrDefault(row => row.DevCode == dev.EquipmentCode);
                var plant = devModel?.Plant ?? "1160";
                var line = devModel?.Line ?? "";
                var devName = devModel?.DevName ?? "";
                var devMsg = "";
                foreach (var checkData in dev.CheckData ?? [])
                {
                    foreach (var checkParam in checkData.ParameterInfo ?? [])
                    {
                        var row = new PrdMasterCheck
                        {
                            Nid = Guid.NewGuid().ToString(),
                            Plant = plant,
                            LineCode = line,
                            DevCode = dev.EquipmentCode,
                            DevName = devName,
                            SlotId = checkData.SlotID,
                            CheckTime = now,
                            DeleteFlag = 0,
                            CreateBy = "MasterCheck",
                            CreateTime = now,
                            ParamCode = checkParam.ParamCode,
                            CheckValue = checkParam.CheckValue,
                        };
                        if (devModel is null)
                        {
                            row.ErrorMessage = $"【{dev.EquipmentCode}】没有设备主数据;";
                            devMsg += row.ErrorMessage;
                            allMsg += row.ErrorMessage;
                        }
                        else
                        {
                            var master = paramList.FirstOrDefault(item => item.ParamCode == checkParam.ParamCode);
                            if (master is null)
                            {
                                row.ErrorMessage = $"【{row.ParamCode}】没有参数主数据;";
                                devMsg += row.ErrorMessage;
                                allMsg += row.ErrorMessage;
                            }
                            else
                            {
                                row.ParamName = master.ParamName;
                            }
                        }

                        rows.Add(row);
                    }
                }

                devRes.ResultFlag = string.IsNullOrEmpty(devMsg);
                devRes.Message = string.IsNullOrEmpty(devMsg) ? null : devMsg;
                result.EquipmentInfo.Add(devRes);
            }

            if (rows.Count > 0)
            {
                db.Insertable(rows).ExecuteCommand();
            }

            WriteLog("MasterCheck", param, result, codes.FirstOrDefault(), result.EquipmentInfo.All(item => item.ResultFlag), allMsg);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "MasterCheck 失败");
            result = new EMMasterCheckResp();
            result.EquipmentInfo.Add(new EMMasterCheckRespEquipInfo { ResultFlag = false, Message = ex.ToString() });
            WriteLog("MasterCheck", param, result, param?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode, false, ex.Message);
        }

        return result;
    }

    public EMCheckWaterResp CheckWaterContent(EMCheckWaterReq? param)
    {
        var result = new EMCheckWaterResp();
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0)
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = "参数不能为空，最少有1台设备！" });
                WriteLog("CheckWaterContent", param, result, null, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var equipmentCode = param.EquipmentInfo[0].EquipmentCode;
            if (string.IsNullOrEmpty(equipmentCode))
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = "设备编码不能为空！" });
                WriteLog("CheckWaterContent", param, result, equipmentCode, false, "设备编码不能为空！");
                return result;
            }

            var containerCode = param.EquipmentInfo[0].Container;
            if (string.IsNullOrEmpty(containerCode))
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = "托盘编码不能为空！" });
                WriteLog("CheckWaterContent", param, result, equipmentCode, false, "托盘编码不能为空！");
                return result;
            }

            var equipmentModel = db.Queryable<EamDev>().Where(row => row.DeleteFlag == 0 && row.DevCode == equipmentCode).Take(1).ToList().FirstOrDefault();
            if (equipmentModel is null)
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = $"未查询到设备【{equipmentCode}】的设备主数据！" });
                WriteLog("CheckWaterContent", param, result, equipmentCode, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var bound = db.Queryable<PrdContainerWip>()
                .Where(row => row.DeleteFlag == 0 && row.ContainerCode == containerCode && row.Type == 1)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            var lotModel = bound is null
                ? null
                : db.Queryable<PrdWipCell>().Where(row => row.DeleteFlag == 0 && row.LotNo == bound.LotNo).Take(1).ToList().FirstOrDefault();
            if (lotModel is null)
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = $"未查询到托盘【{containerCode}】绑定的电芯数据！" });
                WriteLog("CheckWaterContent", param, result, equipmentCode, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var orderRule = db.Queryable<PomOrderLink>().Where(row => row.DeleteFlag == 0 && row.OrderNo == lotModel.OrderNo).Take(1).ToList().FirstOrDefault();
            if (orderRule is null)
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = $"未查询到工单【{lotModel.OrderNo}】对应的工单工艺路径信息！" });
                WriteLog("CheckWaterContent", param, result, equipmentCode, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var operations = db.Queryable<PdmProcessOperation>()
                .Where(row => row.DeleteFlag == 0 && row.ProcessNid == orderRule.ProcessNid && row.OperationCode == equipmentModel.Operation)
                .ToList();
            var parameterList = db.Queryable<PdmProcessOperationParam>()
                .Where(row => row.DeleteFlag == 0 && row.ProcessNid == orderRule.ProcessNid && row.DevCategory == equipmentModel.DevCategoryId && row.ParamLevel == 1)
                .ToList()
                .Where(row => operations.Count > 0)
                .ToList();
            if (parameterList.Count == 0)
            {
                result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = "未查询到任何一条参数基础数据！" });
                WriteLog("CheckWaterContent", param, result, equipmentCode, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var now = DateTime.Now;
            foreach (var item in param.EquipmentInfo)
            {
                var record = new EamCheckParamRecord
                {
                    Nid = Guid.NewGuid().ToString(),
                    CheckType = "CheckWaterContent",
                    DevCode = item.EquipmentCode,
                    Container = item.Container,
                    LotNo = item.BatteryCode,
                    CreateBy = "CheckWaterContent",
                    CreateTime = now,
                    DeleteFlag = 0,
                };
                var resItem = new EMCheckWaterRespEquipInfo { EquipmentCode = item.EquipmentCode };
                if (item.ParameterInfo is null || item.ParameterInfo.Count == 0)
                {
                    resItem.ResultFlag = false;
                    resItem.Message = "该设备没有检验明细项！";
                    record.CheckResult = "NG";
                    record.ErrorMessage = resItem.Message;
                    db.Insertable(record).ExecuteCommand();
                    result.EquipmentInfo.Add(resItem);
                    continue;
                }

                var isOk = true;
                var msg = "";
                var details = new List<EamCheckParamDetail>();
                foreach (var item1 in item.ParameterInfo)
                {
                    var detail = new EamCheckParamDetail
                    {
                        Nid = Guid.NewGuid().ToString(),
                        ParamNid = record.Nid,
                        ParamCode = item1.ParamCode,
                        CheckValue = item1.CheckValue,
                        CreateBy = "CheckWaterContent",
                        CreateTime = now,
                        DeleteFlag = 0,
                    };
                    var parameterModel = parameterList.FirstOrDefault(row => row.ParamCode == item1.ParamCode);
                    if (parameterModel is null)
                    {
                        isOk = false;
                        msg += $"检查项【{item1.ParamCode}】没有找到对应的基础数据！";
                        detail.CheckResult = "NG";
                        detail.ErrorMessage = $"检查项【{item1.ParamCode}】没有找到对应的基础数据！";
                        details.Add(detail);
                        continue;
                    }

                    var upper = ParseDecimal(parameterModel.UpperValue);
                    var lower = ParseDecimal(parameterModel.LowerValue);
                    var checkValue = ParseDecimal(item1.CheckValue) ?? 0;
                    detail.UpperValue = parameterModel.UpperValue;
                    detail.LowerValue = parameterModel.LowerValue;
                    if (upper is null && lower is null)
                    {
                        detail.CheckResult = "OK";
                    }
                    else if (upper is not null && lower is null && checkValue > upper)
                    {
                        detail.CheckResult = "NG";
                        detail.ErrorMessage = $"检测项【{item1.ParamCode}】NG，检测值大于上限值;";
                        isOk = false;
                        msg += detail.ErrorMessage;
                    }
                    else if (upper is null && lower is not null && checkValue < lower)
                    {
                        detail.CheckResult = "NG";
                        detail.ErrorMessage = $"检测项【{item1.ParamCode}】NG，检测值小于下限值;";
                        isOk = false;
                        msg += detail.ErrorMessage;
                    }
                    else if (upper is not null && lower is not null && checkValue < lower)
                    {
                        detail.CheckResult = "NG";
                        detail.ErrorMessage = $"检测项【{item1.ParamCode}】NG，检测值小于下限值;";
                        isOk = false;
                        msg += detail.ErrorMessage;
                    }
                    else if (upper is not null && lower is not null && checkValue > upper)
                    {
                        detail.CheckResult = "NG";
                        detail.ErrorMessage = $"检测项【{item1.ParamCode}】NG，检测值大于上限值;";
                        isOk = false;
                        msg += detail.ErrorMessage;
                    }
                    else
                    {
                        detail.CheckResult = "OK";
                    }

                    details.Add(detail);
                }

                resItem.ResultFlag = isOk;
                resItem.Message = isOk ? "" : msg;
                record.CheckResult = isOk ? "OK" : "NG";
                record.ErrorMessage = isOk ? null : msg;
                db.Insertable(record).ExecuteCommand();
                if (details.Count > 0)
                {
                    db.Insertable(details).ExecuteCommand();
                }

                result.EquipmentInfo.Add(resItem);
            }

            WriteLog("CheckWaterContent", param, result, equipmentCode, result.EquipmentInfo.All(item => item.ResultFlag), result.EquipmentInfo.LastOrDefault()?.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "CheckWaterContent 失败");
            result = new EMCheckWaterResp();
            result.EquipmentInfo.Add(new EMCheckWaterRespEquipInfo { ResultFlag = false, Message = ex.ToString() });
            WriteLog("CheckWaterContent", param, result, param?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode, false, ex.Message);
        }

        return result;
    }

    public RTDataResp RTData(RTDataReq? para)
    {
        var resp = new RTDataResp();
        var respItem = new RTDataRespItem { ResultFlag = true, Message = "" };
        try
        {
            if (para is null)
            {
                respItem.ResultFlag = false;
                respItem.Message = "参数为空或格式不正确";
            }
            else if (para.EquipmentInfo is null || para.EquipmentInfo.Count == 0)
            {
                respItem.ResultFlag = false;
                respItem.Message = "设备信息为空,EquipmentInfo";
            }
            else
            {
                var equipmentInfo = para.EquipmentInfo[0];
                respItem.EquipmentCode = equipmentInfo.EquipmentCode;
                if (string.IsNullOrEmpty(equipmentInfo.EquipmentCode))
                {
                    respItem.ResultFlag = false;
                    respItem.Message = "设备编码为空,EquipmentCode";
                }
                else if (para.Software == "ENV_MES")
                {
                    SaveEnvData(para);
                }
                else
                {
                    SaveRTData(para);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RTData 失败");
            respItem.ResultFlag = false;
            respItem.Message += "RTData error," + ex.Message;
        }

        resp.EquipmentInfo.Add(respItem);
        WriteLog("RTData", para, resp, respItem.EquipmentCode, respItem.ResultFlag, respItem.Message);
        return resp;
    }

    public RTDataResp FileStorage(FileStorageReq? para)
    {
        var resp = new RTDataResp();
        try
        {
            var rows = new List<PrdEquipmentFile>();
            foreach (var equipment in para?.EquipmentInfo ?? [])
            {
                foreach (var serial in equipment.SerialNoInfo ?? [])
                {
                    foreach (var file in serial.FileInfo ?? [])
                    {
                        rows.Add(new PrdEquipmentFile
                        {
                            Nid = Guid.NewGuid().ToString(),
                            Software = para?.Software,
                            EquipmentCode = equipment.EquipmentCode,
                            EmployeeNo = equipment.EmployeeNo,
                            LotNo = serial.SerialNo,
                            FileType = serial.FileType,
                            OrderNo = serial.WipOrder,
                            OrderType = serial.WipOrderType,
                            Customer = serial.Customer,
                            ProductNo = serial.ProductNo,
                            ProductDesc = serial.ProductDesc,
                            ProcessId = serial.ProcessID,
                            Version = serial.Version,
                            OperationSequence = serial.OprSequenceNo,
                            OperationCode = serial.OperationCode,
                            OperationName = serial.OprSequenceDesc,
                            FilePath = file.FilePath,
                            FileName = file.FileName,
                            DeleteFlag = 0,
                            CreateTime = DateTime.Now,
                            CreateBy = "Serve",
                        });
                    }
                }

                resp.EquipmentInfo.Add(new RTDataRespItem { ResultFlag = true, EquipmentCode = equipment.EquipmentCode });
            }

            if (rows.Count > 0)
            {
                db.Insertable(rows).ExecuteCommand();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "FileStorage 失败");
            resp.EquipmentInfo.Add(new RTDataRespItem { ResultFlag = false, EquipmentCode = "", Message = "MES接口FileStorage异常:" + ex.Message });
        }

        WriteLog("FileStorage", para, resp, para?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode, resp.EquipmentInfo.All(item => item.ResultFlag), resp.EquipmentInfo.LastOrDefault()?.Message);
        return resp;
    }

    public MoveOutResponse InsertPara(MoveOutRequest? para)
    {
        var resp = new MoveOutResponse();
        var equipResp = new MoveOutEquipmentResponse();
        var req = para?.EquipmentInfo?.FirstOrDefault();
        try
        {
            if (req is null)
            {
                throw new InvalidOperationException("未提供设备信息");
            }

            var operation = db.Queryable<EamDev>()
                .Where(row => row.DeleteFlag == 0 && row.DevCode == req.EquipmentCode)
                .Select(row => row.Operation)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (string.IsNullOrEmpty(operation))
            {
                throw new InvalidOperationException($"设备{req.EquipmentCode}主数据不存在，或者设备主数据中未绑定工序！");
            }

            var mapping = db.Queryable<PrdOperationMapping>()
                .Where(row => row.DeleteFlag == 0 && row.OperationCode == operation)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (mapping?.ProductType is null || mapping.TablePara is null)
            {
                throw new InvalidOperationException($"工序{operation}未配置<PRD_OPERATION_MAPPING>表！");
            }

            if (!string.Equals(mapping.ProductType, "CELL", StringComparison.OrdinalIgnoreCase)
                || !string.Equals(mapping.TablePara, "PRD_PARA_CELL", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"工序{operation}这一版只把电芯参数写入 PRD_PARA_CELL。");
            }

            var rows = new List<PrdParaCell>();
            foreach (var output in req.Outputs ?? [])
            {
                foreach (var parameter in output.Parameters ?? [])
                {
                    rows.Add(new PrdParaCell
                    {
                        Nid = Guid.NewGuid().ToString(),
                        LotNo = output.SerialNo,
                        OperationCode = operation,
                        EquipmentCode = req.EquipmentCode,
                        ParamCode = parameter.ParamterCode,
                        ParamName = parameter.ParameterDescription,
                        TargetValue = parameter.TargetValue,
                        LowerControlLimit = parameter.LowerControlLit,
                        UpperControlLimit = parameter.UpperControlLit,
                        UpperValue = parameter.UpperValueLit,
                        LowerValue = parameter.LowerValueLit,
                        CollectValue = parameter.Value,
                        CreateTime = DateTime.Now,
                        DeleteFlag = 0,
                    });
                }
            }

            var inserted = rows.Count > 0 && db.Insertable(rows).ExecuteCommand() > 0;
            equipResp.EquipmentCode = req.EquipmentCode;
            equipResp.Container = req.Container;
            equipResp.ResultFlag = inserted;
            equipResp.Message = inserted ? "参数上传成功！" : "参数上传失败！";
            resp.EquipmentInfo.Add(equipResp);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "InsertPara 失败");
            equipResp.EquipmentCode = req?.EquipmentCode;
            equipResp.Container = req?.Container;
            equipResp.ResultFlag = false;
            equipResp.Message = $"参数录入异常:{ex.Message}";
            resp.EquipmentInfo.Add(equipResp);
        }

        WriteLog("InsertPara", para, resp, req?.EquipmentCode, equipResp.ResultFlag, equipResp.Message);
        return resp;
    }

    public object SeedQuality(string? equipmentCode, string? serialNo, string? container, string? probeNo)
    {
        var code = RequireCode(equipmentCode);
        var lot = string.IsNullOrWhiteSpace(serialNo) ? "CELL-QC-01" : serialNo.Trim();
        var tray = string.IsNullOrWhiteSpace(container) ? "TRAY-QC-01" : container.Trim();
        var probe = string.IsNullOrWhiteSpace(probeNo) ? "PROBE-QC-01" : probeNo.Trim();
        EnsureDev(code);
        EnsureOrder();
        EnsureProcess();
        EnsureMapping();
        EnsureWip(lot);
        EnsureContainer(tray, lot);
        EnsureCollect(lot);
        EnsureMasterParam();
        EnsureWaterParam();
        EnsureProbe(probe);
        EnsureEnv(code);
        return new { message = "已放质量设备、托盘、电芯、分选参数、开班参数、含水量参数和探针寿命。质量报文都可以接着发。" };
    }

    public object? TrySnapshot(string? equipmentCode, string? topic)
    {
        var code = equipmentCode?.Trim() ?? "";
        return topic switch
        {
            "quality-data" => new { paras = db.Queryable<PrdParaPack>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "ocv-upload" or "fenxuan-param" => new { kvalues = db.Queryable<PrdCellKValue>().Where(row => row.DeleteFlag == 0).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "master-check" => new { checks = db.Queryable<PrdMasterCheck>().Where(row => row.DevCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "check-water" => new { records = db.Queryable<EamCheckParamRecord>().Where(row => row.DevCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "rt-data" => new
            {
                realtime = db.Queryable<RealTimeData>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList(),
                env = db.Queryable<PrdEnvironment>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).Take(8).ToList(),
            },
            "file-storage" => new { files = db.Queryable<PrdEquipmentFile>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "insert-para" => new { paras = db.Queryable<PrdParaCell>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            _ => null,
        };
    }

    private void SaveEnvData(RTDataReq req)
    {
        foreach (var equipmentInfo in req.EquipmentInfo ?? [])
        {
            foreach (var group in equipmentInfo.ParametersList ?? [])
            {
                if (!DateTime.TryParse(group.CollectionTime, out var collected))
                {
                    continue;
                }

                foreach (var parameter in group.Parameters ?? [])
                {
                    var existing = db.Queryable<PrdEnvironment>()
                        .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equipmentInfo.EquipmentCode && row.ParamCode == parameter.ParamterCode)
                        .Take(1)
                        .ToList()
                        .FirstOrDefault();
                    if (existing is null)
                    {
                        db.Insertable(new PrdEnvironment
                        {
                            Nid = Guid.NewGuid().ToString(),
                            EquipmentCode = equipmentInfo.EquipmentCode,
                            ParamCode = parameter.ParamterCode,
                            CollectValue = parameter.Value,
                            CollectionTime = collected,
                            DeleteFlag = 0,
                            ModifyTime = DateTime.Now,
                        }).ExecuteCommand();
                    }
                    else
                    {
                        db.Updateable<PrdEnvironment>()
                            .SetColumns(row => row.CollectValue == parameter.Value)
                            .SetColumns(row => row.CollectionTime == collected)
                            .SetColumns(row => row.ModifyTime == DateTime.Now)
                            .Where(row => row.Nid == existing.Nid)
                            .ExecuteCommand();
                    }
                }
            }
        }
    }

    private void SaveRTData(RTDataReq para)
    {
        var equipment = para.EquipmentInfo![0];
        var now = DateTime.Now;
        var rows = new List<RealTimeData>();
        foreach (var group in equipment.ParametersList ?? [])
        {
            var collected = ParseTime(group.CollectionTime);
            foreach (var parameter in group.Parameters ?? [])
            {
                if (string.IsNullOrEmpty(parameter.ParamterCode))
                {
                    continue;
                }

                rows.Add(new RealTimeData
                {
                    Nid = Guid.NewGuid().ToString(),
                    EquipmentCode = equipment.EquipmentCode,
                    ChannelNo = equipment.ChannelNo,
                    LotNo = equipment.LotNo,
                    CollectionTime = collected,
                    ParamterCode = parameter.ParamterCode.ToUpperInvariant(),
                    Value = (parameter.Value ?? "").ToUpperInvariant(),
                    CreateTime = now,
                });
            }
        }

        if (rows.Count > 0)
        {
            db.Insertable(rows).ExecuteCommand();
        }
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
                DevCategoryId = Category,
                Plant = "1160",
                DevName = "试验质量设备",
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<EamDev>()
            .SetColumns(row => row.Operation == Operation)
            .SetColumns(row => row.Line == "LINE1")
            .SetColumns(row => row.DevCategoryId == Category)
            .SetColumns(row => row.Plant == "1160")
            .SetColumns(row => row.DevName == "试验质量设备")
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureOrder()
    {
        if (!db.Queryable<PomOrder>().Any(row => row.OrderNo == OrderNo))
        {
            db.Insertable(new PomOrder
            {
                OrderNo = OrderNo,
                MaterialCode = MaterialCode,
                MaterialName = "试验电芯",
                OrderType = "0",
                DeleteFlag = 0,
            }).ExecuteCommand();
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
        if (!db.Queryable<PdmProcess>().Any(row => row.ProcessNid == ProcessNid))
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
                OperationName = "质量工序",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
    }

    private void EnsureMapping()
    {
        var mapping = db.Queryable<PrdOperationMapping>().Where(row => row.DeleteFlag == 0 && row.OperationCode == Operation).Take(1).ToList().FirstOrDefault();
        if (mapping is null)
        {
            db.Insertable(new PrdOperationMapping
            {
                Nid = Guid.NewGuid().ToString(),
                OperationCode = Operation,
                TableWip = "PRD_WIP_CELL",
                ProductType = "CELL",
                TablePara = "PRD_PARA_CELL",
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<PrdOperationMapping>()
            .SetColumns(row => row.TablePara == "PRD_PARA_CELL")
            .SetColumns(row => row.ProductType == "CELL")
            .Where(row => row.Nid == mapping.Nid)
            .ExecuteCommand();
    }

    private void EnsureWip(string lot)
    {
        if (db.Queryable<PrdWipCell>().Any(row => row.DeleteFlag == 0 && row.LotNo == lot))
        {
            return;
        }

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

    private void EnsureContainer(string tray, string lot)
    {
        if (!db.Queryable<BasContainer>().Any(row => row.DeleteFlag == 0 && row.ContainerCode == tray))
        {
            db.Insertable(new BasContainer { Nid = Guid.NewGuid().ToString(), ContainerCode = tray, QuantityMax = 50, DeleteFlag = 0 }).ExecuteCommand();
        }

        var bound = db.Queryable<PrdContainerWip>().Where(row => row.DeleteFlag == 0 && row.ContainerCode == tray && row.Type == 1).Take(1).ToList().FirstOrDefault();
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
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
        }
        else
        {
            db.Updateable<PrdContainerWip>()
                .SetColumns(row => row.LotNo == lot)
                .SetColumns(row => row.OrderNo == OrderNo)
                .Where(row => row.Nid == bound.Nid)
                .ExecuteCommand();
        }
    }

    private void EnsureCollect(string lot)
    {
        var existing = db.Queryable<RpParamCollect>().Where(row => row.DeleteFlag == 0 && row.LotNo == lot && row.OperationCode == "CELLSORTING").Take(1).ToList().FirstOrDefault();
        var ocv4Time = DateTime.Now.AddHours(-2);
        if (existing is null)
        {
            db.Insertable(new RpParamCollect
            {
                Id = Guid.NewGuid().ToString(),
                LotNo = lot,
                OperationCode = "CELLSORTING",
                Ocv4Voltage = 3.30m,
                Ocv4Time = ocv4Time,
                DeleteFlag = 0,
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<RpParamCollect>()
            .SetColumns(row => row.Ocv4Voltage == 3.30m)
            .SetColumns(row => row.Ocv4Time == ocv4Time)
            .Where(row => row.Id == existing.Id)
            .ExecuteCommand();
    }

    private void EnsureMasterParam()
    {
        if (db.Queryable<PdmParam>().Any(row => row.DeleteFlag == 0 && row.ParamCode == MasterParam && row.DevCategoryId == Category))
        {
            return;
        }

        db.Insertable(new PdmParam
        {
            Nid = Guid.NewGuid().ToString(),
            ParamCode = MasterParam,
            ParamName = "开班电压",
            DevCategoryId = Category,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureWaterParam()
    {
        var existing = db.Queryable<PdmProcessOperationParam>()
            .Where(row => row.DeleteFlag == 0 && row.ProcessOpNid == ProcessOpNid && row.ParamCode == WaterParam)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new PdmProcessOperationParam
            {
                Nid = Guid.NewGuid().ToString(),
                ProcessOpNid = ProcessOpNid,
                ProcessNid = ProcessNid,
                ParamLevel = 1,
                ParamCode = WaterParam,
                ParamName = "含水量",
                UpperValue = "200",
                LowerValue = "0",
                DevCategory = Category,
                IsDownload = 1,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<PdmProcessOperationParam>()
            .SetColumns(row => row.ProcessNid == ProcessNid)
            .SetColumns(row => row.ParamLevel == 1)
            .SetColumns(row => row.DevCategory == Category)
            .SetColumns(row => row.UpperValue == "200")
            .SetColumns(row => row.LowerValue == "0")
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureProbe(string probe)
    {
        var existing = db.Queryable<EamDev>().Where(row => row.DeleteFlag == 0 && row.DevCode == probe).Take(1).ToList().FirstOrDefault();
        if (existing is null)
        {
            existing = new EamDev
            {
                Nid = Guid.NewGuid().ToString(),
                DevCode = probe,
                DevStatus = "StandBy",
                DeleteFlag = 0,
            };
            db.Insertable(existing).ExecuteCommand();
        }

        if (!db.Queryable<EamLifeManagement>().Any(row => row.DeleteFlag == 0 && row.DevId == existing.Nid))
        {
            db.Insertable(new EamLifeManagement
            {
                Id = Guid.NewGuid().ToString(),
                DevId = existing.Nid,
                PartCode = probe,
                PartName = "试验探针",
                AlertLife = 20,
                LeftLife = 80,
                LifeUnit = "次",
                DeleteFlag = 0,
                ModifyTime = DateTime.Now,
            }).ExecuteCommand();
        }
    }

    private void EnsureEnv(string code)
    {
        if (db.Queryable<PrdEnvironment>().Any(row => row.DeleteFlag == 0 && row.EquipmentCode == code && row.ParamCode == "ENV2001"))
        {
            return;
        }

        db.Insertable(new PrdEnvironment
        {
            Nid = Guid.NewGuid().ToString(),
            EquipmentCode = code,
            ParamCode = "ENV2001",
            CollectValue = "25",
            CollectionTime = DateTime.Now,
            DeleteFlag = 0,
            ModifyTime = DateTime.Now,
        }).ExecuteCommand();
    }

    private static DateTime ParseTime(string? text)
    {
        return DateTime.TryParse(text, out var value) ? value : DateTime.Now;
    }

    private static double ParseDouble(string? text)
    {
        return double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : 0;
    }

    private static decimal? ParseDecimal(string? text)
    {
        return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : null;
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
