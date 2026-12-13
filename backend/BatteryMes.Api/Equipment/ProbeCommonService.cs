using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using SqlSugar;

namespace BatteryMes.Api.Equipment;

public sealed class ProbeCommonService(ISqlSugarClient db, ILogger<ProbeCommonService> logger)
{
    public DeviceReturnResult Test()
    {
        return new DeviceReturnResult
        {
            Message = "server ip:" + ServerIp(),
        };
    }

    public DeviceReturnResult Test2()
    {
        return new DeviceReturnResult
        {
            successed = true,
            Message = "Test is ok",
        };
    }

    public DeviceReturnResult SendDataToMES(string? source, string? type, JsonElement? value)
    {
        var result = new DeviceReturnResult();
        var messageId = "";
        try
        {
            if (value is null || value.Value.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
            {
                throw new InvalidOperationException("请求体不能为空");
            }

            var body = value.Value;
            var messageSource = string.IsNullOrWhiteSpace(source) ? ReadText(body, "source") : source.Trim();
            if (string.IsNullOrWhiteSpace(messageSource))
            {
                messageSource = "SCADA";
            }

            var messageType = string.IsNullOrWhiteSpace(type) ? ReadText(body, "type") : type.Trim();
            if (string.IsNullOrWhiteSpace(messageType))
            {
                messageType = ReadText(body, "MESSAGE_TYPE");
            }

            messageId = ReadText(body, "MESSAGE_ID") ?? "";
            if (string.IsNullOrWhiteSpace(messageId))
            {
                throw new InvalidOperationException("MESSAGE_ID不能为空");
            }

            var exists = db.Queryable<SysMessageInMes>().Any(row => row.MessageNumber == messageId && row.DeleteFlag == 0);
            if (!exists)
            {
                var now = DateTime.Now;
                db.Insertable(new SysMessageInMes
                {
                    RecvId = Guid.NewGuid().ToString(),
                    MessageNumber = messageId,
                    MessageSource = messageSource,
                    MessageType = messageType,
                    MessageContent = body.GetRawText(),
                    DoStatus = 0,
                    RetryNum = 0,
                    ReceiveTime = now,
                    CreateBy = "AutoGate.WebAPI",
                    CreateTime = now,
                    DeleteFlag = 0,
                    ArchiveFlag = 0,
                }).ExecuteCommand();
            }

            result.successed = true;
            result.ErrorCode = 0;
            result.Message = "successed!";
            result.ActionCode = messageId;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "SendDataToMES 失败");
            result.successed = false;
            result.ErrorCode = -1;
            result.Message = ex.Message;
            result.ActionCode = messageId;
        }

        return result;
    }

    public DeviceReturnResult TestPgSql()
    {
        var result = new DeviceReturnResult { successed = true };
        try
        {
            result.data = db.Queryable<RealTimeData>()
                .OrderByDescending(row => row.CollectionTime)
                .Take(100)
                .ToList()
                .Select(row => new
                {
                    equipment_code = row.EquipmentCode,
                    channel_no = row.ChannelNo,
                    lot_no = row.LotNo,
                    collection_time = row.CollectionTime,
                    paramter_code = row.ParamterCode,
                    value = row.Value,
                })
                .ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "TestPgSql 失败");
        }

        return result;
    }

    public object SeedProbe(string? equipmentCode)
    {
        var code = string.IsNullOrWhiteSpace(equipmentCode) ? "TEST-PROBE-01" : equipmentCode.Trim();
        db.Insertable(new RealTimeData
        {
            Nid = Guid.NewGuid().ToString(),
            EquipmentCode = code,
            ChannelNo = "CH-PROBE",
            LotNo = "CELL-PROBE-01",
            CollectionTime = DateTime.Now,
            ParamterCode = "PROBE2001",
            Value = "1.0",
            CreateTime = DateTime.Now,
        }).ExecuteCommand();
        return new { message = "已放一条实时数据。探测接口和 Common 入站都可以接着发。" };
    }

    public object? TrySnapshot(string? equipmentCode, string? topic)
    {
        var code = equipmentCode?.Trim() ?? "";
        return topic switch
        {
            "send-data" => new { rows = db.Queryable<SysMessageInMes>().Where(row => row.DeleteFlag == 0).OrderByDescending(row => row.CreateTime).Take(8).ToList() },
            "test-pgsql" => new { rows = db.Queryable<RealTimeData>().Where(row => row.EquipmentCode == code).OrderByDescending(row => row.CollectionTime).Take(8).ToList() },
            _ => null,
        };
    }

    private static string ServerIp()
    {
        try
        {
            foreach (var address in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (address.AddressFamily == AddressFamily.InterNetwork)
                {
                    return address.ToString();
                }
            }
        }
        catch (Exception)
        {
        }

        return IPAddress.Loopback.ToString();
    }

    private static string? ReadText(JsonElement body, string name)
    {
        if (body.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (var property in body.EnumerateObject())
        {
            if (!string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return property.Value.ValueKind == JsonValueKind.String ? property.Value.GetString() : property.Value.ToString();
        }

        return null;
    }
}
