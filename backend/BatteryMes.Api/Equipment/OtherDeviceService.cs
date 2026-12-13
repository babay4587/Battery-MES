using System.Globalization;
using System.Text.Json;
using BatteryMes.Api;
using BatteryMes.Api.Auth;
using BatteryMes.Api.Data;
using SqlSugar;

namespace BatteryMes.Api.Equipment;

public sealed class OtherDeviceService(ISqlSugarClient db, ILogger<OtherDeviceService> logger)
{
    private const string Category = "CAT-OTH";
    private const string LineCode = "LINE1";
    private const string MaterialCode = "MAT-OTH";
    private const string RuleNid = "RULE-OTH";
    private const string CzRuleNid = "RULE-CZ-OTH";
    private const string SaleOrder = "SO-OTH";
    private const string JzGroup = "JZ-GROUP-OTH";

    public UserVerifyResp UserVerify(UserVerifyReq? para)
    {
        var resp = new UserVerifyResp();
        var equipResp = new EquipmentInfoResult { ResultFlag = true };
        try
        {
            if (para?.EquipmentInfo is null || para.EquipmentInfo.Count == 0)
            {
                equipResp.ResultFlag = false;
                equipResp.Message = "设备信息为空EquipmentInfo";
            }
            else
            {
                var equip = para.EquipmentInfo[0];
                if (string.IsNullOrEmpty(equip.EquipmentCode))
                {
                    equipResp.ResultFlag = false;
                    equipResp.Message = "设备编码为空EquipmentCode";
                }
                else
                {
                    equipResp.EquipmentCode = equip.EquipmentCode;
                    var dev = db.Queryable<EamDev>().Where(row => row.DeleteFlag == 0 && row.DevCode == equip.EquipmentCode).Take(1).ToList().FirstOrDefault();
                    if (dev is null)
                    {
                        equipResp.ResultFlag = false;
                        equipResp.Message = "MES未找到设备" + equip.EquipmentCode;
                    }
                    else
                    {
                        var user = db.Queryable<SysUser>().Where(row => row.LoginName == equip.EmployeeNo && row.IsEnabled == 1).Take(1).ToList().FirstOrDefault();
                        if (user is null || !PasswordHasher.Verify(equip.Password ?? "", user.PasswordHash))
                        {
                            equipResp.ResultFlag = false;
                            equipResp.Message = "MES未找到用户" + equip.EmployeeNo;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "UserVerify 失败");
            equipResp.ResultFlag = false;
            equipResp.Message = ex.Message;
        }

        resp.EquipmentInfo.Add(equipResp);
        WriteLog("UserVerify", para, resp, equipResp.EquipmentCode, equipResp.ResultFlag, equipResp.Message);
        return resp;
    }

    public GetBatteryInformationResp GetBatteryInformation(GetBatteryInformationReq? param)
    {
        var resp = new GetBatteryInformationResp();
        var equipmentInfo = new GetBatteryInformationRespEquipment
        {
            EquipmentCode = param?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode,
            ResultFlag = true,
            Message = "",
        };
        try
        {
            var equInfo = param?.EquipmentInfo?.FirstOrDefault() ?? throw new InvalidOperationException("未提供设备信息");
            var cellNos = (equInfo.SerialNos ?? []).Select(item => item.SerialNo).Where(item => !string.IsNullOrEmpty(item)).Select(item => item!).ToList();
            if (equInfo.RequestType == "0")
            {
                var cellInfos = db.Queryable<PrdWipCell>().Where(row => row.LotNo != null && cellNos.Contains(row.LotNo)).ToList();
                var cellLevels = db.Queryable<PdmSortingRuleResultCz>()
                    .Where(row => row.SortingType == 0 && row.DeleteFlag == 0 && row.CellNo != null && cellNos.Contains(row.CellNo))
                    .ToList();
                foreach (var item in cellInfos)
                {
                    var serial = new GetBatteryInformationRespSerial { SerialNo = item.LotNo };
                    if (item.CurrOperation == "SIZETES")
                    {
                        var cellLevel = cellLevels.FirstOrDefault(row => row.CellNo == item.LotNo);
                        serial.Result = cellLevel?.WcsLevel == "9" ? "OK" : "NG";
                        StampCollect(item.LotNo, field199: DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), field200: null);
                    }
                    else
                    {
                        serial.Result = item.IsOk == 1 ? "OK" : "NG";
                    }

                    equipmentInfo.SerialNos.Add(serial);
                }
            }
            else if (equInfo.RequestType is "1" or "2")
            {
                var sortingType = equInfo.RequestType == "1" ? 0 : 1;
                var sortingResults = db.Queryable<PdmSortingRuleResultCz>()
                    .Where(row => row.DeleteFlag == 0 && row.CellNo != null && cellNos.Contains(row.CellNo) && row.SortingType == sortingType)
                    .ToList();
                foreach (var item in cellNos)
                {
                    var sortingResult = sortingResults.FirstOrDefault(row => row.CellNo == item);
                    var serial = new GetBatteryInformationRespSerial { SerialNo = item, Result = "" };
                    if (sortingResult is not null)
                    {
                        serial.Result = sortingResult.WcsLevel;
                        if (equInfo.RequestType == "1")
                        {
                            db.Updateable<PdmSortingRuleResultCz>()
                                .SetColumns(row => row.RuleNid == "1")
                                .Where(row => row.Nid == sortingResult.Nid)
                                .ExecuteCommand();
                            StampCollect(item, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), null);
                        }
                        else
                        {
                            StampCollect(item, null, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                    }

                    equipmentInfo.SerialNos.Add(serial);
                }
            }

            resp.EquipmentInfo.Add(equipmentInfo);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "GetBatteryInformation 失败");
            equipmentInfo.ResultFlag = false;
            equipmentInfo.Message = ex.Message;
            if (resp.EquipmentInfo.Count == 0)
            {
                resp.EquipmentInfo.Add(equipmentInfo);
            }
        }

        WriteLog("GetBatteryInformation", param, resp, equipmentInfo.EquipmentCode, equipmentInfo.ResultFlag, equipmentInfo.Message);
        return resp;
    }

    public EmContainerResp GetContainerinfo(EmContainerReq? param)
    {
        var result = new EmContainerResp();
        try
        {
            if (param?.EquipmentInfo is null || param.EquipmentInfo.Count == 0)
            {
                result.EquipmentInfo.Add(new EmContainerRespEquipment { ResultFlag = false, Message = "参数不能为空，最少有1个托盘号" });
                WriteLog("GET_CONTAINER_INFO", param, result, null, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var containerList = param.EquipmentInfo.Select(item => item.Container).Where(item => !string.IsNullOrEmpty(item)).Select(item => item!).ToList();
            var since = DateTime.Now.AddMonths(-6);
            var productionList = db.Queryable<PrdContainerWip>()
                .Where(row => row.DeleteFlag == 0 && row.ContainerCode != null && containerList.Contains(row.ContainerCode) && row.Type == 1 && row.CreateTime >= since)
                .ToList();
            if (productionList.Count == 0)
            {
                result.EquipmentInfo.Add(new EmContainerRespEquipment { ResultFlag = false, Message = "托盘未找到绑定的在制品信息" });
                WriteLog("GET_CONTAINER_INFO", param, result, param.EquipmentInfo[0].EquipmentCode, false, result.EquipmentInfo[0].Message);
                return result;
            }

            var lotNoList = productionList.Select(row => row.LotNo).Where(row => !string.IsNullOrEmpty(row)).Select(row => row!).ToList();
            var cellLotNoList = db.Queryable<PrdWipCell>().Where(row => row.DeleteFlag == 0 && row.LotNo != null && lotNoList.Contains(row.LotNo)).ToList();
            var passSince = DateTime.Now.AddMonths(-3);
            var passCellLotNoList = db.Queryable<RpParamCollect>()
                .Where(row => row.OperationCode == "CELLSORTING" && row.LotNo != null && lotNoList.Contains(row.LotNo) && row.DeleteFlag == 0 && row.CreateTime > passSince)
                .ToList();
            var passBmCells = passCellLotNoList
                .Where(row => int.TryParse(row.Field72, out var flag) && flag > 0)
                .Select(row => row.LotNo)
                .Distinct()
                .ToList();
            var basContainer = db.Queryable<BasContainer>().Where(row => row.DeleteFlag == 0 && row.ContainerCode != null && containerList.Contains(row.ContainerCode)).ToList();

            foreach (var container in param.EquipmentInfo)
            {
                var bound = productionList.Where(row => row.ContainerCode == container.Container).ToList();
                var containerInfo = new EmContainerRespEquipment
                {
                    EquipmentCode = container.EquipmentCode,
                    Container = container.Container,
                    ContainerCount = basContainer.Where(row => row.ContainerCode == container.Container).Select(row => row.QuantityMax.ToString()).FirstOrDefault(),
                    Batch = "",
                };
                var realCell = bound.FirstOrDefault(row => row.RealFlag == 1)?.LotNo;
                var cell = cellLotNoList.FirstOrDefault(row => row.LotNo == realCell);
                if (cell is not null)
                {
                    containerInfo.OprSequenceNo = cell.IsRework == 1 && cell.ReworkStatus != "2" ? cell.ReturnOperation : cell.NextOperation;
                }

                var level = db.Queryable<PdmSortingRuleResultCz>()
                    .Where(row => row.DeleteFlag == 0 && row.CellNo == realCell)
                    .OrderByDescending(row => row.SortingType)
                    .Select(row => row.LevelName)
                    .Take(1)
                    .ToList()
                    .FirstOrDefault();
                containerInfo.Level = level ?? "";
                containerInfo.SerialNos = bound.Select(item =>
                {
                    var wip = cellLotNoList.FirstOrDefault(row => row.LotNo == item.LotNo);
                    return new EmContainerRespSerial
                    {
                        SerialNo = item.LotNo,
                        SlotID = item.Slot,
                        CounterfeitFlag = item.RealFlag == 1,
                        ProductType = wip?.IsB == 1 ? "B" : "A",
                        ResultFlag = wip?.IsOk == 1 ? "OK" : "NG",
                        IsEncapsulated = passBmCells.Contains(item.LotNo),
                    };
                }).ToList();
                containerInfo.ResultFlag = true;
                containerInfo.Message = "";
                result.EquipmentInfo.Add(containerInfo);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "GetContainerinfo 失败");
            result.EquipmentInfo.Add(new EmContainerRespEquipment { ResultFlag = false, Message = ex.ToString() });
        }

        WriteLog("GET_CONTAINER_INFO", param, result, param?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode, result.EquipmentInfo.All(item => item.ResultFlag), result.EquipmentInfo.LastOrDefault()?.Message);
        return result;
    }

    public EmSlurryTranResp SlurryTran(EmSlurryTranReq? param)
    {
        var result = new EmSlurryTranResp();
        var first = param?.EquipmentInfo?.FirstOrDefault();
        try
        {
            var rows = new List<PrdSlurryTran>();
            foreach (var equipment in param?.EquipmentInfo ?? [])
            {
                foreach (var item in equipment.TransferInfo ?? [])
                {
                    rows.Add(new PrdSlurryTran
                    {
                        Nid = Guid.NewGuid().ToString(),
                        EquipmentCode = equipment.EquipmentCode,
                        EmployeeNo = param?.EmployeeNo,
                        TransferFlag = item.TransferFlag,
                        FromTank = item.FromTank,
                        ToTank = item.ToTank,
                        RemainingQuantity = item.RemainingQuantity,
                        TransferQuantity = item.TransferQuantity,
                        CurrentQuantity = item.CurrentQuantity,
                        UomCode = item.UomCode,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        DeleteFlag = 0,
                        CreateTime = DateTime.Now,
                    });
                }
            }

            if (rows.Count > 0)
            {
                db.Insertable(rows).ExecuteCommand();
            }

            result.EquipmentInfo.Add(new EmSlurryTranRespEquipment
            {
                EquipmentCode = first?.EquipmentCode,
                ResultFlag = true,
                Message = "",
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "SlurryTran 失败");
            result.EquipmentInfo.Add(new EmSlurryTranRespEquipment
            {
                EquipmentCode = first?.EquipmentCode,
                ResultFlag = false,
                Message = ex.Message,
            });
        }

        WriteLog("SlurryTran", param, result, first?.EquipmentCode, result.EquipmentInfo.All(item => item.ResultFlag), result.EquipmentInfo.LastOrDefault()?.Message);
        return result;
    }

    public ModuleCodeCheckResp ModuleCodeCheck(ModuleCodeCheckReq? req)
    {
        var resp = new ModuleCodeCheckResp
        {
            EquipmentCode = req?.EquipCode,
            LotNo = req?.LotNo,
            CheckType = req?.CheckType,
            Message = "",
        };
        try
        {
            if (string.IsNullOrEmpty(req?.LotNo))
            {
                throw new InvalidOperationException("LotNo不能为空");
            }

            if (string.IsNullOrEmpty(req.CheckType))
            {
                throw new InvalidOperationException("CheckType不能为空");
            }

            var serial = db.Queryable<PrdNewSerialNo>().Where(row => row.DeleteFlag == 0 && row.LotNo == req.LotNo).Take(1).ToList().FirstOrDefault();
            var data = serial is null || string.IsNullOrEmpty(serial.ErpOrder)
                ? null
                : db.Queryable<PomSaleOrderControl>().Where(row => row.DeleteFlag == 0 && row.MesOrder == serial.ErpOrder).Take(1).ToList().FirstOrDefault();
            if (data is null)
            {
                throw new InvalidOperationException($"未找到配置信息{req.LotNo}");
            }

            if (req.CheckType == "0")
            {
                resp.CheckValue = data.ModuleHeatingFilm switch
                {
                    1 => "红色",
                    2 => "蓝色",
                    3 => "黑色",
                    _ => resp.CheckValue,
                };
            }

            if (req.CheckType == "1")
            {
                resp.CheckValue = data.ModuleCcs;
            }

            if (string.IsNullOrEmpty(resp.CheckValue))
            {
                throw new InvalidOperationException($"未找到配置信息{req.LotNo}");
            }

            resp.ResultFlag = true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "ModuleCodeCheck 失败");
            resp.Message = $"获取放错信息失败:{ex.Message}";
            resp.ResultFlag = false;
        }

        WriteLog("ModuleCodeCheck", req, resp, req?.EquipCode, resp.ResultFlag, resp.Message);
        return resp;
    }

    public BatteryCapacityRuleResp BatteryCapacityRuleGet(EquipmentInfoReq? para)
    {
        var resp = new BatteryCapacityRuleResp();
        var equipmentInfoResp = new BatteryCapacityRuleEquipment
        {
            EquipmentCode = para?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode,
            ResultFlag = true,
        };
        var rules = db.Queryable<PdmSortingRule>().Where(row => row.DeleteFlag == 0 && row.Status == 1).ToList();
        if (rules.Count == 0)
        {
            equipmentInfoResp.Message = "当前不存在激活状态的分选规则";
        }

        var ids = rules.Select(row => row.RuleNid).ToList();
        var levels = ids.Count == 0
            ? []
            : db.Queryable<PdmSortingRuleLevel>().Where(row => row.DeleteFlag == 0 && row.RuleNid != null && ids.Contains(row.RuleNid)).ToList();
        foreach (var rule in rules)
        {
            var currLevels = levels.Where(row => row.RuleNid == rule.RuleNid).ToList();
            if (currLevels.Count == 0)
            {
                continue;
            }

            equipmentInfoResp.RuleInfo.Add(new SortingRuleInfo
            {
                RuleID = rule.RuleType ?? "",
                RuleName = rule.RuleTypeName,
                Battery_Code = rule.BatteryType ?? "",
                Variable_Y = string.IsNullOrEmpty(rule.VariableY) ? "0" : rule.VariableY,
                LevelInfo = currLevels.Select(level => new SortingLevelInfo
                {
                    LevelName = level.LevelName,
                    Order = string.IsNullOrEmpty(level.Inx) ? "1" : level.Inx,
                    PathID = level.PathId ?? "",
                    Parameter_Code1 = level.ParamterCode1,
                    Operater1 = level.Operater1,
                    Parameter_Value1 = level.ParamterValue1,
                    Parameter_Code2 = level.ParamterCode2,
                    Operater2 = level.Operater2,
                    Parameter_Value2 = level.ParamterValue2,
                    Parameter_Code3 = level.ParamterCode3,
                    Operater3 = level.Operater3,
                    Parameter_Value3 = level.ParamterValue3,
                    Parameter_Code4 = level.ParamterCode4,
                    Operater4 = level.Operater4,
                    Parameter_Value4 = level.ParamterValue4,
                    Parameter_Code5 = level.ParamterCode5,
                    Operater5 = level.Operater5,
                    Parameter_Value5 = level.ParamterValue5,
                }).ToList(),
            });
        }

        resp.EquipmentInfo.Add(equipmentInfoResp);
        WriteLog("GetCapacityRule", para, resp, equipmentInfoResp.EquipmentCode, true, equipmentInfoResp.Message);
        return resp;
    }

    public EqReasonCodeResp EQReasonCode(EquipmentInfoReq? para)
    {
        var resp = new EqReasonCodeResp();
        var equipmentCode = "";
        try
        {
            foreach (var item in para?.EquipmentInfo ?? [])
            {
                equipmentCode = item.EquipmentCode ?? "";
                var equi = new EqReasonCodeEquipment();
                var dev = db.Queryable<EamDev>().Where(row => row.DevCode == item.EquipmentCode && row.DeleteFlag == 0).Take(1).ToList().FirstOrDefault();
                if (dev is null)
                {
                    throw new InvalidOperationException("当前设备未维护到MES.");
                }

                var parents = db.Queryable<EamOeeLossCode>()
                    .Where(row => row.DeleteFlag == 0 && row.DevCategoryId == dev.DevCategoryId && row.LossLevel == 3)
                    .ToList();
                var children = db.Queryable<EamOeeLossCode>()
                    .Where(row => row.DeleteFlag == 0 && row.DevCategoryId == dev.DevCategoryId && row.LossLevel == 4)
                    .ToList();
                var list = children
                    .Select(child =>
                    {
                        var parent = parents.FirstOrDefault(row => row.LossCode == child.SuperLossCode);
                        return parent is null
                            ? null
                            : new EqReasonCodeItem
                            {
                                EquipmentStatusID = $"{child.SuperLossCode}|{parent.LossName}",
                                ReasonCode = child.LossCode,
                                Description = child.LossName,
                            };
                    })
                    .Where(row => row is not null)
                    .Select(row => row!)
                    .ToList();
                if (list.Count == 0)
                {
                    var level1 = db.Queryable<EamOeeLossCode>().Where(row => row.DeleteFlag == 0 && row.LossLevel == 1).ToList();
                    var level2 = db.Queryable<EamOeeLossCode>().Where(row => row.DeleteFlag == 0 && row.LossLevel == 2).ToList();
                    list = level2
                        .Select(child =>
                        {
                            var parent = level1.FirstOrDefault(row => row.LossCode == child.SuperLossCode);
                            return parent is null
                                ? null
                                : new EqReasonCodeItem
                                {
                                    EquipmentStatusID = $"{child.SuperLossCode}|{parent.LossName}",
                                    ReasonCode = child.LossCode,
                                    Description = child.LossName,
                                };
                        })
                        .Where(row => row is not null)
                        .Select(row => row!)
                        .ToList();
                }

                equi.EquipmentCode = item.EquipmentCode;
                equi.ResultFlag = true;
                equi.EquipmentStatusList = list;
                resp.EquipmentInfo.Add(equi);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "EQReasonCode 失败");
            resp.EquipmentInfo.Add(new EqReasonCodeEquipment
            {
                EquipmentCode = equipmentCode,
                ResultFlag = false,
                Message = ex.Message,
            });
        }

        WriteLog("GET_REASON_FLAG", para, resp, equipmentCode, resp.EquipmentInfo.All(item => item.ResultFlag), resp.EquipmentInfo.LastOrDefault()?.Message);
        return resp;
    }

    public DeviceReturnResult RefreshStoringData(StoringDataReq? para)
    {
        var res = new DeviceReturnResult();
        try
        {
            var configParams = db.Queryable<RpParamConfigDetail>().Where(row => row.OperationCode == "CELLSORTING" && row.DeleteFlag == 0).ToList();
            foreach (var cell in para?.CELL_NO ?? [])
            {
                var paramCollect = db.Queryable<RpParamCollect>()
                    .Where(row => row.DeleteFlag == 0 && row.LotNo == cell && row.OperationCode == "CELLSORTING")
                    .Take(1)
                    .ToList()
                    .FirstOrDefault();
                if (paramCollect is null)
                {
                    continue;
                }

                var rules = db.Queryable<PdmSortingRuleCz>()
                    .Where(row => row.DeleteFlag == 0 && row.SortingType == 0 && row.LineCode == paramCollect.Line && row.CellModel == paramCollect.MaterialCode)
                    .ToList();
                var ruleIds = rules.Select(row => row.RuleNid).ToList();
                var sortingConfig = ruleIds.Count == 0
                    ? []
                    : db.Queryable<PdmSortingRuleDetailCz>().Where(row => row.DeleteFlag == 0 && row.RuleNid != null && ruleIds.Contains(row.RuleNid)).ToList();
                var sortingOrder = db.Queryable<SystemCfgDetail>()
                    .Where(row => row.DeleteFlag == 0 && row.ConfigKey == "AdvanceSortingOrder")
                    .OrderBy(row => row.CfgDetailValue1)
                    .ToList()
                    .Select(row => row.CfgDetailValue2)
                    .Where(row => !string.IsNullOrEmpty(row))
                    .Select(row => row!)
                    .ToList();
                if (sortingOrder.Count == 0)
                {
                    sortingOrder = sortingConfig.Select(row => row.WcsLevel).Where(row => !string.IsNullOrEmpty(row)).Select(row => row!).Distinct().ToList();
                }

                var notParam = "";
                List<PdmSortingRuleResultCz>? matched = null;
                foreach (var sn in sortingOrder)
                {
                    var allParamLists = sortingConfig.Where(row => row.WcsLevel == sn).ToList();
                    var missing = allParamLists.FirstOrDefault(cfg => string.IsNullOrEmpty(ReadCollect(paramCollect, FieldOf(configParams, cfg.ParamterCode))));
                    if (missing is not null)
                    {
                        matched =
                        [
                            ResultRow(paramCollect.LotNo, "7", "null", $"{missing.ParamterCode}/{FieldOf(configParams, missing.ParamterCode)}", 1, notParam),
                        ];
                        break;
                    }

                    short verifyResult = 1;
                    var okParamLists = sortingConfig.Where(row => row.WcsLevel == sn && row.StandardValues == 1 && string.IsNullOrEmpty(row.SortingGroup)).ToList();
                    foreach (var okParamCfg in okParamLists)
                    {
                        verifyResult = MatchParam(paramCollect, configParams, okParamCfg);
                        if (verifyResult == 0)
                        {
                            notParam += $"{sn}:{okParamCfg.ParamterCode}; ";
                            break;
                        }
                    }

                    if (verifyResult == 0)
                    {
                        continue;
                    }

                    var ngParamLists = sortingConfig.Where(row => row.WcsLevel == sn && row.StandardValues == 0 && string.IsNullOrEmpty(row.SortingGroup)).ToList();
                    var ngHit = false;
                    foreach (var ngParamCfg in ngParamLists)
                    {
                        verifyResult = MatchParam(paramCollect, configParams, ngParamCfg);
                        if (verifyResult == 0)
                        {
                            matched = [ResultRow(paramCollect.LotNo, ngParamCfg.WcsLevel, ngParamCfg.LevelName, $"{ngParamCfg.ParamterCode}/{FieldOf(configParams, ngParamCfg.ParamterCode)}", 0, notParam)];
                            ngHit = true;
                            break;
                        }

                        notParam += $"{sn}_NG:{ngParamCfg.ParamterCode}; ";
                    }

                    if (ngHit)
                    {
                        break;
                    }

                    var groupHit = false;
                    foreach (var group in sortingConfig.Where(row => row.WcsLevel == sn && !string.IsNullOrEmpty(row.SortingGroup)).GroupBy(row => row.SortingGroup))
                    {
                        var nowLevel = true;
                        foreach (var groupParamCfg in group)
                        {
                            verifyResult = MatchParam(paramCollect, configParams, groupParamCfg);
                            nowLevel = verifyResult == groupParamCfg.StandardValues;
                            if (!nowLevel)
                            {
                                notParam += $"{sn}:{groupParamCfg.ParamterCode}; ";
                                break;
                            }
                        }

                        if (nowLevel)
                        {
                            matched = [ResultRow(paramCollect.LotNo, group.First().WcsLevel, group.First().LevelName, group.Key, 3, notParam)];
                            groupHit = true;
                            break;
                        }
                    }

                    if (groupHit)
                    {
                        break;
                    }

                    if (okParamLists.Count > 0 && ngParamLists.Count == 0 && sortingConfig.All(row => row.WcsLevel != sn || string.IsNullOrEmpty(row.SortingGroup)))
                    {
                        matched = [ResultRow(paramCollect.LotNo, okParamLists[0].WcsLevel, okParamLists[0].LevelName, "", 1, notParam)];
                        break;
                    }
                }

                matched ??= [ResultRow(paramCollect.LotNo, "8", "/", "", 0, notParam)];
                db.Updateable<PdmSortingRuleResultCz>()
                    .SetColumns(row => row.DeleteFlag == 1)
                    .Where(row => row.CellNo == paramCollect.LotNo && row.SortingType == 0)
                    .ExecuteCommand();
                db.Insertable(matched).ExecuteCommand();
                db.Updateable<RpParamCollect>()
                    .SetColumns(row => row.Field73 == matched[0].LevelName)
                    .Where(row => row.Id == paramCollect.Id)
                    .ExecuteCommand();
            }

            res.successed = true;
            res.Message = "";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RefreshStoringData 失败");
            res.successed = false;
            res.Message = ex.Message;
        }

        WriteLog("RefreshStoringData", para, res, null, res.successed, res.Message);
        return res;
    }

    public DeviceReturnResult AddStoringData(StoringDataReq? para)
    {
        var res = new DeviceReturnResult();
        var now = DateTime.Now;
        try
        {
            var configParams = db.Queryable<RpParamConfigDetail>().Where(row => row.DeleteFlag == 0 && row.OperationCode == "CELLSORTING").ToList();
            var cells = para?.CELL_NO ?? [];
            var productTime = para?.PRODUCT_TIME ?? DateTime.MinValue;
            var cellParams = db.Queryable<PrdParaCell>()
                .Where(row => row.LotNo != null && cells.Contains(row.LotNo) && row.CreateTime > productTime)
                .ToList();
            var groups = cellParams
                .Select(row => new { row.LotNo, row.OperationCode })
                .Distinct()
                .ToList();
            foreach (var param in groups)
            {
                var paramCollect = db.Queryable<RpParamCollect>()
                    .Where(row => row.DeleteFlag == 0 && row.LotNo == param.LotNo && row.OperationCode == "CELLSORTING")
                    .Take(1)
                    .ToList()
                    .FirstOrDefault();
                if (paramCollect is null)
                {
                    paramCollect = new RpParamCollect
                    {
                        Id = "",
                        Line = LineCode,
                        MaterialCode = MaterialCode,
                        CreateTime = now,
                        LotNo = param.LotNo,
                        OperationCode = "CELLSORTING",
                        DeleteFlag = 0,
                    };
                }

                foreach (var item in cellParams.Where(row => row.LotNo == param.LotNo && row.OperationCode == param.OperationCode))
                {
                    var field = FieldOf(configParams, item.ParamCode);
                    WriteCollect(paramCollect, field, item.CollectValue);
                }

                ComputeK(paramCollect);
                paramCollect.GradingCount = db.Queryable<PrdWipPassCell>()
                    .Count(row => row.DeleteFlag == 0 && row.LotNo == param.LotNo && row.CurrOperation == "GRADING" && row.OperationStatus == 2 && row.CreateTime > DateTime.Now.AddDays(-20));
                paramCollect.AdjuocvCount = db.Queryable<PrdWipPassCell>()
                    .Count(row => row.DeleteFlag == 0 && row.LotNo == param.LotNo && row.CurrOperation == "ADJUOCV" && row.OperationStatus == 2 && row.CreateTime > DateTime.Now.AddDays(-20));
                ComputeGrading(paramCollect);

                if (string.IsNullOrEmpty(paramCollect.Id))
                {
                    paramCollect.Id = Guid.NewGuid().ToString();
                    db.Insertable(paramCollect).ExecuteCommand();
                }
                else
                {
                    db.Updateable(paramCollect).ExecuteCommand();
                }
            }

            res.successed = true;
            res.Message = "";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "AddStoringData 失败");
            res.successed = false;
            res.Message = ex.Message;
        }

        WriteLog("AddStoringData", para, res, null, res.successed, res.Message);
        return res;
    }

    public DeviceReturnResult SupplementaryCellTraceData(string? date)
    {
        var res = new DeviceReturnResult();
        try
        {
            var cutoff = DateTime.TryParse(date, out var parsed) ? parsed : DateTime.Now.AddDays(1);
            var data = db.Queryable<MessageInMesEc>()
                .Where(row => row.MessageType == "MoveOut" && row.DoStatus == 1 && row.ReceiveTime < cutoff)
                .ToList();
            var written = 0;
            foreach (var item in data)
            {
                if (string.IsNullOrEmpty(item.Content))
                {
                    continue;
                }

                MoveOutRequest? equipResp;
                try
                {
                    equipResp = JsonSerializer.Deserialize<MoveOutRequest>(item.Content, HeartbeatJson.Options);
                }
                catch (JsonException)
                {
                    continue;
                }

                var req = equipResp?.EquipmentInfo?.FirstOrDefault();
                if (req is null)
                {
                    continue;
                }

                var now = DateTime.Now;
                foreach (var op in req.Outputs ?? [])
                {
                    if (op.MatchingInfo is null || op.MatchingInfo.Count == 0)
                    {
                        continue;
                    }

                    var lotNo1 = op.SerialNo;
                    var cellNo = op.MatchingInfo[0].SerialNo?.Trim() ?? "";
                    var group = db.Queryable<PrdWipJz>().Where(row => row.DeleteFlag == 0 && row.LotNo == lotNo1).Select(row => row.Group1).Take(1).ToList().FirstOrDefault();
                    var wipListAll = string.IsNullOrEmpty(group)
                        ? []
                        : db.Queryable<PrdWipJz>().Where(row => row.DeleteFlag == 0 && row.Group1 == group).ToList();
                    var traces = new List<PrdTraceCell>();
                    foreach (var wipJz in wipListAll)
                    {
                        db.Updateable<PrdWipJz>()
                            .SetColumns(row => row.CellLotNo == cellNo)
                            .SetColumns(row => row.ModifyTime == now)
                            .Where(row => row.Nid == wipJz.Nid)
                            .ExecuteCommand();
                        traces.Add(new PrdTraceCell
                        {
                            Nid = Guid.NewGuid().ToString(),
                            ParentLotNo = wipJz.LotNo,
                            ParentMaterialCode = wipJz.MaterialCode,
                            LotNo = cellNo,
                            LotMaterialCode = MaterialCode,
                            OperationCode = "PLAWELD",
                            OrderNo = "ORDER_NO",
                            EquipmentCode = req.EquipmentCode,
                            DeleteFlag = 0,
                            CreateBy = req.EmployeeNo,
                            CreateTime = now,
                        });
                    }

                    if (traces.Count > 0)
                    {
                        db.Insertable(traces).ExecuteCommand();
                        written += traces.Count;
                    }
                }

                db.Updateable<MessageInMesEc>()
                    .SetColumns(row => row.DoStatus == 4)
                    .Where(row => row.Nid == item.Nid)
                    .ExecuteCommand();
            }

            res.successed = true;
            res.Message = written.ToString();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "SupplementaryCellTraceData 失败");
            res.successed = false;
            res.Message = ex.Message;
        }

        WriteLog("SupplementaryCellTraceData", date, res, null, res.successed, res.Message);
        return res;
    }

    public ReprintBarcodeResp ReprintBarcode(ReprintBarcodeReq? req)
    {
        var resp = new ReprintBarcodeResp();
        var info = req?.EquipmentInfo?.FirstOrDefault();
        var respInfo = new EquipmentInfoResult { EquipmentCode = info?.EquipmentCode };
        try
        {
            db.Insertable(new ReprintBarCode
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = info?.EquipmentCode,
                LotNo = info?.BarcodeSN,
                CreateBy = info?.EmployeeNo,
                DeleteFlag = 0,
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
            respInfo.ResultFlag = true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "ReprintBarcode 失败");
            respInfo.ResultFlag = false;
            respInfo.Message = ex.Message;
        }

        resp.EquipmentInfo.Add(respInfo);
        WriteLog("ReprintBarcode", req, resp, info?.EquipmentCode, respInfo.ResultFlag, respInfo.Message);
        return resp;
    }

    public object SeedOther(string? equipmentCode, string? serialNo, string? container, string? employeeNo, string? password, string? moduleNo)
    {
        var code = RequireCode(equipmentCode);
        var lot = string.IsNullOrWhiteSpace(serialNo) ? "CELL-OTH-01" : serialNo.Trim();
        var tray = string.IsNullOrWhiteSpace(container) ? "TRAY-OTH-01" : container.Trim();
        var employee = string.IsNullOrWhiteSpace(employeeNo) ? "E001" : employeeNo.Trim();
        var pwd = string.IsNullOrWhiteSpace(password) ? "Operator@123" : password;
        var module = string.IsNullOrWhiteSpace(moduleNo) ? "MODULE-OTH-01" : moduleNo.Trim();
        EnsureDev(code);
        EnsureUser(employee, pwd);
        EnsureWip(lot);
        EnsureContainer(tray, lot);
        EnsureCollect(lot);
        EnsurePara(lot);
        EnsureSorting();
        EnsureSortingResult(lot);
        EnsureCapacityRule();
        EnsureLossCodes();
        EnsureModule(module);
        EnsureTrace(code, lot);
        return new { message = "已放设备、操作工、托盘、电芯、分选参数、分选规则、停机原因、模组防错和追溯补录数据。其它报文都可以接着发。" };
    }

    public object? TrySnapshot(string? equipmentCode, string? topic)
    {
        var code = equipmentCode?.Trim() ?? "";
        return topic switch
        {
            "user-verify" => new { users = db.Queryable<SysUser>().Where(row => row.LoginName == "E001").Take(4).ToList().Select(row => new { row.LoginName, row.DisplayName, row.IsEnabled }) },
            "get-battery" or "refresh-storing" => new { results = db.Queryable<PdmSortingRuleResultCz>().Where(row => row.DeleteFlag == 0).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "get-container" => new { trays = db.Queryable<PrdContainerWip>().Where(row => row.DeleteFlag == 0 && row.Type == 1).Take(8).ToList() },
            "slurry-tran" => new { rows = db.Queryable<PrdSlurryTran>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "module-code" => new { serial = db.Queryable<PrdNewSerialNo>().Where(row => row.DeleteFlag == 0).Take(8).ToList(), control = db.Queryable<PomSaleOrderControl>().Where(row => row.DeleteFlag == 0).Take(4).ToList() },
            "capacity-rule" => new { rules = db.Queryable<PdmSortingRule>().Where(row => row.DeleteFlag == 0).Take(8).ToList() },
            "eq-reason" => new { codes = db.Queryable<EamOeeLossCode>().Where(row => row.DeleteFlag == 0).Take(12).ToList() },
            "add-storing" => new { collect = db.Queryable<RpParamCollect>().Where(row => row.DeleteFlag == 0 && row.OperationCode == "CELLSORTING").Take(8).ToList() },
            "trace-data" => new { traces = db.Queryable<PrdTraceCell>().Where(row => row.DeleteFlag == 0).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "reprint-barcode" => new { rows = db.Queryable<ReprintBarCode>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            _ => null,
        };
    }

    private void StampCollect(string? lotNo, string? field199, string? field200)
    {
        var since = DateTime.Now.AddMonths(-2);
        var rows = db.Queryable<RpParamCollect>()
            .Where(row => row.LotNo == lotNo && row.OperationCode == "CELLSORTING" && row.CreateTime > since)
            .ToList();
        foreach (var row in rows)
        {
            var update = db.Updateable<RpParamCollect>().SetColumns(item => item.ModifyTime == DateTime.Now);
            if (!string.IsNullOrEmpty(field199))
            {
                update = update.SetColumns(item => item.Field199 == field199);
            }

            if (!string.IsNullOrEmpty(field200))
            {
                update = update.SetColumns(item => item.Field200 == field200);
            }

            update.Where(item => item.Id == row.Id).ExecuteCommand();
        }
    }

    private static string? FieldOf(List<RpParamConfigDetail> config, string? paramCode)
    {
        return config.FirstOrDefault(row => row.ParamCode == paramCode)?.Field;
    }

    private static string? ReadCollect(RpParamCollect collect, string? field)
    {
        return field switch
        {
            "OCV2_VOLTAGE" => collect.Ocv2Voltage?.ToString(CultureInfo.InvariantCulture),
            "OCV2_TIME" => collect.Ocv2Time?.ToString("yyyy-MM-dd HH:mm:ss"),
            "OCV3_VOLTAGE" => collect.Ocv3Voltage?.ToString(CultureInfo.InvariantCulture),
            "OCV3_TIME" => collect.Ocv3Time?.ToString("yyyy-MM-dd HH:mm:ss"),
            "OCV4_VOLTAGE" => collect.Ocv4Voltage?.ToString(CultureInfo.InvariantCulture),
            "OCV4_TIME" => collect.Ocv4Time?.ToString("yyyy-MM-dd HH:mm:ss"),
            "K_VALUE" => collect.KValue?.ToString(CultureInfo.InvariantCulture),
            "FIELD72" => collect.Field72,
            "FIELD73" => collect.Field73,
            "FIELD199" => collect.Field199,
            "FIELD200" => collect.Field200,
            "GRADING2001" => collect.GradingCapacity?.ToString(CultureInfo.InvariantCulture),
            "GRADING2002" => collect.GradingEndCapacity?.ToString(CultureInfo.InvariantCulture),
            _ => null,
        };
    }

    private static void WriteCollect(RpParamCollect collect, string? field, string? value)
    {
        switch (field)
        {
            case "OCV2_VOLTAGE":
                collect.Ocv2Voltage = ParseDecimal(value);
                break;
            case "OCV2_TIME":
                collect.Ocv2Time = ParseTime(value);
                break;
            case "OCV3_VOLTAGE":
                collect.Ocv3Voltage = ParseDecimal(value);
                break;
            case "OCV3_TIME":
                collect.Ocv3Time = ParseTime(value);
                break;
            case "OCV4_VOLTAGE":
                collect.Ocv4Voltage = ParseDecimal(value);
                break;
            case "OCV4_TIME":
                collect.Ocv4Time = ParseTime(value);
                break;
            case "K_VALUE":
                collect.KValue = ParseDecimal(value);
                break;
            case "FIELD72":
                collect.Field72 = value;
                break;
            case "GRADING3036":
                collect.Grading3036 = ParseDecimal(value);
                break;
            case "GRADING3045":
                collect.Grading3045 = ParseDecimal(value);
                break;
            case "GRADING3054":
                collect.Grading3054 = ParseDecimal(value);
                break;
            case "GRADING3063":
                collect.Grading3063 = ParseDecimal(value);
                break;
            case "GRADING3072":
                collect.Grading3072 = ParseDecimal(value);
                break;
        }
    }

    private void ComputeK(RpParamCollect collect)
    {
        var kValue = 0d;
        if (collect.Ocv3Voltage is not null)
        {
            if (collect.Ocv4Voltage is not null && collect.Ocv3Time is not null && collect.Ocv4Time is not null)
            {
                var hours = (collect.Ocv3Time.Value - collect.Ocv4Time.Value).TotalHours;
                if (hours != 0)
                {
                    kValue = Math.Round(((double)collect.Ocv4Voltage.Value - (double)collect.Ocv3Voltage.Value) / hours, 6);
                }

                UpsertK(collect.LotNo, collect.Ocv4Voltage, collect.Ocv4Time, collect.Ocv3Voltage, collect.Ocv3Time, kValue);
            }
            else if (collect.Ocv2Voltage is not null && collect.Ocv3Time is not null && collect.Ocv2Time is not null)
            {
                var hours = (collect.Ocv3Time.Value - collect.Ocv2Time.Value).TotalHours;
                if (hours != 0)
                {
                    kValue = Math.Round(((double)collect.Ocv2Voltage.Value - (double)collect.Ocv3Voltage.Value) / hours, 6);
                }

                UpsertK(collect.LotNo, collect.Ocv2Voltage, collect.Ocv2Time, collect.Ocv3Voltage, collect.Ocv3Time, kValue);
            }
        }

        collect.KValue = (decimal)Math.Abs(kValue);
        collect.KOk = "OK";
    }

    private void UpsertK(string? lotNo, decimal? v1, DateTime? v1Time, decimal? v2, DateTime? v2Time, double kValue)
    {
        var existing = db.Queryable<PrdCellKValue>().Where(row => row.DeleteFlag == 0 && row.LotNo == lotNo).Take(1).ToList().FirstOrDefault();
        if (existing is not null)
        {
            db.Updateable<PrdCellKValue>().SetColumns(row => row.DeleteFlag == 1).Where(row => row.Nid == existing.Nid).ExecuteCommand();
        }

        db.Insertable(new PrdCellKValue
        {
            Nid = Guid.NewGuid().ToString(),
            LotNo = lotNo,
            V1 = v1,
            V1Time = v1Time,
            V2 = v2,
            V2Time = v2Time,
            KValue = (decimal)Math.Abs(kValue),
            DeleteFlag = 0,
            CreateTime = DateTime.Now,
        }).ExecuteCommand();
    }

    private static void ComputeGrading(RpParamCollect collect)
    {
        if (collect.Grading3063 is not null)
        {
            collect.GradingCapacity = (collect.Grading3054 ?? 0) + collect.Grading3063;
        }
        else if (collect.Grading3036 is not null && collect.Grading3045 is not null)
        {
            collect.GradingCapacity = collect.Grading3036 + collect.Grading3045;
        }

        collect.GradingEndCapacity = collect.Grading3072 ?? collect.Grading3054;
    }

    private static short MatchParam(RpParamCollect collect, List<RpParamConfigDetail> config, PdmSortingRuleDetailCz cfg)
    {
        var value = ReadCollect(collect, FieldOf(config, cfg.ParamterCode));
        if (cfg.ParamterClass == 1)
        {
            var cellValue = ParseDecimal(value) ?? 0;
            short verifyResult = 1;
            if (cfg.ParamterUpper is not null)
            {
                verifyResult = cfg.UpperCompareChar switch
                {
                    "<" => (short)(cellValue < cfg.ParamterUpper ? 1 : 0),
                    "≤" => (short)(cellValue <= cfg.ParamterUpper ? 1 : 0),
                    _ => verifyResult,
                };
            }

            if (verifyResult == 1 && cfg.ParamterLower is not null)
            {
                verifyResult = cfg.LowerCompareChar switch
                {
                    ">" => (short)(cellValue > cfg.ParamterLower ? 1 : 0),
                    "≥" => (short)(cellValue >= cfg.ParamterLower ? 1 : 0),
                    _ => verifyResult,
                };
            }

            return verifyResult;
        }

        return (short)(value == "OK" ? 1 : 0);
    }

    private static PdmSortingRuleResultCz ResultRow(string? cell, string? wcs, string? level, string? param, int result, string notParam)
    {
        return new PdmSortingRuleResultCz
        {
            Nid = Guid.NewGuid().ToString(),
            RuleNid = "",
            DetailNid = "",
            SortingType = 0,
            CellNo = cell,
            WcsLevel = wcs,
            LevelName = level,
            ParamterCode = param,
            CollectValue = "",
            Result = result,
            NotParam = notParam,
            DeleteFlag = 0,
            CreateTime = DateTime.Now,
        };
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
                Operation = "OP20",
                Line = LineCode,
                DevCategoryId = Category,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<EamDev>()
            .SetColumns(row => row.DevCategoryId == Category)
            .SetColumns(row => row.Line == LineCode)
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureUser(string employee, string password)
    {
        var existing = db.Queryable<SysUser>().Where(row => row.LoginName == employee).Take(1).ToList().FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new SysUser
            {
                UserId = "user-" + employee,
                LoginName = employee,
                DisplayName = "试验操作工",
                PasswordHash = PasswordHasher.Hash(password),
                IsEnabled = 1,
                CreateOn = DateTime.Now,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<SysUser>()
            .SetColumns(row => row.PasswordHash == PasswordHasher.Hash(password))
            .SetColumns(row => row.IsEnabled == 1)
            .Where(row => row.UserId == existing.UserId)
            .ExecuteCommand();
    }

    private void EnsureWip(string lot)
    {
        var existing = db.Queryable<PrdWipCell>().Where(row => row.DeleteFlag == 0 && row.LotNo == lot).Take(1).ToList().FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new PrdWipCell
            {
                Nid = Guid.NewGuid().ToString(),
                LotNo = lot,
                OrderNo = "MO-OTH",
                MaterialCode = MaterialCode,
                CurrOperation = "OP20",
                NextOperation = "OP30",
                OperationStatus = 1,
                WipStatus = 1,
                IsOk = 1,
                IsB = 0,
                DeleteFlag = 0,
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<PrdWipCell>()
            .SetColumns(row => row.IsOk == 1)
            .SetColumns(row => row.NextOperation == "OP30")
            .SetColumns(row => row.CurrOperation == "OP20")
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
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
                OrderNo = "MO-OTH",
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
                .SetColumns(row => row.RealFlag == 1)
                .SetColumns(row => row.CreateTime == DateTime.Now)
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
                Line = LineCode,
                MaterialCode = MaterialCode,
                Ocv2Voltage = 3.32m,
                Ocv2Time = DateTime.Now.AddHours(-6),
                Ocv3Voltage = 3.30m,
                Ocv3Time = DateTime.Now.AddHours(-4),
                Ocv4Voltage = 3.28m,
                Ocv4Time = ocv4Time,
                Field72 = "1",
                DeleteFlag = 0,
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<RpParamCollect>()
            .SetColumns(row => row.Line == LineCode)
            .SetColumns(row => row.MaterialCode == MaterialCode)
            .SetColumns(row => row.Ocv4Voltage == 3.28m)
            .SetColumns(row => row.Ocv4Time == ocv4Time)
            .SetColumns(row => row.Field72 == "1")
            .Where(row => row.Id == existing.Id)
            .ExecuteCommand();
    }

    private void EnsurePara(string lot)
    {
        var rows = new (string Code, string Value)[]
        {
            ("FOURTIR2001", "3.28"),
            ("FOURTIR3002", DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss")),
            ("SECONIR2001", "3.32"),
            ("SECONIR3002", DateTime.Now.AddHours(-6).ToString("yyyy-MM-dd HH:mm:ss")),
            ("THIRDIR2001", "3.30"),
            ("THIRDIR3016", DateTime.Now.AddHours(-4).ToString("yyyy-MM-dd HH:mm:ss")),
            ("GRADING3036", "10"),
            ("GRADING3045", "11"),
            ("GRADING3054", "12"),
            ("GRADING3063", "13"),
            ("GRADING3072", "14"),
        };
        foreach (var (code, value) in rows)
        {
            var existing = db.Queryable<PrdParaCell>()
                .Where(row => row.DeleteFlag == 0 && row.LotNo == lot && row.ParamCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (existing is null)
            {
                db.Insertable(new PrdParaCell
                {
                    Nid = Guid.NewGuid().ToString(),
                    LotNo = lot,
                    OperationCode = "CELLSORTING",
                    ParamCode = code,
                    CollectValue = value,
                    DeleteFlag = 0,
                    CreateTime = DateTime.Now,
                }).ExecuteCommand();
            }
            else
            {
                db.Updateable<PrdParaCell>()
                    .SetColumns(row => row.CollectValue == value)
                    .SetColumns(row => row.CreateTime == DateTime.Now)
                    .Where(row => row.Nid == existing.Nid)
                    .ExecuteCommand();
            }
        }
    }

    private void EnsureSortingResult(string lot)
    {
        var existing = db.Queryable<PdmSortingRuleResultCz>()
            .Where(row => row.DeleteFlag == 0 && row.CellNo == lot && row.SortingType == 0)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (existing is not null)
        {
            db.Updateable<PdmSortingRuleResultCz>()
                .SetColumns(row => row.WcsLevel == "9")
                .SetColumns(row => row.LevelName == "A1")
                .Where(row => row.Nid == existing.Nid)
                .ExecuteCommand();
            return;
        }

        db.Insertable(ResultRow(lot, "9", "A1", "FOURTIR2001/OCV4_VOLTAGE", 1, "")).ExecuteCommand();
    }

    private void EnsureSorting()
    {
        if (!db.Queryable<PdmSortingRuleCz>().Any(row => row.RuleNid == CzRuleNid))
        {
            db.Insertable(new PdmSortingRuleCz
            {
                RuleNid = CzRuleNid,
                SortingType = 0,
                LineCode = LineCode,
                CellModel = MaterialCode,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        if (!db.Queryable<PdmSortingRuleDetailCz>().Any(row => row.RuleNid == CzRuleNid && row.DeleteFlag == 0))
        {
            db.Insertable(new PdmSortingRuleDetailCz
            {
                Nid = Guid.NewGuid().ToString(),
                RuleNid = CzRuleNid,
                WcsLevel = "9",
                LevelName = "A1",
                ParamterCode = "FOURTIR2001",
                ParamterClass = 1,
                ParamterUpper = 3.40m,
                ParamterLower = 3.20m,
                UpperCompareChar = "≤",
                LowerCompareChar = "≥",
                StandardValues = 1,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        if (!db.Queryable<SystemCfgDetail>().Any(row => row.DeleteFlag == 0 && row.ConfigKey == "AdvanceSortingOrder"))
        {
            db.Insertable(new SystemCfgDetail
            {
                Nid = Guid.NewGuid().ToString(),
                ConfigKey = "AdvanceSortingOrder",
                CfgDetailValue1 = "1",
                CfgDetailValue2 = "9",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        EnsureConfig("FOURTIR2001", "OCV4_VOLTAGE");
        EnsureConfig("FOURTIR3002", "OCV4_TIME");
        EnsureConfig("SECONIR2001", "OCV2_VOLTAGE");
        EnsureConfig("SECONIR3002", "OCV2_TIME");
        EnsureConfig("THIRDIR2001", "OCV3_VOLTAGE");
        EnsureConfig("THIRDIR3016", "OCV3_TIME");
        EnsureConfig("THIRDIR2003", "K_VALUE");
        EnsureConfig("GRADING3036", "GRADING3036");
        EnsureConfig("GRADING3045", "GRADING3045");
        EnsureConfig("GRADING3054", "GRADING3054");
        EnsureConfig("GRADING3063", "GRADING3063");
        EnsureConfig("GRADING3072", "GRADING3072");
    }

    private void EnsureConfig(string paramCode, string field)
    {
        if (db.Queryable<RpParamConfigDetail>().Any(row => row.DeleteFlag == 0 && row.OperationCode == "CELLSORTING" && row.ParamCode == paramCode))
        {
            return;
        }

        db.Insertable(new RpParamConfigDetail
        {
            Nid = Guid.NewGuid().ToString(),
            OperationCode = "CELLSORTING",
            ParamCode = paramCode,
            Field = field,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureCapacityRule()
    {
        if (!db.Queryable<PdmSortingRule>().Any(row => row.RuleNid == RuleNid))
        {
            db.Insertable(new PdmSortingRule
            {
                RuleNid = RuleNid,
                RuleType = "CAP",
                RuleTypeName = "试验分选规则",
                BatteryType = "LFP",
                VariableY = "0",
                Status = 1,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        if (!db.Queryable<PdmSortingRuleLevel>().Any(row => row.RuleNid == RuleNid && row.DeleteFlag == 0))
        {
            db.Insertable(new PdmSortingRuleLevel
            {
                Nid = Guid.NewGuid().ToString(),
                RuleNid = RuleNid,
                LevelName = "A1",
                Inx = "1",
                PathId = "P1",
                ParamterCode1 = "FOURTIR2001",
                Operater1 = "≥",
                ParamterValue1 = "3.20",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
    }

    private void EnsureLossCodes()
    {
        if (db.Queryable<EamOeeLossCode>().Any(row => row.DeleteFlag == 0 && row.DevCategoryId == Category && row.LossLevel == 4))
        {
            return;
        }

        db.Insertable(new EamOeeLossCode
        {
            Nid = Guid.NewGuid().ToString(),
            LossCode = "L3-01",
            LossName = "设备故障",
            LossLevel = 3,
            DevCategoryId = Category,
            DeleteFlag = 0,
        }).ExecuteCommand();
        db.Insertable(new EamOeeLossCode
        {
            Nid = Guid.NewGuid().ToString(),
            LossCode = "L4-01",
            LossName = "传感器异常",
            SuperLossCode = "L3-01",
            LossLevel = 4,
            DevCategoryId = Category,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureModule(string module)
    {
        if (!db.Queryable<PrdNewSerialNo>().Any(row => row.DeleteFlag == 0 && row.LotNo == module))
        {
            db.Insertable(new PrdNewSerialNo
            {
                Nid = Guid.NewGuid().ToString(),
                LotNo = module,
                LotType = 4,
                ErpOrder = SaleOrder,
                MaterialCode = "MAT-MOD",
                Status = 1,
                DeleteFlag = 0,
                CreateTime = DateTime.Now,
            }).ExecuteCommand();
        }

        if (!db.Queryable<PomSaleOrderControl>().Any(row => row.DeleteFlag == 0 && row.MesOrder == SaleOrder))
        {
            db.Insertable(new PomSaleOrderControl
            {
                Nid = Guid.NewGuid().ToString(),
                MesOrder = SaleOrder,
                ModuleHeatingFilm = 1,
                ModuleCcs = "CCS-01",
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
    }

    private void EnsureTrace(string equipmentCode, string cellNo)
    {
        foreach (var lot in new[] { "JZ-OTH-01", "JZ-OTH-02" })
        {
            if (!db.Queryable<PrdWipJz>().Any(row => row.DeleteFlag == 0 && row.LotNo == lot))
            {
                db.Insertable(new PrdWipJz
                {
                    Nid = Guid.NewGuid().ToString(),
                    LotNo = lot,
                    Group1 = JzGroup,
                    MaterialCode = "MAT-JZ",
                    DeleteFlag = 0,
                }).ExecuteCommand();
            }
        }

        var content = JsonSerializer.Serialize(new MoveOutRequest
        {
            Software = "seed",
            EquipmentInfo =
            [
                new MoveOutEquipment
                {
                    EquipmentCode = equipmentCode,
                    EmployeeNo = "E001",
                    Outputs =
                    [
                        new MoveOutOutput
                        {
                            SerialNo = "JZ-OTH-01",
                            MatchingInfo = [new MoveOutMatching { SerialNo = cellNo }],
                        },
                    ],
                },
            ],
        }, HeartbeatJson.Options);
        if (!db.Queryable<MessageInMesEc>().Any(row => row.MessageType == "MoveOut" && row.System == equipmentCode && row.DoStatus == 1 && row.Content == content))
        {
            db.Insertable(new MessageInMesEc
            {
                Nid = Guid.NewGuid().ToString(),
                MessageId = "",
                MessageType = "MoveOut",
                Content = content,
                ReceiveTime = DateTime.Now.AddMinutes(-5),
                DoTime = DateTime.Now.AddMinutes(-5),
                RetryNum = 0,
                System = equipmentCode,
                DoStatus = 1,
                ErrorMessage = "",
            }).ExecuteCommand();
        }
    }

    private static DateTime? ParseTime(string? text)
    {
        return DateTime.TryParse(text, out var value) ? value : null;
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
