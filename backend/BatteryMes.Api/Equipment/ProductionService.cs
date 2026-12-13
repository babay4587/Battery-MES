using System.Globalization;
using System.Text.Json;
using SqlSugar;

namespace BatteryMes.Api.Equipment;

public sealed class ProductionService(ISqlSugarClient db, ILogger<ProductionService> logger)
{
    private const string OrderNo = "MO-TEST";
    private const string MaterialCode = "MAT-CELL";
    private const string ProcessNid = "PROC-01";
    private const string FirstOperation = "OP10";
    private const string CurrentOperation = "OP20";
    private const string SaleOrder = "SO-TEST";
    private const string LineCode = "LINE1";

    public MoveInResponse MoveIn(MoveInRequest? request)
    {
        var response = new MoveInResponse();
        var equipResp = new MoveInEquipmentResponse { NGCode = "" };
        var req = request?.EquipmentInfo?.FirstOrDefault();
        try
        {
            if (req is null)
            {
                throw new InvalidOperationException("未提供设备信息");
            }

            var resource = FindResource(req.EquipmentCode);
            if (resource is null)
            {
                throw new InvalidOperationException($"未查询到设备的在制工单,请先开工，设备编号{req.EquipmentCode}");
            }

            var result = MoveInCell(req, resource);
            equipResp.EquipmentCode = req.EquipmentCode;
            equipResp.Container = req.Container;
            equipResp.Result = result.Ok;
            equipResp.Message = result.Message;
            equipResp.NGCode = "";
            if (req.SerialNos is { Count: > 0 })
            {
                equipResp.SerialNos = req.SerialNos.Select(sn =>
                {
                    var item = new MoveInSerialResponse
                    {
                        SerialNo = sn.SerialNo,
                        SlotID = sn.SlotID,
                        Result = result.Ok,
                        NGCode = "",
                        Message = result.Message,
                        CounterfeitFlag = sn.IsRealFlag,
                        ProductType = "",
                    };
                    if (sn.ProcessCode is "2" or "3")
                    {
                        var paras = db.Queryable<PrdParaCell>()
                            .Where(row => row.LotNo == sn.SerialNo && (row.ParamCode == "FIRSTEA2006" || row.ParamCode == "FIRSTEA2007" || row.ParamCode == "FIRSTEB2003"))
                            .ToList();
                        item.FrontWeigh = LatestPara(paras, "FIRSTEA2006");
                        item.LaterWeigh = sn.ProcessCode == "2" ? LatestPara(paras, "FIRSTEA2007") : LatestPara(paras, "FIRSTEB2003");
                    }

                    return item;
                }).ToList();
            }

            equipResp.ProductNo = resource.MaterialCode;
            equipResp.ProcessID = resource.ProcessNid;
            equipResp.Version = resource.ProcessVersion;
            equipResp.OprSequenceNo = resource.CurrOperation;
        }
        catch (Exception ex)
        {
            equipResp.EquipmentCode = req?.EquipmentCode;
            equipResp.Container = req?.Container;
            equipResp.Result = false;
            equipResp.Message = $"MES入站异常:{ex.Message}";
        }

        response.EquipmentInfo.Add(equipResp);
        WriteLog("MoveIn", request, response, equipResp.EquipmentCode, equipResp.Result, equipResp.Message);
        return response;
    }

    public MoveOutResponse MoveOut(MoveOutRequest? request)
    {
        var response = new MoveOutResponse();
        var equipResp = new MoveOutEquipmentResponse();
        var req = request?.EquipmentInfo?.FirstOrDefault();
        try
        {
            if (req is null)
            {
                throw new InvalidOperationException("未提供设备信息");
            }

            var result = MoveOutCell(req);
            equipResp.EquipmentCode = req.EquipmentCode;
            equipResp.Container = req.Container;
            equipResp.ResultFlag = result.Ok;
            equipResp.Message = result.Message;
            if (req.Outputs is { Count: > 0 })
            {
                equipResp.Products = req.Outputs.Select(sn => new MoveOutProduct
                {
                    SerialNo = sn.SerialNo,
                    SlotID = sn.SlotID,
                    CounterfeitFlag = sn.IsRealFlag,
                    ProductType = sn.ProductType,
                    OutputFlag = result.Ok ? sn.PassFlag : result.Ok,
                    KValue = "",
                }).ToList();
            }
        }
        catch (Exception ex)
        {
            equipResp.EquipmentCode = req?.EquipmentCode;
            equipResp.Container = req?.Container;
            equipResp.ResultFlag = false;
            equipResp.Message = $"MES出站异常:{ex.Message}";
        }

        response.EquipmentInfo.Add(equipResp);
        WriteLog("MoveOut", request, response, req?.EquipmentCode, equipResp.ResultFlag, equipResp.Message);
        return response;
    }

