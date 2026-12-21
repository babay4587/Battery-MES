using BatteryMes.Api.Data;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Process;

public sealed class PdmOperationService(ISqlSugarClient db)
{
    public PageResult<PdmOperationDto> Query(string? operationCode, string? operationName, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PdmOperationMaster>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(operationCode))
        {
            var code = operationCode.Trim();
            query = query.Where(item => item.OperationCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(operationName))
        {
            var name = operationName.Trim();
            query = query.Where(item => item.OperationName != null && item.OperationName.Contains(name));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.Sequence).OrderBy(item => item.OperationCode).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<PdmOperationDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public IReadOnlyList<PdmOperationOptionDto> Options()
    {
        return db.Queryable<PdmOperationMaster>()
            .Where(item => item.DeleteFlag == 0)
            .OrderBy(item => item.OperationCode)
            .ToList()
            .Select(item => new PdmOperationOptionDto(item.OperationNid, item.OperationCode, item.OperationName ?? ""))
            .ToList();
    }

    public PdmOperationDto Create(SavePdmOperationRequest request, string user)
    {
        var code = Require(request.OperationCode, "请输入工序编码");
        var name = Require(request.OperationName, "请输入工序名称");
        EnsureUnique(code, name, null);
        var row = new PdmOperationMaster
        {
            OperationNid = Guid.NewGuid().ToString(),
            DeleteFlag = 0,
            ArchiveFlag = 0,
            DoStatus = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        Apply(row, request, code, name);
        db.Insertable(row).ExecuteCommand();
        return Map(row);
    }

    public PdmOperationDto Update(string operationNid, SavePdmOperationRequest request, string user)
    {
        var row = FindActive(operationNid);
        var code = Require(request.OperationCode, "请输入工序编码");
        var name = Require(request.OperationName, "请输入工序名称");
        EnsureUnique(code, name, operationNid);
        Apply(row, request, code, name);
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return Map(row);
    }

    public void Delete(string operationNid, string user)
    {
        var row = FindActive(operationNid);
        var used = db.Queryable<PdmProcessOperationMaster>()
            .Any(item => item.DeleteFlag == 0 && item.OperationCode == row.OperationCode);
        if (used)
        {
            throw new AppException(400, "还有工艺路线在使用这个工序，不能删除");
        }

        row.DeleteFlag = 1;
        row.DeleteTime = DateTime.Now;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
    }

    private PdmOperationMaster FindActive(string operationNid)
    {
        return db.Queryable<PdmOperationMaster>()
                .Where(item => item.OperationNid == operationNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "工序不存在");
    }

    private void EnsureUnique(string code, string name, string? excludeNid)
    {
        var codeQuery = db.Queryable<PdmOperationMaster>().Where(item => item.DeleteFlag == 0 && item.OperationCode == code);
        var nameQuery = db.Queryable<PdmOperationMaster>().Where(item => item.DeleteFlag == 0 && item.OperationName == name);
        if (!string.IsNullOrWhiteSpace(excludeNid))
        {
            codeQuery = codeQuery.Where(item => item.OperationNid != excludeNid);
            nameQuery = nameQuery.Where(item => item.OperationNid != excludeNid);
        }

        if (codeQuery.Any()) throw new AppException(400, "工序编码已存在");
        if (nameQuery.Any()) throw new AppException(400, "工序名称已存在");
    }

    private static void Apply(PdmOperationMaster row, SavePdmOperationRequest request, string code, string name)
    {
        row.OperationCode = code;
        row.OperationName = name;
        row.OperationDesc = Clean(request.OperationDesc);
        row.OperationType = Clean(request.OperationType);
        row.Sequence = request.Sequence;
        row.Plant = Clean(request.Plant);
        row.WorkCenterCode = Clean(request.WorkCenterCode);
        row.WorkCenterName = Clean(request.WorkCenterName);
        row.IsSelfOperation = request.IsSelfOperation;
        row.IsMustOperation = request.IsMustOperation;
        row.IsKeyOperation = request.IsKeyOperation;
        row.IsRecipeMgt = request.IsRecipeMgt;
    }

    private static PdmOperationDto Map(PdmOperationMaster row) => new(
        row.OperationNid, row.OperationCode, row.OperationName, row.OperationDesc, row.OperationType, row.Sequence,
        row.Plant, row.WorkCenterCode, row.WorkCenterName, row.IsSelfOperation, row.IsMustOperation, row.IsKeyOperation, row.IsRecipeMgt);

    private static string Require(string? value, string message)
    {
        var text = value?.Trim() ?? "";
        if (text.Length == 0) throw new AppException(400, message);
        return text;
    }

    private static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
