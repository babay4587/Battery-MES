using BatteryMes.Api.Data;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Process;

public sealed class PdmProcessMasterService(ISqlSugarClient db)
{
    public PageResult<PdmProcessDto> Query(string? processCode, string? materialCode, string? materialName, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PdmProcessMaster>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(processCode))
        {
            var code = processCode.Trim();
            query = query.Where(item => item.ProcessCode != null && item.ProcessCode.Contains(code));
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

        var total = 0;
        var rows = query.OrderBy(item => item.ProcessCode).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<PdmProcessDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public PdmProcessDto Create(SavePdmProcessRequest request, string user)
    {
        var processCode = Require(request.ProcessCode, "请输入工艺路线编号");
        var processVersion = Require(request.ProcessVersion, "请输入工艺路线版本");
        var material = RequireMaterial(request.MaterialCode);
        EnsureUnique(processCode, processVersion, null);
        var row = new PdmProcessMaster
        {
            ProcessNid = Guid.NewGuid().ToString(),
            RevisionStatus = request.RevisionStatus ?? 0,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        Apply(row, request, processCode, processVersion, material);
        db.Insertable(row).ExecuteCommand();
        return Map(row);
    }

    public PdmProcessDto Update(string processNid, SavePdmProcessRequest request, string user)
    {
        var row = FindActive(processNid);
        var processCode = Require(request.ProcessCode, "请输入工艺路线编号");
        var processVersion = Require(request.ProcessVersion, "请输入工艺路线版本");
        var material = RequireMaterial(request.MaterialCode);
        EnsureUnique(processCode, processVersion, processNid);
        Apply(row, request, processCode, processVersion, material);
        row.RevisionStatus = request.RevisionStatus ?? row.RevisionStatus;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return Map(row);
    }

    public void Delete(string processNid, string user)
    {
        var row = FindActive(processNid);
        var now = DateTime.Now;
        row.DeleteFlag = 1;
        row.DeleteTime = now;
        row.ModifyBy = user;
        row.ModifyTime = now;
        db.Updateable(row).ExecuteCommand();
        db.Updateable<PdmProcessOperationMaster>()
            .SetColumns(item => new PdmProcessOperationMaster { DeleteFlag = 1, DeleteTime = now, ModifyBy = user, ModifyTime = now })
            .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0)
            .ExecuteCommand();
    }

    public IReadOnlyList<PdmProcessOperationDto> Operations(string processNid)
    {
        FindActive(processNid);
        return db.Queryable<PdmProcessOperationMaster>()
            .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0)
            .OrderBy(item => item.OperationSequence)
            .ToList()
            .Select(MapOperation)
            .ToList();
    }

    public PdmProcessOperationDto AddOperation(string processNid, SavePdmProcessOperationRequest request, string user)
    {
        FindActive(processNid);
        var operation = RequireOperation(request.OperationCode);
        var nid = Guid.NewGuid().ToString();
        var sequence = request.OperationSequence ?? NextSequence(processNid);
        var row = new PdmProcessOperationMaster
        {
            Nid = nid,
            ProcessOpNid = nid,
            ProcessNid = processNid,
            OperationSequence = sequence,
            OperationCode = operation.OperationCode,
            OperationName = Clean(request.OperationName) ?? operation.OperationName,
            OperationDesc = Clean(request.OperationDesc) ?? operation.OperationDesc,
            WorkCenterCode = Clean(request.WorkCenterCode) ?? operation.WorkCenterCode,
            WorkCenterName = Clean(request.WorkCenterName) ?? operation.WorkCenterName,
            IsFirst = request.IsFirst,
            IsLast = request.IsLast,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        db.Insertable(row).ExecuteCommand();
        return MapOperation(row);
    }

    public PdmProcessOperationDto UpdateOperation(string processNid, string processOpNid, SavePdmProcessOperationRequest request, string user)
    {
        FindActive(processNid);
        var row = FindOperation(processNid, processOpNid);
        var operation = RequireOperation(request.OperationCode ?? row.OperationCode);
        row.OperationSequence = request.OperationSequence ?? row.OperationSequence;
        row.OperationCode = operation.OperationCode;
        row.OperationName = Clean(request.OperationName) ?? operation.OperationName;
        row.OperationDesc = Clean(request.OperationDesc);
        row.WorkCenterCode = Clean(request.WorkCenterCode);
        row.WorkCenterName = Clean(request.WorkCenterName);
        row.IsFirst = request.IsFirst;
        row.IsLast = request.IsLast;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return MapOperation(row);
    }

    public void DeleteOperation(string processNid, string processOpNid, string user)
    {
        FindActive(processNid);
        var row = FindOperation(processNid, processOpNid);
        row.DeleteFlag = 1;
        row.DeleteTime = DateTime.Now;
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
    }

    public IReadOnlyList<MaterialOptionDto> MaterialOptions()
    {
        return db.Queryable<BasMaterial>()
            .Where(item => item.DeleteFlag == 0 && item.MaterialCode != null && item.MaterialCode != "")
            .OrderBy(item => item.MaterialCode)
            .ToList()
            .Select(item => new MaterialOptionDto(item.MaterialCode ?? "", item.MaterialName ?? "", item.BasicUom))
            .ToList();
    }

    private PdmProcessMaster FindActive(string processNid)
    {
        return db.Queryable<PdmProcessMaster>()
                .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "工艺路线不存在");
    }