    public OutputDataResponse OutputData(OutputDataRequest? request)
    {
        var response = new OutputDataResponse();
        if (request?.EquipmentInfo is null || request.EquipmentInfo.Count == 0)
        {
            WriteLog("OutputData", request, response, null, false, "未提供设备信息");
            return response;
        }

        var yjEqu = db.Queryable<SystemCfgDetail>()
            .Where(row => row.DeleteFlag == 0 && row.ConfigKey == "yjEqu")
            .Select(row => row.CfgDetailValue1)
            .ToList();

        foreach (var equip in request.EquipmentInfo)
        {
            var curr = new OutputDataEquipmentResponse { EquipmentCode = equip.EquipmentCode, ResultFlag = true };
            try
            {
                var content = FindContent(equip.EquipmentCode);
                if (content is null)
                {
                    throw new InvalidOperationException($"产出接口(电极段)设备号:{equip.EquipmentCode}不存在正在加工的工单信息");
                }

                if (equip.Outputs is null || equip.Outputs.Count == 0)
                {
                    throw new InvalidOperationException($"产出接口(电极段)设备号:{equip.EquipmentCode}未传入产出信息");
                }

                var now = DateTime.Now;
                foreach (var output in equip.Outputs)
                {
                    if (string.IsNullOrEmpty(output.OutputBatchNo))
                    {
                        throw new InvalidOperationException("产出批次为空");
                    }

                    output.StepInfo ??= [];
                    if (output.StepInfo.Count == 0)
                    {
                        output.StepInfo.Add(new OutputDataStep { InputMaterialInfo = [], Parameters = [] });
                    }

                    var firstInputs = output.StepInfo[0].InputMaterialInfo ?? [];
                    foreach (var input in firstInputs)
                    {
                        if (!yjEqu.Contains(equip.EquipmentCode) && string.IsNullOrEmpty(input.LabelNo))
                        {
                            throw new InvalidOperationException("消耗批次为空");
                        }

                        if (string.IsNullOrEmpty(input.Quantity))
                        {
                            throw new InvalidOperationException("消耗数量为空");
                        }
                    }

                    foreach (var spart in output.SpartInfo ?? [])
                    {
                        if (string.IsNullOrEmpty(spart.SpartID))
                        {
                            continue;
                        }

                        db.Insertable(new PrdWipDjSpart
                        {
                            Nid = Guid.NewGuid().ToString(),
                            EquipmentCode = equip.EquipmentCode,
                            LotNo = output.OutputBatchNo,
                            SpartId = spart.SpartID,
                            CreateBy = equip.EmployeeNo,
                            CreateTime = now,
                            DeleteFlag = 0,
                        }).ExecuteCommand();
                    }

                    foreach (var step in output.StepInfo)
                    {
                        foreach (var param in step.Parameters ?? [])
                        {
                            db.Insertable(new PrdParaDj
                            {
                                Nid = Guid.NewGuid().ToString(),
                                LotNo = output.OutputBatchNo,
                                OperationCode = content.CurrOperation,
                                EquipmentCode = equip.EquipmentCode,
                                ParamCode = param.ParamterCode,
                                CollectValue = param.Value,
                                DeleteFlag = 0,
                                CreateTime = now,
                            }).ExecuteCommand();
                        }

                        foreach (var ng in step.NGDetail ?? [])
                        {
                            if (string.IsNullOrEmpty(ng.ParamterCode))
                            {
                                continue;
                            }

                            db.Insertable(new QmDefectRecordList
                            {
                                Id = Guid.NewGuid().ToString(),
                                LotNo = output.OutputBatchNo,
                                DefectCode = ng.ParamterCode,
                                DefectQty = ParseDecimal(ng.Quantity),
                                CheckoutOperationCode = content.CurrOperation,
                                DeleteFlag = 0,
                                CreateTime = now,
                            }).ExecuteCommand();
                        }

                        foreach (var input in step.InputMaterialInfo ?? [])
                        {
                            ConsumeStock(input.LabelNo, ParseDecimal(input.Quantity));
                            db.Insertable(new PrdTraceDj
                            {
                                Nid = Guid.NewGuid().ToString(),
                                LotNo = output.OutputBatchNo,
                                ParentLotNo = input.LabelNo,
                                LotMaterialCode = input.ProductNo,
                                LotQuantity = ParseDecimal(input.Quantity),
                                OperationCode = content.CurrOperation,
                                OrderNo = content.OrderNo,
                                EquipmentCode = equip.EquipmentCode,
                                DeleteFlag = 0,
                                CreateTime = now,
                            }).ExecuteCommand();
                        }
                    }

                    db.Insertable(new PrdOutputData
                    {
                        Nid = Guid.NewGuid().ToString(),
                        EquipmentCode = equip.EquipmentCode,
                        OrderNo = content.OrderNo,
                        OutputBatchNo = output.OutputBatchNo,
                        OutputProductNo = output.OutputProductNo,
                        QualifiedQuantity = output.QualifiedQuantity,
                        DeleteFlag = 0,
                        CreateBy = equip.EmployeeNo,
                        CreateTime = now,
                    }).ExecuteCommand();
                }
            }
            catch (Exception ex)
            {
                curr.ResultFlag = false;
                curr.Message = ex.Message.StartsWith("产出接口", StringComparison.Ordinal)
                    ? ex.Message
                    : $"产出接口(电极段)设备号:{equip.EquipmentCode}执行异常:{ex.Message}";
            }

            response.EquipmentInfo.Add(curr);
        }

        var first = response.EquipmentInfo.FirstOrDefault();
        WriteLog("OutputData", request, response, first?.EquipmentCode, first?.ResultFlag == true, first?.Message);
        return response;
    }

