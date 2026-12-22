using BatteryMes.Api.Data;
using BatteryMes.Api.MasterData;
using SqlSugar;

namespace BatteryMes.Api.Process;

public sealed class PdmRecipeService(ISqlSugarClient db)
{
    public PageResult<PdmRecipeDto> Query(
        string? recipeCode,
        string? recipeName,
        string? materialCode,
        string? processCode,
        int pageIndex,
        int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
        var query = db.Queryable<PdmRecipeMaster>().Where(item => item.DeleteFlag == 0);
        if (!string.IsNullOrWhiteSpace(recipeCode))
        {
            var code = recipeCode.Trim();
            query = query.Where(item => item.RecipeCode != null && item.RecipeCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(recipeName))
        {
            var name = recipeName.Trim();
            query = query.Where(item => item.RecipeName != null && item.RecipeName.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(materialCode))
        {
            var code = materialCode.Trim();
            query = query.Where(item => item.MaterialCode != null && item.MaterialCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(processCode))
        {
            var code = processCode.Trim();
            var processNids = db.Queryable<PdmProcessMaster>()
                .Where(item => item.DeleteFlag == 0 && item.ProcessCode != null && item.ProcessCode.Contains(code))
                .Select(item => item.ProcessNid)
                .ToList();
            query = query.Where(item => processNids.Contains(item.ProcessNid));
        }

        var total = 0;
        var rows = query.OrderBy(item => item.RecipeCode).ToPageList(pageIndex, pageSize, ref total);
        return new PageResult<PdmRecipeDto>(rows.Select(Map).ToList(), total, pageIndex, pageSize);
    }

    public PdmRecipeDto Get(string recipeNid)
    {
        return Map(FindActive(recipeNid));
    }

    public PdmRecipeDto Create(SavePdmRecipeRequest request, string user)
    {
        var process = FindProcess(Require(request.ProcessNid, "请选择工艺路线"));
        var operation = FindProcessOperation(process.ProcessNid, Require(request.ProcessOpNid, "请选择工艺工序"));
        var recipeName = Require(request.RecipeName, "请输入配方名称");
        var recipeCode = string.IsNullOrWhiteSpace(request.RecipeCode)
            ? $"P{DateTime.Now:yyMMddHHmmssfff}"
            : request.RecipeCode.Trim();
        EnsureUniqueCode(recipeCode, null);

        var materialCode = FirstNonEmpty(request.MaterialCode, process.MaterialCode);
        var materialName = FirstNonEmpty(request.MaterialName, process.MaterialName);
        var nid = Guid.NewGuid().ToString();
        var row = new PdmRecipeMaster
        {
            RecipeNid = nid,
            Plant = TrimOrNull(request.Plant) ?? process.Plant,
            RecipeCode = recipeCode,
            RecipeName = recipeName,
            MaterialCode = materialCode,
            MaterialName = materialName,
            ProcessNid = process.ProcessNid,
            ProcessVersion = FirstNonEmpty(request.ProcessVersion, process.ProcessVersion),
            ProcessOpNid = operation.ProcessOpNid ?? operation.Nid,
            Status = 0,
            Remark = TrimOrNull(request.Remark),
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        db.Insertable(row).ExecuteCommand();
        return Map(row);
    }

    public PdmRecipeDto Update(string recipeNid, SavePdmRecipeRequest request, string user)
    {
        var row = FindActive(recipeNid);
        var process = FindProcess(Require(request.ProcessNid, "请选择工艺路线"));
        var operation = FindProcessOperation(process.ProcessNid, Require(request.ProcessOpNid, "请选择工艺工序"));
        var recipeName = Require(request.RecipeName, "请输入配方名称");
        var recipeCode = Require(request.RecipeCode, "请输入配方编码");
        EnsureUniqueCode(recipeCode, recipeNid);

        row.Plant = TrimOrNull(request.Plant) ?? process.Plant;
        row.RecipeCode = recipeCode;
        row.RecipeName = recipeName;
        row.MaterialCode = FirstNonEmpty(request.MaterialCode, process.MaterialCode);
        row.MaterialName = FirstNonEmpty(request.MaterialName, process.MaterialName);
        row.ProcessNid = process.ProcessNid;
        row.ProcessVersion = FirstNonEmpty(request.ProcessVersion, process.ProcessVersion);
        row.ProcessOpNid = operation.ProcessOpNid ?? operation.Nid;
        row.Remark = TrimOrNull(request.Remark);
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return Map(row);
    }

    public PdmRecipeDto Copy(string recipeNid, string user)
    {
        var source = FindActive(recipeNid);
        var recipeCode = NextRecipeCode(source.RecipeCode);
        var nid = Guid.NewGuid().ToString();
        var now = DateTime.Now;
        var row = new PdmRecipeMaster
        {
            RecipeNid = nid,
            Plant = source.Plant,
            RecipeCode = recipeCode,
            RecipeName = source.RecipeName,
            MaterialCode = source.MaterialCode,
            MaterialName = source.MaterialName,
            ProcessNid = source.ProcessNid,
            ProcessVersion = source.ProcessVersion,
            ProcessOpNid = source.ProcessOpNid,
            Status = 0,
            Remark = source.Remark,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = now,
        };

        var steps = db.Queryable<PdmRecipeStepMaster>()
            .Where(item => item.DeleteFlag == 0 && item.RecipeNid == recipeNid)
            .OrderBy(item => item.StepSequence)
            .ToList()
            .Select(item => CloneStep(item, nid, user, now))
            .ToList();

        try
        {
            db.Ado.BeginTran();
            db.Insertable(row).ExecuteCommand();
            if (steps.Count > 0)
            {
                db.Insertable(steps).ExecuteCommand();
            }

            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }

        return Map(row);
    }

    public void Delete(string recipeNid, string user)
    {
        var row = FindActive(recipeNid);
        var now = DateTime.Now;
        try
        {
            db.Ado.BeginTran();
            row.DeleteFlag = 1;
            row.DeleteTime = now;
            row.ModifyBy = user;
            row.ModifyTime = now;
            db.Updateable(row).ExecuteCommand();
            db.Updateable<PdmRecipeStepMaster>()
                .SetColumns(item => new PdmRecipeStepMaster
                {
                    DeleteFlag = 1,
                    DeleteTime = now,
                    ModifyBy = user,
                    ModifyTime = now,
                })
                .Where(item => item.RecipeNid == recipeNid && item.DeleteFlag == 0)
                .ExecuteCommand();
            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }
    }

    public IReadOnlyList<PdmRecipeStepDto> Steps(string recipeNid)
    {
        FindActive(recipeNid);
        return db.Queryable<PdmRecipeStepMaster>()
            .Where(item => item.DeleteFlag == 0 && item.RecipeNid == recipeNid)
            .OrderBy(item => item.StepSequence)
            .OrderBy(item => item.StepType)
            .ToList()
            .Select(MapStep)
            .ToList();
    }

    public PdmRecipeStepDto CreateStep(string recipeNid, SavePdmRecipeStepRequest request, string user)
    {
        FindActive(recipeNid);
        var stepType = request.StepType is 0 or 1 ? request.StepType.Value : throw new AppException(400, "工步类型只能是投料或参数");
        var sequence = request.StepSequence is > 0 ? request.StepSequence.Value : NextSequence(recipeNid);
        EnsureUniqueSequence(recipeNid, sequence, stepType, null);
        ValidateStep(stepType, request);

        var nid = Guid.NewGuid().ToString();
        var row = new PdmRecipeStepMaster
        {
            Nid = nid,
            RecipeStepNid = nid,
            RecipeNid = recipeNid,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = DateTime.Now,
        };
        ApplyStep(row, request, stepType, sequence);
        db.Insertable(row).ExecuteCommand();
        return MapStep(row);
    }

    public PdmRecipeStepDto UpdateStep(string recipeNid, string recipeStepNid, SavePdmRecipeStepRequest request, string user)
    {
        FindActive(recipeNid);
        var row = FindStep(recipeNid, recipeStepNid);
        var stepType = request.StepType is 0 or 1 ? request.StepType.Value : row.StepType;
        var sequence = request.StepSequence is > 0 ? request.StepSequence.Value : row.StepSequence;
        EnsureUniqueSequence(recipeNid, sequence, stepType, row.Nid);
        ValidateStep(stepType, request);
        ApplyStep(row, request, stepType, sequence);
        row.ModifyBy = user;
        row.ModifyTime = DateTime.Now;
        db.Updateable(row).ExecuteCommand();
        return MapStep(row);
    }

    public IReadOnlyList<PdmRecipeProcessOptionDto> ProcessOptions()
    {
        return db.Queryable<PdmProcessMaster>()
            .Where(item => item.DeleteFlag == 0)
            .OrderBy(item => item.ProcessCode)
            .ToList()
            .Select(item => new PdmRecipeProcessOptionDto(
                item.ProcessNid,
                item.ProcessCode,
                item.ProcessVersion,
                item.MaterialCode,
                item.MaterialName))
            .ToList();
    }

    public IReadOnlyList<PdmRecipeProcessOpOptionDto> ProcessOperationOptions(string processNid)
    {
        FindProcess(processNid);
        return db.Queryable<PdmProcessOperationMaster>()
            .Where(item => item.DeleteFlag == 0 && item.ProcessNid == processNid)
            .OrderBy(item => item.OperationSequence)
            .ToList()
            .Select(item => new PdmRecipeProcessOpOptionDto(
                item.ProcessOpNid ?? item.Nid,
                item.OperationCode,
                item.OperationName,
                item.OperationSequence))
            .ToList();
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

    private PdmRecipeDto Map(PdmRecipeMaster row)
    {
        var process = db.Queryable<PdmProcessMaster>()
            .Where(item => item.ProcessNid == row.ProcessNid)
            .Take(1)
            .ToList()
            .FirstOrDefault();
        var operation = string.IsNullOrWhiteSpace(row.ProcessOpNid)
            ? null
            : db.Queryable<PdmProcessOperationMaster>()
                .Where(item => item.ProcessNid == row.ProcessNid && (item.ProcessOpNid == row.ProcessOpNid || item.Nid == row.ProcessOpNid))
                .Take(1)
                .ToList()
                .FirstOrDefault();
        return new PdmRecipeDto(
            row.RecipeNid,
            row.Plant,
            row.RecipeCode,
            row.RecipeName,
            row.MaterialCode,
            row.MaterialName,
            row.ProcessNid,
            process?.ProcessCode,
            row.ProcessVersion ?? process?.ProcessVersion,
            row.ProcessOpNid,
            operation?.OperationCode,
            operation?.OperationName,
            row.Status,
            row.Remark,
            row.CreateBy,
            row.CreateTime,
            row.ModifyBy,
            row.ModifyTime);
    }

    private static PdmRecipeStepDto MapStep(PdmRecipeStepMaster row)
    {
        return new PdmRecipeStepDto(
            row.RecipeStepNid ?? row.Nid,
            row.RecipeNid,
            row.StepSequence,
            row.StepClass,
            row.StepType,
            row.MaterialCode,
            row.MaterialName,
            row.Quantity,
            row.BasicUom,
            row.FeedingPortNo,
            row.ParamCode,
            row.ParamName,
            row.ParamDesc,
            row.TargetValue,
            row.UpperValue,
            row.LowerValue,
            row.UpperControlLimit,
            row.LowerControlLimit,
            row.IsUpload);
    }

    private void ApplyStep(PdmRecipeStepMaster row, SavePdmRecipeStepRequest request, int stepType, int sequence)
    {
        row.StepSequence = sequence;
        row.StepType = stepType;
        row.StepClass = TrimOrNull(request.StepClass) ?? (stepType == 0 ? "FEED" : "PARAM");
        row.IsUpload = request.IsUpload ?? row.IsUpload;
        if (stepType == 0)
        {
            var materialCode = Require(request.MaterialCode, "请选择投料物料");
            var material = db.Queryable<BasMaterial>()
                .Where(item => item.DeleteFlag == 0 && item.MaterialCode == materialCode)
                .Take(1)
                .ToList()
                .FirstOrDefault();
            row.MaterialCode = materialCode;
            row.MaterialName = FirstNonEmpty(request.MaterialName, material?.MaterialName);
            row.Quantity = Require(request.Quantity, "请输入投料数量");
            row.BasicUom = FirstNonEmpty(request.BasicUom, material?.BasicUom);
            row.FeedingPortNo = TrimOrNull(request.FeedingPortNo);
            row.ParamCode = null;
            row.ParamName = null;
            row.ParamDesc = null;
            row.TargetValue = null;
            row.UpperValue = null;
            row.LowerValue = null;
            row.UpperControlLimit = null;
            row.LowerControlLimit = null;
            return;
        }

        row.ParamCode = Require(request.ParamCode, "请输入参数编码");
        row.ParamName = Require(request.ParamName, "请输入参数名称");
        row.ParamDesc = TrimOrNull(request.ParamDesc);
        row.TargetValue = TrimOrNull(request.TargetValue);
        row.UpperValue = TrimOrNull(request.UpperValue);
        row.LowerValue = TrimOrNull(request.LowerValue);
        row.UpperControlLimit = TrimOrNull(request.UpperControlLimit);
        row.LowerControlLimit = TrimOrNull(request.LowerControlLimit);
        row.BasicUom = TrimOrNull(request.BasicUom);
        row.MaterialCode = null;
        row.MaterialName = null;
        row.Quantity = null;
        row.FeedingPortNo = null;
    }

    private static void ValidateStep(int stepType, SavePdmRecipeStepRequest request)
    {
        if (stepType == 0)
        {
            Require(request.MaterialCode, "请选择投料物料");
            Require(request.Quantity, "请输入投料数量");
            return;
        }

        Require(request.ParamCode, "请输入参数编码");
        Require(request.ParamName, "请输入参数名称");
    }

    private PdmRecipeMaster FindActive(string recipeNid)
    {
        return db.Queryable<PdmRecipeMaster>()
                .Where(item => item.RecipeNid == recipeNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "配方不存在");
    }

    private PdmRecipeStepMaster FindStep(string recipeNid, string recipeStepNid)
    {
        return db.Queryable<PdmRecipeStepMaster>()
                .Where(item => item.DeleteFlag == 0 && item.RecipeNid == recipeNid && (item.RecipeStepNid == recipeStepNid || item.Nid == recipeStepNid))
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(404, "配方步骤不存在");
    }

    private PdmProcessMaster FindProcess(string processNid)
    {
        return db.Queryable<PdmProcessMaster>()
                .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0)
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "工艺路线不存在");
    }

    private PdmProcessOperationMaster FindProcessOperation(string processNid, string processOpNid)
    {
        return db.Queryable<PdmProcessOperationMaster>()
                .Where(item => item.ProcessNid == processNid && item.DeleteFlag == 0 && (item.ProcessOpNid == processOpNid || item.Nid == processOpNid))
                .Take(1)
                .ToList()
                .FirstOrDefault()
            ?? throw new AppException(400, "工艺工序不存在");
    }

    private void EnsureUniqueCode(string recipeCode, string? excludeNid)
    {
        var query = db.Queryable<PdmRecipeMaster>()
            .Where(item => item.DeleteFlag == 0 && item.RecipeCode == recipeCode);
        if (!string.IsNullOrWhiteSpace(excludeNid))
        {
            query = query.Where(item => item.RecipeNid != excludeNid);
        }

        if (query.Any())
        {
            throw new AppException(400, "配方编号已存在");
        }
    }

    private void EnsureUniqueSequence(string recipeNid, int sequence, int stepType, string? excludeNid)
    {
        var query = db.Queryable<PdmRecipeStepMaster>()
            .Where(item => item.DeleteFlag == 0
                && item.RecipeNid == recipeNid
                && item.StepSequence == sequence
                && item.StepType == stepType);
        if (!string.IsNullOrWhiteSpace(excludeNid))
        {
            query = query.Where(item => item.Nid != excludeNid);
        }

        if (query.Any())
        {
            throw new AppException(400, "同一工步类型的执行顺序已存在");
        }
    }

    private string NextRecipeCode(string? sourceCode)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var recipeCode = $"P{DateTime.Now:yyMMddHHmmssfff}";
            if (!string.Equals(recipeCode, sourceCode, StringComparison.Ordinal) &&
                !db.Queryable<PdmRecipeMaster>().Any(item => item.DeleteFlag == 0 && item.RecipeCode == recipeCode))
            {
                return recipeCode;
            }

            Thread.Sleep(2);
        }

        throw new AppException(400, "配方编号已存在");
    }

    private static PdmRecipeStepMaster CloneStep(PdmRecipeStepMaster source, string recipeNid, string user, DateTime now)
    {
        var nid = Guid.NewGuid().ToString();
        return new PdmRecipeStepMaster
        {
            Nid = nid,
            RecipeStepNid = nid,
            RecipeNid = recipeNid,
            StepSequence = source.StepSequence,
            StepClass = source.StepClass,
            StepType = source.StepType,
            MaterialCode = source.MaterialCode,
            MaterialName = source.MaterialName,
            Quantity = source.Quantity,
            BasicUom = source.BasicUom,
            FeedingPortNo = source.FeedingPortNo,
            ParamCode = source.ParamCode,
            ParamDesc = source.ParamDesc,
            ParamType = source.ParamType,
            ParamName = source.ParamName,
            ValueType = source.ValueType,
            TargetValue = source.TargetValue,
            ControlMidvalue = source.ControlMidvalue,
            UpperValue = source.UpperValue,
            LowerValue = source.LowerValue,
            UpperControlLimit = source.UpperControlLimit,
            LowerControlLimit = source.LowerControlLimit,
            ParamLevel = source.ParamLevel,
            UpperControlSymbol = source.UpperControlSymbol,
            LowerControlSymbol = source.LowerControlSymbol,
            UpperValueSymbol = source.UpperValueSymbol,
            LowerValueSymbol = source.LowerValueSymbol,
            IsUpload = source.IsUpload,
            DeleteFlag = 0,
            ArchiveFlag = 0,
            CreateBy = user,
            CreateTime = now,
        };
    }

    private int NextSequence(string recipeNid)
    {
        var sequences = db.Queryable<PdmRecipeStepMaster>()
            .Where(item => item.DeleteFlag == 0 && item.RecipeNid == recipeNid)
            .Select(item => item.StepSequence)
            .ToList();
        return sequences.Count == 0 ? 1 : sequences.Max() + 1;
    }

    private static string Require(string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AppException(400, message);
        }

        return value.Trim();
    }

    private static string? TrimOrNull(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? FirstNonEmpty(string? first, string? second)
    {
        return TrimOrNull(first) ?? TrimOrNull(second);
    }
}