    private PdmProcessOperationMaster FindOperation(string processNid, string processOpNid)
    {
        return db.Queryable<PdmProcessOperationMaster>()
                .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0 && (item.ProcessOpNid == processOpNid || item.Nid == processOpNid))
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "工艺工序不存在");
    }

    private void EnsureUnique(string processCode, string processVersion, string? excludeNid)
    {
        var query = db.Queryable<PdmProcessMaster>()
            .Where(item => item.DeleteFlag == 0 && item.ProcessCode == processCode && item.ProcessVersion == processVersion);
        if (!string.IsNullOrWhiteSpace(excludeNid))
        {
            query = query.Where(item => item.ProcessNid != excludeNid);
        }

        if (query.Any()) throw new AppException(400, "工艺路线编号和版本已存在");
    }

    private BasMaterial RequireMaterial(string? materialCode)
    {
        var code = Require(materialCode, "请选择产品物料");
        return db.Queryable<BasMaterial>()
                .Where(item => item.DeleteFlag == 0 && item.MaterialCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "产品物料不存在，请先维护物料主数据");
    }

    private PdmOperationMaster RequireOperation(string? operationCode)
    {
        var code = Require(operationCode, "请选择工序");
        return db.Queryable<PdmOperationMaster>()
                .Where(item => item.DeleteFlag == 0 && item.OperationCode == code)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "工序不存在，请先维护工序");
    }

    private int NextSequence(string processNid)
    {
        var last = db.Queryable<PdmProcessOperationMaster>()
            .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0)
            .OrderBy(item => item.OperationSequence, OrderByType.Desc)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        return (last?.OperationSequence ?? 0) + 10;
    }

    private static void Apply(PdmProcessMaster row, SavePdmProcessRequest request, string processCode, string processVersion, BasMaterial material)
    {
        row.Plant = Clean(request.Plant);
        row.ProductionLine = Clean(request.ProductionLine);
        row.MaterialCode = material.MaterialCode;
        row.MaterialName = Clean(request.MaterialName) ?? material.MaterialName;
        row.ProcessCode = processCode;
        row.ProcessVersion = processVersion;
        row.BomVersion = Clean(request.BomVersion);
        row.ProcessType = request.ProcessType;
    }

    private static PdmProcessDto Map(PdmProcessMaster row) => new(
        row.ProcessNid, row.Plant, row.ProductionLine, row.MaterialCode, row.MaterialName, row.ProcessCode,
        row.ProcessVersion, row.BomVersion, row.RevisionStatus, row.ProcessType);

    private static PdmProcessOperationDto MapOperation(PdmProcessOperationMaster row) => new(
        row.ProcessOpNid ?? row.Nid, row.ProcessNid, row.OperationSequence, row.OperationCode, row.OperationName,
        row.OperationDesc, row.WorkCenterCode, row.WorkCenterName, row.IsFirst, row.IsLast);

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