    public TrayBoundResponse TrayBound(TrayBoundRequest? request)
    {
        var response = new TrayBoundResponse();
        if (request?.EquipmentInfo is null || request.EquipmentInfo.Count == 0)
        {
            return response;
        }

        foreach (var equip in request.EquipmentInfo)
        {
            if (string.IsNullOrEmpty(equip.Container))
            {
                response.EquipmentInfo.Add(new TrayBoundEquipmentResponse
                {
                    EquipmentCode = equip.EquipmentCode,
                    Container = equip.Container,
                    ResultFlag = false,
                    Message = "托盘号为空Container",
                });
                return response;
            }

            if (equip.ProductInfo is null || equip.ProductInfo.Count == 0)
            {
                response.EquipmentInfo.Add(new TrayBoundEquipmentResponse
                {
                    EquipmentCode = equip.EquipmentCode,
                    Container = equip.Container,
                    ResultFlag = false,
                    Message = "电芯信息为空ProductInfo",
                });
                return response;
            }
        }

        try
        {
            var containerCode = request.EquipmentInfo[0].Container;
            var container = db.Queryable<BasContainer>()
                .Where(row => row.DeleteFlag == 0 && row.ContainerCode == containerCode)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            var since = DateTime.Now.AddMonths(-6);
            var bounds = db.Queryable<PrdContainerWip>()
                .Where(row => row.DeleteFlag == 0 && row.Type == 1 && row.ContainerCode == containerCode && row.CreateTime >= since)
                .ToList();

            foreach (var equip in request.EquipmentInfo)
            {
                var curr = new TrayBoundEquipmentResponse
                {
                    Container = equip.Container,
                    EquipmentCode = equip.EquipmentCode,
                    ResultFlag = true,
                };
                response.EquipmentInfo.Add(curr);

                if (equip.OpFlag == 3)
                {
                    var used = db.Queryable<PrdContainerWip>()
                        .Any(row => row.DeleteFlag == 0 && row.Type == 1 && row.ContainerCode == equip.Container);
                    curr.ResultFlag = !used;
                    continue;
                }

                var cellNos = (equip.ProductInfo ?? []).Where(item => item.IsRealFlag && !string.IsNullOrEmpty(item.SerialNo)).Select(item => item.SerialNo!).ToList();
                if (equip.OpFlag == 1)
                {
                    var max = container?.QuantityMax ?? 10000;
                    if ((equip.ProductInfo?.Count ?? 0) + bounds.Count > max)
                    {
                        curr.ResultFlag = false;
                        curr.Message = "组托数量已超过托盘最大数量";
                    }

                    foreach (var prod in equip.ProductInfo ?? [])
                    {
                        if (bounds.Any(row => row.RealFlag == 1 && (row.LotNo == prod.SerialNo || row.Slot == prod.SlotID)))
                        {
                            curr.ResultFlag = false;
                            curr.Message = "托盘已经存在相同电芯或槽位的绑定信息";
                            break;
                        }
                    }

                    if (!curr.ResultFlag)
                    {
                        curr.ProductInfo.AddRange(bounds.Select(row => new TrayBoundProductResponse { SerialNo = row.LotNo, SlotID = row.Slot }));
                        continue;
                    }

                    var cells = db.Queryable<PrdWipCell>()
                        .Where(row => row.DeleteFlag == 0 && cellNos.Contains(row.LotNo!))
                        .ToList();
                    if (cells.Select(row => row.MaterialCode).Distinct().Count() > 1)
                    {
                        curr.ResultFlag = false;
                        curr.Message = "托盘中电芯的物料编码存在不一致";
                    }

                    if (curr.ResultFlag)
                    {
                        var held = cells.FirstOrDefault(row => row.HoldFlag == 1 && row.HoldCode == 1);
                        if (held is not null)
                        {
                            curr.ResultFlag = false;
                            curr.Message = $"电芯 {held.LotNo} 处于 Marking 拦截状态";
                        }
                    }

                    if (!curr.ResultFlag || !equip.BindingFlag)
                    {
                        continue;
                    }
                }

                var fake = db.Queryable<PrdFakeCell>().Where(row => row.DeleteFlag == 0).Select(row => row.LotNo).ToList();
                var now = DateTime.Now;
                foreach (var prod in equip.ProductInfo ?? [])
                {
                    var item = new TrayBoundProductResponse
                    {
                        SerialNo = prod.SerialNo,
                        SlotID = prod.SlotID,
                        ProductInfoResult = true,
                    };
                    curr.ProductInfo.Add(item);
                    if (string.IsNullOrEmpty(prod.SerialNo))
                    {
                        continue;
                    }

                    if (equip.OpFlag == 1)
                    {
                        var cell = db.Queryable<PrdWipCell>()
                            .Where(row => row.DeleteFlag == 0 && row.LotNo == prod.SerialNo)
                            .Take(1)
                            .ToList()
                            .FirstOrDefault();
                        db.Insertable(new PrdContainerWip
                        {
                            Nid = Guid.NewGuid().ToString(),
                            ContainerCode = equip.Container,
                            ContainerType = 1,
                            Slot = prod.SlotID,
                            LotNo = prod.SerialNo,
                            OrderNo = cell?.OrderNo,
                            Type = 1,
                            QuantityMax = container?.QuantityMax ?? 10000,
                            RealFlag = fake.Contains(prod.SerialNo) ? 0 : 1,
                            DeleteFlag = 0,
                            CreateBy = equip.EmployeeNo,
                            CreateTime = now,
                        }).ExecuteCommand();
                    }
                    else if (equip.OpFlag == 2)
                    {
                        var bound = bounds.FirstOrDefault(row => row.LotNo == prod.SerialNo && row.Slot == prod.SlotID);
                        if (bound is null)
                        {
                            item.ProductInfoResult = false;
                            item.ProductInfoMessage = $"容器:{equip.Container},电芯码:{prod.SerialNo}，位置:{prod.SlotID}槽位不存在绑定信息";
                            continue;
                        }

                        db.Updateable<PrdContainerWip>()
                            .SetColumns(row => row.Type == 0)
                            .SetColumns(row => row.ModifyBy == equip.EmployeeNo)
                            .SetColumns(row => row.ModifyTime == now)
                            .Where(row => row.Nid == bound.Nid)
                            .ExecuteCommand();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "TrayBound 失败");
            response = new TrayBoundResponse
            {
                EquipmentInfo = request.EquipmentInfo.Select(equip => new TrayBoundEquipmentResponse
                {
                    EquipmentCode = equip.EquipmentCode,
                    Container = equip.Container,
                    ResultFlag = false,
                    Message = ex.Message,
                    ProductInfo = (equip.ProductInfo ?? []).Select(prod => new TrayBoundProductResponse
                    {
                        SerialNo = prod.SerialNo,
                        SlotID = prod.SlotID,
                        ProductInfoResult = false,
                        ProductInfoMessage = ex.Message,
                    }).ToList(),
                }).ToList(),
            };
        }

        var first = response.EquipmentInfo.FirstOrDefault();
        WriteLog("TrayBound", request, response, first?.EquipmentCode, first?.ResultFlag == true, first?.Message);
        return response;
    }

    public SnBindResponse SNBindCell(SnBindRequest? request)
    {
        var response = new SnBindResponse();
        var req = request?.EquipmentInfo?.FirstOrDefault();
        var equipResp = new EquipmentInfoResult
        {
            EquipmentCode = req?.EquipmentCode,
            ResultFlag = true,
            Message = "",
        };
        try
        {
            if (req is null)
            {
                throw new InvalidOperationException("未提供设备信息");
            }

            var serials = (req.SerialNos ?? []).Where(item => !string.IsNullOrEmpty(item.SerialNo)).ToList();
            if (serials.Count == 0)
            {
                equipResp.ResultFlag = false;
                equipResp.Message = $"未传入{(req.Type == 0 ? "电芯" : "模组")}码";
            }
            else if (req.Type == 0)
            {
                if (string.IsNullOrEmpty(req.ProductSN))
                {
                    equipResp.ResultFlag = false;
                    equipResp.Message = "顶盖码为空";
                }
                else if (serials.Count < 1)
                {
                    equipResp.ResultFlag = false;
                    equipResp.Message = "极组的数量不正确";
                }
                // 电芯绑定不写，出站时写入。校验通过后直接成功。
            }
            else if (req.Type == 1)
            {
                var pack = db.Queryable<PrdWipPack>()
                    .Where(row => row.DeleteFlag == 0 && row.LotNo == req.ProductSN)
                    .Take(1)
                    .ToList()
                    .FirstOrDefault();
                var operation = db.Queryable<EamDev>()
                    .Where(row => row.DeleteFlag == 0 && row.DevCode == req.EquipmentCode)
                    .Select(row => row.Operation)
                    .Take(1)
                    .ToList()
                    .FirstOrDefault();
                var codes = serials.Select(item => item.SerialNo!).ToList();
                var cells = db.Queryable<PrdWipCell>()
                    .Where(row => row.DeleteFlag == 0 && codes.Contains(row.LotNo!))
                    .ToList();
                var now = DateTime.Now;
                foreach (var cell in cells)
                {
                    db.Updateable<PrdWipCell>()
                        .SetColumns(row => row.LotNoMz == req.ProductSN)
                        .Where(row => row.Nid == cell.Nid)
                        .ExecuteCommand();
                }

                foreach (var code in codes)
                {
                    var cell = cells.FirstOrDefault(row => row.LotNo == code);
                    db.Insertable(new PrdTracePack
                    {
                        Nid = Guid.NewGuid().ToString(),
                        ParentLotNo = code,
                        ParentMaterialCode = cell?.MaterialCode ?? "",
                        LotNo = req.ProductSN,
                        LotMaterialCode = pack?.MaterialCode ?? "",
                        OperationCode = operation,
                        OrderNo = pack?.OrderNo ?? "",
                        EquipmentCode = req.EquipmentCode,
                        DeleteFlag = 0,
                        CreateTime = now,
                    }).ExecuteCommand();
                }
            }
        }
        catch (Exception ex)
        {
            equipResp.ResultFlag = false;
            equipResp.Message = "SNBindCell绑定异常：" + ex.Message;
        }

        response.EquipmentInfo.Add(equipResp);
        WriteLog("SNBindCell", request, response, equipResp.EquipmentCode, equipResp.ResultFlag, equipResp.Message);
        return response;
    }

    public GetSerialNosResponse GetSerialNos(GetSerialNosRequest? request)
    {
        var response = new GetSerialNosResponse();
        try
        {
            var firstType = request?.EquipmentInfo?.FirstOrDefault()?.BarcodeType;
            if (firstType == "1")
            {
                response = NewTopCode(request);
            }
            else if (firstType == "2")
            {
                response = NewStackCode(request);
            }
            else if (firstType == "4")
            {
                response = NewModuleCode(request);
            }
            else if (firstType == "5")
            {
                response = TakeModuleLot(request);
            }
            else
            {
                foreach (var equip in request?.EquipmentInfo ?? [])
                {
                    response.EquipmentInfo.Add(new GetSerialNosEquipmentResponse
                    {
                        EquipmentCode = equip.EquipmentCode,
                        BarcodeType = equip.BarcodeType,
                        ResultFlag = false,
                        Message = $"编码类型不存在BarcodeType:{equip.BarcodeType}",
                    });
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "GetSerialNos 失败");
            response.EquipmentInfo = (request?.EquipmentInfo ?? []).Select(equip => new GetSerialNosEquipmentResponse
            {
                EquipmentCode = equip.EquipmentCode,
                BarcodeType = equip.BarcodeType,
                ResultFlag = false,
                Message = $"喷码下发过程出错:{ex.Message}",
            }).ToList();
        }

        var first = response.EquipmentInfo.FirstOrDefault();
        WriteLog("GetSerialNos", request, response, first?.EquipmentCode, response.EquipmentInfo.Any(item => item.ResultFlag), first?.Message);
        return response;
    }

    public CheckSerialNosResponse CheckSerialNos(CheckSerialNosRequest? request)
    {
        var response = new CheckSerialNosResponse();
        try
        {
            foreach (var equip in request?.EquipmentInfo ?? [])
            {
                var item = new CheckSerialNosEquipmentResponse { EquipmentCode = equip.EquipmentCode };
                try
                {
                    var list = equip.BarcodeSNList ?? [];
                    var ok = list.Where(row => row.CheckResult).Select(row => row.BarcodeSN).Where(code => !string.IsNullOrEmpty(code)).Cast<string>().ToList();
                    var ng = list.Where(row => !row.CheckResult).Select(row => row.BarcodeSN).Where(code => !string.IsNullOrEmpty(code)).Cast<string>().ToList();
                    var now = DateTime.Now;
                    if (ok.Count > 0)
                    {
                        db.Updateable<PrdNewSerialNo>()
                            .SetColumns(row => row.Status == 1)
                            .SetColumns(row => row.ModifyBy == equip.EmployeeNo)
                            .SetColumns(row => row.ModifyTime == now)
                            .Where(row => ok.Contains(row.LotNo!) && row.Status == 0)
                            .ExecuteCommand();
                    }

                    if (ng.Count > 0)
                    {
                        db.Updateable<PrdNewSerialNo>()
                            .SetColumns(row => row.Status == 2)
                            .SetColumns(row => row.ModifyBy == equip.EmployeeNo)
                            .SetColumns(row => row.ModifyTime == now)
                            .Where(row => ng.Contains(row.LotNo!))
                            .ExecuteCommand();
                    }

                    item.ResultFlag = true;
                    item.BarcodeSNList = list.Select(row => new CheckSerialNosBarcodeResponse { BarcodeSN = row.BarcodeSN, SaveResult = true }).ToList();
                }
                catch (Exception ex)
                {
                    item.ResultFlag = false;
                    item.Message = $"喷码反馈异常:{ex.Message}";
                    item.BarcodeSNList = (equip.BarcodeSNList ?? []).Select(row => new CheckSerialNosBarcodeResponse { BarcodeSN = row.BarcodeSN, SaveResult = false }).ToList();
                }

                response.EquipmentInfo.Add(item);
            }
        }
        catch (Exception ex)
        {
            response.EquipmentInfo.Add(new CheckSerialNosEquipmentResponse
            {
                EquipmentCode = request?.EquipmentInfo?.FirstOrDefault()?.EquipmentCode,
                Message = ex.Message,
            });
        }

        var first = response.EquipmentInfo.FirstOrDefault();
        WriteLog("CheckSerialNos", request, response, first?.EquipmentCode, response.EquipmentInfo.Any(item => item.ResultFlag), first?.Message);
        return response;
    }

    public object SeedProduction(string? equipmentCode, string? serialNo, string? container, string? labelNo)
    {
        var code = RequireCode(equipmentCode);
        var lot = string.IsNullOrWhiteSpace(serialNo) ? "CELL-TEST-01" : serialNo.Trim();
        var tray = string.IsNullOrWhiteSpace(container) ? "TRAY-01" : container.Trim();
        var label = string.IsNullOrWhiteSpace(labelNo) ? "LB-OUT-01" : labelNo.Trim();
        EnsureDev(code);
        UpsertContent(code);
        EnsureOrder();
        EnsureProcess();
        EnsureMapping();
        EnsureConfig(code);
        EnsureContainer(tray);
        EnsureTopRule(code);
        EnsureModuleConfig();
        EnsureStock(label);
        EnsureWip(lot, code);
        EnsurePara(lot);
        EnsureModuleLot();
        return new { message = "已放开工工单、工艺、托盘、顶盖规则、模组配置和产出物料。入站、出站、产出、组盘、喷码都可以接着发。" };
    }

    public object? TrySnapshot(string? equipmentCode, string? topic)
    {
        var code = equipmentCode?.Trim() ?? "";
        return topic switch
        {
            "move-in" or "move-out" => new
            {
                content = FindContent(code),
                wip = db.Queryable<PrdWipCell>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.ModifyTime).Take(8).ToList(),
                pass = db.Queryable<PrdWipPassCell>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).OrderByDescending(row => row.CreateTime).Take(8).ToList(),
            },
            "output-data" => new
            {
                output = db.Queryable<PrdOutputData>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList(),
                trace = db.Queryable<PrdTraceDj>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CreateTime).Take(8).ToList(),
                stock = db.Queryable<MmMaterialStockDetail>().OrderByDescending(row => row.ModifyTime).Take(5).ToList(),
            },
            "tray-bound" => new
            {
                bound = db.Queryable<PrdContainerWip>().OrderByDescending(row => row.CreateTime).Take(10).ToList(),
            },
            "sn-bind" => new
            {
                wip = db.Queryable<PrdWipCell>().Where(row => row.DeleteFlag == 0).OrderByDescending(row => row.ModifyTime).Take(8).ToList(),
                trace = db.Queryable<PrdTracePack>().OrderByDescending(row => row.CreateTime).Take(8).ToList(),
            },
            "get-serial" or "check-serial" => new
            {
                serials = db.Queryable<PrdNewSerialNo>().Where(row => row.EquipmentCode == code || row.EquipmentCode == null).OrderByDescending(row => row.CreateTime).Take(10).ToList(),
            },
            _ => null,
        };
    }

