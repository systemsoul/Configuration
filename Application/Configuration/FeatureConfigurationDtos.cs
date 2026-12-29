using Intek_BackofficeConfig.Domain.Entities;

namespace Intek_BackofficeConfig.Application.Configuration;

// DTOs are the only configuration objects exposed by the API. They contain no
// EF navigation properties and can therefore be serialized safely.
public sealed class FeatureConfigurationDto
{
    public string PspCode { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public string FeatureCode { get; set; } = string.Empty;
    public string FeatureName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public FormConfigDto? FormConfig { get; set; }
    public GridConfigDto? GridConfig { get; set; }
    public SearchBoxConfigDto? SearchBoxConfig { get; set; }
    public ContextMenuConfigDto? ContextMenuConfig { get; set; }
}

public sealed class ClientConfigurationDto
{
    public string PspCode { get; set; } = string.Empty;
    public List<ClientModuleDto> Modules { get; set; } = new();
}

public sealed class ClientModuleDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public List<FeatureConfigurationDto> Features { get; set; } = new();
}

public sealed class FormConfigDto
{
    public FormLayoutType LayoutType { get; set; }
    public bool IsEnabled { get; set; }
    public List<FormGroupDto> Groups { get; set; } = new();
    // Direct fields only. Grouped fields are in FormGroupDto.Fields.
    public List<FormFieldDto> Fields { get; set; } = new();
}

public sealed class FormGroupDto
{
    public string Code { get; set; } = string.Empty;
    public string? Title { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }
    public List<FormFieldDto> Fields { get; set; } = new();
}

public sealed class FormFieldDto
{
    public string Key { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? Placeholder { get; set; }
    public FormComponentType ComponentType { get; set; }
    public bool IsEnabled { get; set; }
    public bool ReadOnly { get; set; }
    public int DisplayOrder { get; set; }
    public DefaultValueKind DefaultValueKind { get; set; }
    public object? DefaultValue { get; set; }
    public List<ValidatorDto> Validators { get; set; } = new();
    public string? LookupSourceCode { get; set; }
    public string? PickerCode { get; set; }
}

public sealed class ValidatorDto
{
    public string Code { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public int DisplayOrder { get; set; }
    public List<ValidatorParameterDto> Parameters { get; set; } = new();
}

public sealed class ValidatorParameterDto
{
    public string Key { get; set; } = string.Empty;
    public ValidatorParameterDataType DataType { get; set; }
    public int Sequence { get; set; }
    public object? Value { get; set; }
}

public sealed class GridConfigDto
{
    public bool IsEnabled { get; set; }
    public List<GridColumnDto> Columns { get; set; } = new();
}

public sealed class GridColumnDto
{
    public string Key { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string Type { get; set; } = "string";
    public bool ExcludeFromTable { get; set; }
    public bool IsVisible { get; set; }
    public string? Pipe { get; set; }
    public string? Direction { get; set; }
    public bool Sortable { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class SearchBoxConfigDto
{
    public bool IsEnabled { get; set; }
    public List<SearchFieldDto> Fields { get; set; } = new();
}

public sealed class SearchFieldDto
{
    public string Code { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string ComponentType { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public string? Placeholder { get; set; }
    public bool UseDirectiveValue { get; set; }
    public string? FilterType { get; set; }
    public string? CollectionOperator { get; set; }
    public string? CollectionField { get; set; }
    public string? ControlName { get; set; }
    public bool? Required { get; set; }
    public string? RequireOneOfGroup { get; set; }
    public string? DependsOn { get; set; }
    public bool? IsDateRange { get; set; }
    public bool ShowTime { get; set; }
    public bool AsArray { get; set; }
    public string? DateRangeStartControlName { get; set; }
    public string? LookupSourceCode { get; set; }
    public bool LookupMultiple { get; set; }
    public string? PickerCode { get; set; }
    public int DisplayOrder { get; set; }
    public List<SearchFieldOptionDto> Options { get; set; } = new();
}

public sealed class SearchFieldOptionDto
{
    public string Text { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool Checked { get; set; }
    public bool? Disabled { get; set; }
    public DefaultValueKind ValueKind { get; set; }
    public object? Value { get; set; }
}

public sealed class ContextMenuConfigDto
{
    public bool IsEnabled { get; set; }
    public List<ContextMenuActionDto> Actions { get; set; } = new();
}

public sealed class ContextMenuActionDto
{
    public string ActionCode { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }
}

public sealed record ResolveFeatureConfigurationRequest(
    string FeatureCode,
    string? ModuleCode = null,
    string? PspCode = null,
    long? FeatureId = null);
