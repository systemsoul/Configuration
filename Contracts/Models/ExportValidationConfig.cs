namespace Intek_BackofficeConfig.Contracts.Models;

public static class ExportValidationModes
{
    public const string Search = "search";
    public const string Custom = "custom";
    public const string None = "none";
}

public sealed class ExportValidationConfig
{
    public string Mode { get; set; } = ExportValidationModes.None;

    public List<ExportFieldValidation>? Fields { get; set; }
}

public sealed class ExportFieldValidation
{
    public string Field { get; set; } = string.Empty;

    public bool? Required { get; set; }

    public string? RequireOneOfGroup { get; set; }
}