    private (bool Ok, string Message) MoveInCell(MoveInEquipment req, VPrdResourceContent resource)
    {
        if (req.SerialNos is null || req.SerialNos.Count == 0)
        {
            return (false, "SerialNos节点不能为空");
        }

        if (string.IsNullOrEmpty(req.EquipmentCode))
        {
            return (false, "设备编码为空");
        }

        var lotNo = "";
        foreach (var item in req.SerialNos)
        {
            if (string.IsNullOrEmpty(lotNo) && !string.IsNullOrEmpty(item.SerialNo))
            {
                lotNo = item.SerialNo.Trim();
            }
        }

        if (string.IsNullOrEmpty(lotNo))
        {
            return (false, "条码为空,或托盘中无真电芯");
        }

        var dev = FindDev(req.EquipmentCode);
        if (dev is null)
        {
            return (false, $"设备编码:{req.EquipmentCode}不存在,EAM_DEV");
        }

        var operation = string.IsNullOrEmpty(req.OprSequenceNo) ? dev.Operation : req.OprSequenceNo;
        var fake = db.Queryable<PrdFakeCell>().Where(row => row.DeleteFlag == 0 && row.LotNo == lotNo).ToList();
        if (fake.Count > 0)
        {
            return fake.Any(row => row.OperationCode == operation)
                ? (true, $"{lotNo}是假电芯")
                : (false, $"假电芯{lotNo}不是{operation}工序电芯");
        }

        var mapping = db.Queryable<PrdOperationMapping>()
            .Where(row => row.DeleteFlag == 0 && row.OperationCode == operation)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (mapping is null)
        {
            return (false, $"未配置工序:{operation}的匹配表,PRD_OPERATION_MAPPING");
        }

        var order = db.Queryable<PomOrder>().Where(row => row.DeleteFlag == 0 && row.OrderNo == resource.OrderNo).Take(1).ToList().FirstOrDefault();
        if (order is null)
        {
            return (false, $"获取新工单:{resource.OrderNo}失败,POM_ORDER");
        }

        var cfg = db.Queryable<PrdOperationConfiguration>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == req.EquipmentCode)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (cfg is null)
        {
            return (false, $"设备:{req.EquipmentCode}配置不存在,PRD_OPERATION_CONFIGURATION");
        }

