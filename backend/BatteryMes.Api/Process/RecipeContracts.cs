namespace BatteryMes.Api.Process;

public sealed record PdmRecipeDto(
    string RecipeNid,
    string? Plant,
    string? RecipeCode,
    string? RecipeName,
    string? MaterialCode,
    string? MaterialName,
    string ProcessNid,
    string? ProcessCode,
    string? ProcessVersion,
    string? ProcessOpNid,
    string? OperationCode,
    string? OperationName,
    int Status,
    string? Remark,
    string? CreateBy,
    DateTime? CreateTime,
    string? ModifyBy,
    DateTime? ModifyTime);

public sealed record SavePdmRecipeRequest(
    string? Plant,
    string? RecipeCode,
    string? RecipeName,
    string? MaterialCode,
    string? MaterialName,
    string? ProcessNid,
    string? ProcessVersion,
    string? ProcessOpNid,
    string? Remark);

public sealed record PdmRecipeStepDto(
    string RecipeStepNid,
    string? RecipeNid,
    int StepSequence,
    string? StepClass,
    int StepType,
    string? MaterialCode,
    string? MaterialName,
    string? Quantity,
    string? BasicUom,
    string? FeedingPortNo,
    string? ParamCode,
    string? ParamName,
    string? ParamDesc,
    string? TargetValue,
    string? UpperValue,
    string? LowerValue,
    string? UpperControlLimit,
    string? LowerControlLimit,
    int IsUpload);

public sealed record SavePdmRecipeStepRequest(
    int? StepSequence,
    string? StepClass,
    int? StepType,
    string? MaterialCode,
    string? MaterialName,
    string? Quantity,
    string? BasicUom,
    string? FeedingPortNo,
    string? ParamCode,
    string? ParamName,
    string? ParamDesc,
    string? TargetValue,
    string? UpperValue,
    string? LowerValue,
    string? UpperControlLimit,
    string? LowerControlLimit,
    int? IsUpload);

public sealed record PdmRecipeProcessOptionDto(
    string ProcessNid,
    string? ProcessCode,
    string? ProcessVersion,
    string? MaterialCode,
    string? MaterialName);

public sealed record PdmRecipeProcessOpOptionDto(
    string ProcessOpNid,
    string? OperationCode,
    string? OperationName,
    int OperationSequence);