        var process = db.Queryable<PdmProcessOperation>()
            .Where(row => row.DeleteFlag == 0 && row.ProcessNid == resource.ProcessNid)
            .OrderBy(row => row.OperationSequence)
            .ToList();
        if (process.Count == 0)
        {
            return (false, $"工艺工序不存在[{resource.ProcessNid}],PDM_PROCESS_OPERATION");
        }

        var curr = process.FirstOrDefault(row => row.OperationCode == operation);
        if (curr is null)
        {
            return (false, $"工艺没有此工序.[{operation}],PDM_PROCESS_OPERATION");
        }

        if (cfg.IsCheckInbound == 1)
        {
            var previous = process.Where(row => row.OperationSequence < curr.OperationSequence).OrderByDescending(row => row.OperationSequence).FirstOrDefault();
            if (previous is not null)
            {
                var done = db.Queryable<PrdWipPassCell>().Any(row =>
                    row.DeleteFlag == 0 && row.LotNo == lotNo && row.CurrOperation == previous.OperationCode && row.OperationStatus == 2);
                if (!done)
                {
                    return (false, $"{lotNo}，前工序[{previous.OperationCode}]未完工，不允许进站！");
                }
            }
        }

        var wip = FindWip(lotNo);
        var now = DateTime.Now;
        if (wip is null)
        {
            wip = new PrdWipCell
            {
                Nid = Guid.NewGuid().ToString(),
                LotNo = lotNo,
                OrderNo = resource.OrderNo,
                MaterialCode = resource.MaterialCode ?? order.MaterialCode,
                ProcessNid = resource.ProcessNid,
                PreOperation = "",
                ReworkCount = 1,
                WipStatus = 1,
                IsOk = 1,
                CreateTime = now,
                DeleteFlag = 0,
            };
            db.Insertable(wip).ExecuteCommand();
        }
        else
        {
            if (wip.HoldFlag == 1 && wip.HoldCode == 1)
            {
                return (false, $"电芯 {lotNo} 处于 Marking 拦截状态");
            }

            if (cfg.IsCheckInbound == 1 && cfg.IsCheckOutboundDuration == 1)
            {
                if (wip.IsOk != 1)
                {
                    return (false, $"在制品:{wip.LotNo},是不合格品");
                }

                if (wip.WipStatus != 1)
                {
                    return (false, $"在制品:{wip.LotNo},状态必须是生产中");
                }
            }

            if (wip.CurrOperation != operation)
            {
                wip.ReworkCount = 1;
                wip.PreOperation = wip.CurrOperation;
            }
            else if (wip.OperationStatus == 2)
            {
                wip.ReworkCount++;
            }
        }

        wip.CurrOperation = operation;
        wip.OperationStatus = 1;
        wip.EquipmentCode = req.EquipmentCode;
        wip.ModifyTime = now;
        db.Updateable(wip).ExecuteCommand();
        db.Insertable(new PrdWipPassCell
        {
            Nid = Guid.NewGuid().ToString(),
            LotNo = lotNo,
            OrderNo = wip.OrderNo,
            CurrOperation = operation,
            OperationStatus = 1,
            EquipmentCode = req.EquipmentCode,
            DeleteFlag = 0,
            CreateTime = now,
        }).ExecuteCommand();
        return (true, "");
    }

    private (bool Ok, string Message) MoveOutCell(MoveOutEquipment req)
    {
        if (req.Outputs is null || req.Outputs.Count == 0)
        {
            return (req.RequestType == "0", "Outputs节点为空");
        }

        if (string.IsNullOrEmpty(req.EquipmentCode))
        {
            return (false, "设备编码为空");
        }

        var lotNo = "";
        MoveOutOutput? output = null;
        foreach (var item in req.Outputs)
        {
            if (string.IsNullOrEmpty(lotNo) && !string.IsNullOrEmpty(item.SerialNo))
            {
                lotNo = item.SerialNo.Trim();
                output = item;
            }
        }

        if (string.IsNullOrEmpty(lotNo) || output is null)
        {
            return (false, "条码为空,或托盘中无真电芯");
        }

        var dev = FindDev(req.EquipmentCode);
        if (dev is null)
        {
            return (false, "设备不存在");
        }

        var operation = string.IsNullOrEmpty(req.OprSequenceNo) ? dev.Operation : req.OprSequenceNo;
        var mapping = db.Queryable<PrdOperationMapping>()
            .Where(row => row.DeleteFlag == 0 && row.OperationCode == operation)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (mapping is null)
        {
            return (false, $"未配置工序({operation})匹配表,PRD_OPERATION_MAPPING");
        }

        var resource = FindResource(req.EquipmentCode);
        var wip = FindWip(lotNo);
        var now = DateTime.Now;
        if (wip is null)
        {
            wip = new PrdWipCell
            {
                Nid = Guid.NewGuid().ToString(),
                LotNo = lotNo,
                OrderNo = resource?.OrderNo,
                MaterialCode = resource?.MaterialCode,
                ProcessNid = resource?.ProcessNid,
                WipStatus = 1,
                IsOk = 1,
                ReworkCount = 1,
                CreateTime = now,
                DeleteFlag = 0,
            };
            db.Insertable(wip).ExecuteCommand();
        }

        wip.CurrOperation = operation;
        wip.OperationStatus = 2;
        wip.IsOk = output.PassFlag ? 1 : 0;
        wip.EquipmentCode = req.EquipmentCode;
        wip.ModifyTime = now;
        db.Updateable(wip).ExecuteCommand();
        db.Insertable(new PrdWipPassCell
        {
            Nid = Guid.NewGuid().ToString(),
            LotNo = lotNo,
            OrderNo = wip.OrderNo,
            CurrOperation = operation,
            OperationStatus = 2,
            EquipmentCode = req.EquipmentCode,
            DeleteFlag = 0,
            CreateTime = now,
        }).ExecuteCommand();

        foreach (var param in output.Parameters ?? [])
        {
            if (string.IsNullOrEmpty(param.ParamterCode))
            {
                continue;
            }

            db.Insertable(new PrdParaCell
            {
                Nid = Guid.NewGuid().ToString(),
                LotNo = lotNo,
                OperationCode = operation,
                EquipmentCode = req.EquipmentCode,
                ParamCode = param.ParamterCode,
                CollectValue = param.Value,
                CreateTime = now,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }

        foreach (var material in output.MaterialInfo ?? [])
        {
            ConsumeStock(material.LabelNo, ParseDecimal(material.Quantity));
        }

        return (true, "出站成功");
    }

    private GetSerialNosResponse NewTopCode(GetSerialNosRequest? request)
    {
        var response = new GetSerialNosResponse();
        var item = new GetSerialNosEquipmentResponse();
        try
        {
            var equip = request?.EquipmentInfo?.FirstOrDefault();
            if (equip is null || string.IsNullOrEmpty(equip.EquipmentCode))
            {
                throw new InvalidOperationException("错误：参数EquipmentInfo为空");
            }

            item.EquipmentCode = equip.EquipmentCode;
            item.BarcodeType = equip.BarcodeType;
            var dev = FindDev(equip.EquipmentCode);
            if (dev is null)
            {
                throw new InvalidOperationException("未找到对应的设备");
            }

            if (string.IsNullOrEmpty(dev.Operation))
            {
                throw new InvalidOperationException("设备主数据中不存在工序！");
            }

            var rule = db.Queryable<PdmTopCodeRule>()
                .Where(row => row.DeleteFlag == 0 && row.Ledger == equip.EquipmentCode && row.Status == 1 && row.DeadTime >= DateTime.Now)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (rule is null)
            {
                throw new InvalidOperationException("未维护顶盖刻码校验规则表！");
            }

            if (string.IsNullOrEmpty(rule.ProductType) || string.IsNullOrEmpty(rule.BatteryType) || string.IsNullOrEmpty(rule.ProductAddr) || string.IsNullOrEmpty(rule.Assamble))
            {
                throw new InvalidOperationException("顶盖刻码校验规则表的产品类型未维护！");
            }

            var seq = NextSerialCount(8) + 1;
            var lot = $"{rule.ProductType}{rule.BatteryType}{rule.ProductAddr}{DateTime.Now:yyyyMMdd}{seq:0000}";
            InsertSerial(lot, 8, equip.EquipmentCode, null, null, "条码申请接口");
            item.ResultFlag = true;
            item.BarcodeSNList.Add(new GetSerialNosBarcode { BarcodeSN = lot, BarcodeResult = true, BarcodeType = equip.BarcodeType });
        }
        catch (Exception ex)
        {
            item.ResultFlag = false;
            item.Message = "NewDxLotNo异常2：" + ex.Message;
        }

        response.EquipmentInfo.Add(item);
        return response;
    }

    private GetSerialNosResponse NewStackCode(GetSerialNosRequest? request)
    {
        var response = new GetSerialNosResponse();
        var item = new GetSerialNosEquipmentResponse();
        try
        {
            var equip = request?.EquipmentInfo?.FirstOrDefault();
            if (equip is null || string.IsNullOrEmpty(equip.EquipmentCode))
            {
                throw new InvalidOperationException("错误：参数EquipmentInfo为空");
            }

            item.EquipmentCode = equip.EquipmentCode;
            item.BarcodeType = equip.BarcodeType;
            var dev = FindDev(equip.EquipmentCode);
            if (dev is null)
            {
                throw new InvalidOperationException("未找到对应的设备");
            }

            if (string.IsNullOrEmpty(dev.Operation))
            {
                throw new InvalidOperationException("设备主数据中不存在工序！");
            }

            var seq = NextSerialCount(7) + 1;
            var lot = $"JZ{DateTime.Now:yyyyMMdd}{seq:0000}";
            InsertSerial(lot, 7, equip.EquipmentCode, null, null, "条码申请接口");
            item.ResultFlag = true;
            item.BarcodeSNList.Add(new GetSerialNosBarcode { BarcodeSN = lot, BarcodeResult = true, BarcodeType = equip.BarcodeType });
        }
        catch (Exception ex)
        {
            item.ResultFlag = false;
            item.Message = "CreateNewLotNo异常：" + ex.Message;
        }

        response.EquipmentInfo.Add(item);
        return response;
    }

    private GetSerialNosResponse NewModuleCode(GetSerialNosRequest? request)
    {
        var response = new GetSerialNosResponse();
        foreach (var equip in request?.EquipmentInfo ?? [])
        {
            var item = new GetSerialNosEquipmentResponse
            {
                EquipmentCode = equip.EquipmentCode,
                BarcodeType = equip.BarcodeType,
            };
            response.EquipmentInfo.Add(item);
            var content = FindContent(equip.EquipmentCode);
            if (string.IsNullOrEmpty(content?.OrderNo))
            {
                item.ResultFlag = false;
                item.Message = $"设备编号:{equip.EquipmentCode}无在制工单";
                continue;
            }

            var order = db.Queryable<PomOrder>().Where(row => row.DeleteFlag == 0 && row.OrderNo == content.OrderNo).Take(1).ToList().FirstOrDefault();
            if (order is null)
            {
                item.ResultFlag = false;
                item.Message = $"设备编号:{equip.EquipmentCode}的在制工单:{content.OrderNo}不存在或已删除";
                continue;
            }

            if (string.IsNullOrEmpty(order.SaleOrder))
            {
                item.ResultFlag = false;
                item.Message = $"设备编号:{equip.EquipmentCode}的在制工单:{content.OrderNo}未绑定销售订单";
                continue;
            }

            var config = db.Queryable<PomSaleOrderModuleConfig>()
                .Where(row => row.DeleteFlag == 0 && row.SaleOrder == order.SaleOrder)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (config is null)
            {
                item.ResultFlag = false;
                item.Message = $"设备编号:{equip.EquipmentCode}的在制工单:{content.OrderNo}未在绑定的销售订单:{order.SaleOrder}进行{order.MaterialCode}产品信息配置";
                continue;
            }

            var missing = ModuleConfigError(equip.EquipmentCode, content.OrderNo, order, config);
            if (missing is not null)
            {
                item.ResultFlag = false;
                item.Message = missing;
                continue;
            }

            var seq = db.Queryable<PomSaleOrderModuleConfigSeq>()
                .Where(row => row.DeleteFlag == 0 && row.ConfigNid == config.Nid)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            var now = DateTime.Now;
            if (seq is null)
            {
                seq = new PomSaleOrderModuleConfigSeq
                {
                    Nid = Guid.NewGuid().ToString(),
                    ConfigNid = config.Nid,
                    CurrCount = 0,
                    DeleteFlag = 0,
                    CreateBy = equip.EquipmentCode,
                    CreateTime = now,
                };
                db.Insertable(seq).ExecuteCommand();
            }

            seq.CurrCount++;
            db.Updateable<PomSaleOrderModuleConfigSeq>()
                .SetColumns(row => row.CurrCount == seq.CurrCount)
                .SetColumns(row => row.ModifyBy == equip.EquipmentCode)
                .SetColumns(row => row.ModifyTime == now)
                .Where(row => row.Nid == seq.Nid)
                .ExecuteCommand();

            var shift = now.Hour >= 8 && now.Hour < 20 ? "D" : "N";
            var lot = $"{Pad(config.Manufacturer, 3)}{Pad(config.ProductType, 2)}{Pad(config.Spec, 3)}{Pad(config.Customer, 2)}{Pad(config.ProductNo, 1)}{Pad(config.Line, 1)}{shift}{Pad(config.LineLoction, 3)}{now:MMdd}{seq.CurrCount:0000}L";
            InsertSerial(lot, 9, equip.EquipmentCode, content.OrderNo, order.MaterialCode, equip.EquipmentCode ?? "");
            item.ResultFlag = true;
            item.Message = $"设备号:【{equip.EquipmentCode}】编码类型:【{equip.BarcodeType}】序列号:【{lot}】生成成功";
            item.BarcodeSNList.Add(new GetSerialNosBarcode { BarcodeSN = lot, BarcodeResult = true, BarcodeType = "4" });
        }

        return response;
    }

    private GetSerialNosResponse TakeModuleLot(GetSerialNosRequest? request)
    {
        var response = new GetSerialNosResponse();
        foreach (var equip in request?.EquipmentInfo ?? [])
        {
            var item = new GetSerialNosEquipmentResponse
            {
                EquipmentCode = equip.EquipmentCode,
                BarcodeType = equip.BarcodeType,
            };
            response.EquipmentInfo.Add(item);
            if (string.IsNullOrEmpty(equip.EquipmentCode))
            {
                item.ResultFlag = false;
                item.Message = "设备号为空";
                continue;
            }

            var dev = FindDev(equip.EquipmentCode);
            if (dev is null)
            {
                item.ResultFlag = false;
                item.Message = "暂无数据下发";
                continue;
            }

            var send = db.Queryable<PrdModuleLotOff>()
                .Where(row => row.DeleteFlag == 0 && row.IsDown == 0 && row.LineCode == (dev.Line ?? LineCode))
                .OrderBy(row => row.Seq)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            if (send is null)
            {
                item.ResultFlag = false;
                item.Message = "暂无数据下发";
                continue;
            }

            InsertSerial(send.LotNo ?? "", 9, equip.EquipmentCode, null, null, "5");
            db.Updateable<PrdModuleLotOff>().SetColumns(row => row.IsDown == 1).Where(row => row.Nid == send.Nid).ExecuteCommand();
            item.ResultFlag = true;
            item.Message = "";
            item.BarcodeSNList.Add(new GetSerialNosBarcode { BarcodeSN = send.LotNo, BarcodeResult = true, BarcodeType = "4" });
        }

        return response;
    }

    private static string? ModuleConfigError(string? equipmentCode, string? orderNo, PomOrder order, PomSaleOrderModuleConfig config)
    {
        if (config.NContainer == 0) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置每集装箱数量";
        if (config.NCluster == 0) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置每簇数量";
        if (string.IsNullOrEmpty(config.Manufacturer)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置厂商代码";
        if (string.IsNullOrEmpty(config.ProductType)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置产品类型代码";
        if (string.IsNullOrEmpty(config.BatteryType)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置电池类型";
        if (string.IsNullOrEmpty(config.Spec)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置规格代码";
        if (string.IsNullOrEmpty(config.Customer)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置客户代码";
        if (string.IsNullOrEmpty(config.ProductNo)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置产品序列号";
        if (string.IsNullOrEmpty(config.Line)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置产线代码";
        if (string.IsNullOrEmpty(config.LineLoction)) return $"设备编号:{equipmentCode}的在制工单:{orderNo}销售订单:{order.SaleOrder}的{order.MaterialCode}产品信息未配置产线生产地址";
        return null;
    }

    private void ConsumeStock(string? labelNo, decimal quantity)
    {
        if (string.IsNullOrEmpty(labelNo) || quantity <= 0)
        {
            return;
        }

        var stock = db.Queryable<MmMaterialStockDetail>()
            .Where(row => row.MaterialBatch == labelNo)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        if (stock is null)
        {
            throw new InvalidOperationException("物料在MES库存中不存在.");
        }

        var remain = stock.RemainQty - quantity;
        db.Updateable<MmMaterialStockDetail>()
            .SetColumns(row => row.RemainQty == remain)
            .SetColumns(row => row.ModifyTime == DateTime.Now)
            .Where(row => row.Nid == stock.Nid)
            .ExecuteCommand();
    }

    private VPrdResourceContent? FindResource(string? equipmentCode)
    {
        return db.Queryable<VPrdResourceContent>()
            .Where(row => row.DeleteFlag == 0 && row.EquipmentCode == equipmentCode)
            .Take(1)
            .ToList()
            .FirstOrDefault();
    }

    private PrdResourceContent? FindContent(string? equipmentCode)
    {
        return db.Queryable<PrdResourceContent>()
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

    private PrdWipCell? FindWip(string lotNo)
    {
        return db.Queryable<PrdWipCell>()
            .Where(row => row.DeleteFlag == 0 && row.LotNo == lotNo)
            .Take(1)
            .ToList()
            .FirstOrDefault();
    }

    private void InsertSerial(string lot, int type, string? equipmentCode, string? orderNo, string? material, string createdBy)
    {
        db.Insertable(new PrdNewSerialNo
        {
            Nid = Guid.NewGuid().ToString(),
            LotNo = lot,
            LotType = type,
            EquipmentCode = equipmentCode,
            ErpOrder = orderNo,
            MaterialCode = material,
            Status = 0,
            DeleteFlag = 0,
            CreateBy = createdBy,
            CreateTime = DateTime.Now,
        }).ExecuteCommand();
    }

    private int NextSerialCount(int lotType)
    {
        return db.Queryable<PrdNewSerialNo>().Count(row => row.LotType == lotType);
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
                Operation = CurrentOperation,
                Line = LineCode,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<EamDev>()
            .SetColumns(row => row.Operation == CurrentOperation)
            .SetColumns(row => row.Line == LineCode)
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void UpsertContent(string code)
    {
        var existing = FindContent(code);
        if (existing is null)
        {
            db.Insertable(new PrdResourceContent
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                OrderNo = OrderNo,
                MaterialCode = MaterialCode,
                ProcessNid = ProcessNid,
                ProcessVersion = "A",
                CurrOperation = CurrentOperation,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<PrdResourceContent>()
            .SetColumns(row => row.OrderNo == OrderNo)
            .SetColumns(row => row.MaterialCode == MaterialCode)
            .SetColumns(row => row.ProcessNid == ProcessNid)
            .SetColumns(row => row.ProcessVersion == "A")
            .SetColumns(row => row.CurrOperation == CurrentOperation)
            .Where(row => row.Nid == existing.Nid)
            .ExecuteCommand();
    }

    private void EnsureOrder()
    {
        if (db.Queryable<PomOrder>().Any(row => row.OrderNo == OrderNo))
        {
            return;
        }

        db.Insertable(new PomOrder
        {
            OrderNo = OrderNo,
            MaterialCode = MaterialCode,
            MaterialName = "试验电芯",
            SaleOrder = SaleOrder,
            OrderType = "0",
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureProcess()
    {
        if (!db.Queryable<PdmProcessOperation>().Any(row => row.ProcessNid == ProcessNid && row.OperationCode == FirstOperation))
        {
            db.Insertable(new PdmProcessOperation { Nid = Guid.NewGuid().ToString(), ProcessNid = ProcessNid, OperationCode = FirstOperation, OperationSequence = 10, DeleteFlag = 0 }).ExecuteCommand();
        }

        if (!db.Queryable<PdmProcessOperation>().Any(row => row.ProcessNid == ProcessNid && row.OperationCode == CurrentOperation))
        {
            db.Insertable(new PdmProcessOperation { Nid = Guid.NewGuid().ToString(), ProcessNid = ProcessNid, OperationCode = CurrentOperation, OperationSequence = 20, DeleteFlag = 0 }).ExecuteCommand();
        }
    }

    private void EnsureMapping()
    {
        foreach (var operation in new[] { FirstOperation, CurrentOperation })
        {
            if (db.Queryable<PrdOperationMapping>().Any(row => row.DeleteFlag == 0 && row.OperationCode == operation))
            {
                continue;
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
    }

    private void EnsureConfig(string code)
    {
        var existing = db.Queryable<PrdOperationConfiguration>().Where(row => row.EquipmentCode == code && row.DeleteFlag == 0).Take(1).ToList().FirstOrDefault();
        if (existing is null)
        {
            db.Insertable(new PrdOperationConfiguration
            {
                Nid = Guid.NewGuid().ToString(),
                EquipmentCode = code,
                IsCheckInbound = 1,
                IsCheckOutboundDuration = 0,
                DeleteFlag = 0,
            }).ExecuteCommand();
        }
    }

    private void EnsureContainer(string tray)
    {
        if (db.Queryable<BasContainer>().Any(row => row.DeleteFlag == 0 && row.ContainerCode == tray))
        {
            return;
        }

        db.Insertable(new BasContainer
        {
            Nid = Guid.NewGuid().ToString(),
            ContainerCode = tray,
            QuantityMax = 50,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureTopRule(string code)
    {
        if (db.Queryable<PdmTopCodeRule>().Any(row => row.DeleteFlag == 0 && row.Ledger == code))
        {
            return;
        }

        db.Insertable(new PdmTopCodeRule
        {
            Nid = Guid.NewGuid().ToString(),
            Ledger = code,
            ProductType = "C",
            BatteryType = "L",
            ProductAddr = "D",
            Assamble = "A1",
            DeadTime = DateTime.Now.AddYears(1),
            Status = 1,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureModuleConfig()
    {
        if (db.Queryable<PomSaleOrderModuleConfig>().Any(row => row.DeleteFlag == 0 && row.SaleOrder == SaleOrder))
        {
            return;
        }

        db.Insertable(new PomSaleOrderModuleConfig
        {
            Nid = Guid.NewGuid().ToString(),
            SaleOrder = SaleOrder,
            NContainer = 10,
            NCluster = 2,
            NPack = 0,
            Manufacturer = "02C",
            ProductType = "20",
            BatteryType = "L",
            Spec = "C07",
            Customer = "MS",
            ProductNo = "3",
            Line = "Q",
            LineLoction = "D11",
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private void EnsureStock(string label)
    {
        var stock = db.Queryable<MmMaterialStockDetail>().Where(row => row.MaterialBatch == label).Take(1).ToList().FirstOrDefault();
        if (stock is null)
        {
            db.Insertable(new MmMaterialStockDetail
            {
                Nid = Guid.NewGuid().ToString(),
                MaterialBatch = label,
                MaterialCode = "MAT-01",
                RemainQty = 10,
                DeleteFlag = 0,
            }).ExecuteCommand();
            return;
        }

        db.Updateable<MmMaterialStockDetail>().SetColumns(row => row.RemainQty == 10).Where(row => row.Nid == stock.Nid).ExecuteCommand();
    }

    private void EnsureWip(string lot, string code)
    {
        if (FindWip(lot) is not null)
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
            CurrOperation = FirstOperation,
            OperationStatus = 2,
            WipStatus = 1,
            IsOk = 1,
            ReworkCount = 1,
            EquipmentCode = code,
            DeleteFlag = 0,
            CreateTime = DateTime.Now,
        }).ExecuteCommand();
        db.Insertable(new PrdWipPassCell
        {
            Nid = Guid.NewGuid().ToString(),
            LotNo = lot,
            OrderNo = OrderNo,
            CurrOperation = FirstOperation,
            OperationStatus = 2,
            EquipmentCode = code,
            DeleteFlag = 0,
            CreateTime = DateTime.Now,
        }).ExecuteCommand();
    }

    private void EnsurePara(string lot)
    {
        if (db.Queryable<PrdParaCell>().Any(row => row.LotNo == lot && row.ParamCode == "FIRSTEA2006"))
        {
            return;
        }

        var now = DateTime.Now;
        db.Insertable(new PrdParaCell { Nid = Guid.NewGuid().ToString(), LotNo = lot, ParamCode = "FIRSTEA2006", CollectValue = "12.3", CreateTime = now, DeleteFlag = 0 }).ExecuteCommand();
        db.Insertable(new PrdParaCell { Nid = Guid.NewGuid().ToString(), LotNo = lot, ParamCode = "FIRSTEA2007", CollectValue = "12.8", CreateTime = now, DeleteFlag = 0 }).ExecuteCommand();
        db.Insertable(new PrdParaCell { Nid = Guid.NewGuid().ToString(), LotNo = lot, ParamCode = "FIRSTEB2003", CollectValue = "13.1", CreateTime = now, DeleteFlag = 0 }).ExecuteCommand();
    }

    private void EnsureModuleLot()
    {
        if (db.Queryable<PrdModuleLotOff>().Any(row => row.DeleteFlag == 0 && row.IsDown == 0 && row.LineCode == LineCode))
        {
            return;
        }

        db.Insertable(new PrdModuleLotOff
        {
            Nid = Guid.NewGuid().ToString(),
            LineCode = LineCode,
            OldLotNo = "MZ-OLD-01",
            LotNo = "MZ-NEW-01",
            Seq = 1,
            IsDown = 0,
            DeleteFlag = 0,
        }).ExecuteCommand();
    }

    private static string? LatestPara(List<PrdParaCell> paras, string code)
    {
        return paras.Where(row => row.ParamCode == code).OrderByDescending(row => row.CreateTime).Select(row => row.CollectValue).FirstOrDefault();
    }

    private static decimal ParseDecimal(string? text)
    {
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0m;
    }

    private static string Pad(string? text, int length)
    {
        var value = text ?? "";
        return value.Length >= length ? value[..length] : value.PadRight(length, '0');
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
