namespace Intek_BackofficeConfig.Domain.Entities;

// These entities are persistence models. API responses are mapped to DTOs in
// Application; EF entities must never be returned directly by a controller.
public sealed class Psp
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Abbreviation { get; set; } = null!;
    public string? Logo { get; set; }

    public ICollection<PspService> Services { get; set; } = new List<PspService>();
    public ICollection<PspSeedState> SeedStates { get; set; } = new List<PspSeedState>();
}

public sealed class Service
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;

    public ICollection<PspService> PspServices { get; set; } = new List<PspService>();
}

public sealed class PspService
{
    public long Id { get; set; }
    public long PspId { get; set; }
    public Psp Psp { get; set; } = null!;
    public long ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public bool IsEnabled { get; set; }

    public ICollection<Module> Modules { get; set; } = new List<Module>();
}

public sealed class Module
{
    public long Id { get; set; }
    public long PspServiceId { get; set; }
    public PspService PspService { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }

    public ICollection<Feature> Features { get; set; } = new List<Feature>();
}

public sealed class Feature
{
    public long Id { get; set; }
    public long ModuleId { get; set; }
    public Module Module { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }

    public FormConfig? FormConfig { get; set; }
    public GridConfig? GridConfig { get; set; }
    public SearchBoxConfig? SearchBoxConfig { get; set; }
    public ContextMenuConfig? ContextMenuConfig { get; set; }

    public ICollection<FeatureExtension> SourceExtensions { get; set; } = new List<FeatureExtension>();
    public ICollection<FeatureExtension> TargetExtensions { get; set; } = new List<FeatureExtension>();
}

public sealed class FeatureExtension
{
    public long Id { get; set; }
    public long SourceFeatureId { get; set; }
    public Feature SourceFeature { get; set; } = null!;
    public long TargetFeatureId { get; set; }
    public Feature TargetFeature { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<FormGroup> FormGroups { get; set; } = new List<FormGroup>();
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();
    public ICollection<GridColumn> GridColumns { get; set; } = new List<GridColumn>();
    public ICollection<SearchField> SearchFields { get; set; } = new List<SearchField>();
    public ICollection<ContextMenuAction> ContextMenuActions { get; set; } = new List<ContextMenuAction>();
}

public enum FormLayoutType
{
    Simple = 1,
    Grouped = 2
}

public sealed class FormConfig
{
    public long Id { get; set; }
    public long FeatureId { get; set; }
    public Feature Feature { get; set; } = null!;
    public FormLayoutType LayoutType { get; set; }
    public bool IsEnabled { get; set; }

    public ICollection<FormGroup> Groups { get; set; } = new List<FormGroup>();
    public ICollection<FormField> Fields { get; set; } = new List<FormField>();
}

public sealed class FormGroup
{
    public long Id { get; set; }
    public long FormConfigId { get; set; }
    public FormConfig FormConfig { get; set; } = null!;
    public long? FeatureExtensionId { get; set; }
    public FeatureExtension? FeatureExtension { get; set; }
    public string Code { get; set; } = null!;
    public string? Title { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }

    public ICollection<FormField> Fields { get; set; } = new List<FormField>();
}

public enum FormComponentType
{
    Text = 1,
    Number = 2,
    Select = 3,
    Date = 4,
    Checkbox = 5,
    TextArea = 6,
    DataPicker = 7,
    FileUploader = 8
}

public enum DefaultValueKind
{
    Null = 0,
    String = 1,
    Integer = 2,
    Decimal = 3,
    Boolean = 4,
    DateTime = 5
}

public sealed class FormField
{
    public long Id { get; set; }
    public long FormConfigId { get; set; }
    public FormConfig FormConfig { get; set; } = null!;
    public long? FormGroupId { get; set; }
    public FormGroup? FormGroup { get; set; }
    public long? FeatureExtensionId { get; set; }
    public FeatureExtension? FeatureExtension { get; set; }

    public string Key { get; set; } = null!;
    public string? Label { get; set; }
    public string? Placeholder { get; set; }
    public FormComponentType ComponentType { get; set; }
    public bool IsEnabled { get; set; }
    public bool ReadOnly { get; set; }
    public int DisplayOrder { get; set; }

    public DefaultValueKind DefaultValueKind { get; set; }
    public string? DefaultStringValue { get; set; }
    public long? DefaultIntegerValue { get; set; }
    public decimal? DefaultDecimalValue { get; set; }
    public bool? DefaultBooleanValue { get; set; }
    public DateTime? DefaultDateTimeValue { get; set; }

    public ICollection<FormFieldValidator> Validators { get; set; } = new List<FormFieldValidator>();
    public FormFieldLookup? Lookup { get; set; }
    public FormFieldDataPicker? DataPicker { get; set; }
}

public sealed class ValidatorType
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }

    public ICollection<ValidatorParameterDefinition> Parameters { get; set; } = new List<ValidatorParameterDefinition>();
    public ICollection<FormFieldValidator> FormFieldValidators { get; set; } = new List<FormFieldValidator>();
}

public enum ValidatorParameterDataType
{
    String = 1,
    Integer = 2,
    Decimal = 3,
    Boolean = 4,
    DateTime = 5
}

public sealed class ValidatorParameterDefinition
{
    public long Id { get; set; }
    public long ValidatorTypeId { get; set; }
    public ValidatorType ValidatorType { get; set; } = null!;
    public string Key { get; set; } = null!;
    public ValidatorParameterDataType DataType { get; set; }
    public bool IsRequired { get; set; }
    public bool AllowMultiple { get; set; }

    public ICollection<FormFieldValidatorParameter> Values { get; set; } = new List<FormFieldValidatorParameter>();
}

public sealed class FormFieldValidator
{
    public long Id { get; set; }
    public long FormFieldId { get; set; }
    public FormField FormField { get; set; } = null!;
    public long ValidatorTypeId { get; set; }
    public ValidatorType ValidatorType { get; set; } = null!;
    public string? ErrorMessage { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<FormFieldValidatorParameter> Parameters { get; set; } = new List<FormFieldValidatorParameter>();
}

public sealed class FormFieldValidatorParameter
{
    public long Id { get; set; }
    public long FormFieldValidatorId { get; set; }
    public FormFieldValidator FormFieldValidator { get; set; } = null!;
    public long ValidatorParameterDefinitionId { get; set; }
    public ValidatorParameterDefinition ParameterDefinition { get; set; } = null!;
    public int Sequence { get; set; }
    public ValidatorParameterDataType DataType { get; set; }

    public string? StringValue { get; set; }
    public long? IntegerValue { get; set; }
    public decimal? DecimalValue { get; set; }
    public bool? BooleanValue { get; set; }
    public DateTime? DateTimeValue { get; set; }
}

public sealed class LookupSource
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }

    public ICollection<FormFieldLookup> FormFields { get; set; } = new List<FormFieldLookup>();
    public ICollection<SearchField> SearchFields { get; set; } = new List<SearchField>();
}

public sealed class FormFieldLookup
{
    public long FormFieldId { get; set; }
    public FormField FormField { get; set; } = null!;
    public long LookupSourceId { get; set; }
    public LookupSource LookupSource { get; set; } = null!;
}

public sealed class FormFieldDataPicker
{
    public long FormFieldId { get; set; }
    public FormField FormField { get; set; } = null!;
    public string PickerCode { get; set; } = null!;
}

public sealed class GridConfig
{
    public long Id { get; set; }
    public long FeatureId { get; set; }
    public Feature Feature { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public ICollection<GridColumn> Columns { get; set; } = new List<GridColumn>();
}

public sealed class GridColumn
{
    public long Id { get; set; }
    public long GridConfigId { get; set; }
    public GridConfig GridConfig { get; set; } = null!;
    public long? FeatureExtensionId { get; set; }
    public FeatureExtension? FeatureExtension { get; set; }
    public string Key { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string Type { get; set; } = "string";
    public bool ExcludeFromTable { get; set; }
    public bool IsVisible { get; set; }
    public string? Pipe { get; set; }
    public string? Direction { get; set; }
    public bool Sortable { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class SearchBoxConfig
{
    public long Id { get; set; }
    public long FeatureId { get; set; }
    public Feature Feature { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public ICollection<SearchField> Fields { get; set; } = new List<SearchField>();
}

public sealed class SearchField
{
    public long Id { get; set; }
    public long SearchBoxConfigId { get; set; }
    public SearchBoxConfig SearchBoxConfig { get; set; } = null!;
    public long? FeatureExtensionId { get; set; }
    public FeatureExtension? FeatureExtension { get; set; }

    // Key is the data-field key used by the legacy contract. Code is the
    // stable identity of the search control; date ranges intentionally share
    // Key while using different ControlName values.
    public string Code { get; set; } = null!;
    public string Key { get; set; } = null!;
    public string Label { get; set; } = null!;
    public string ComponentType { get; set; } = null!;
    public string Operator { get; set; } = string.Empty;
    public string? Placeholder { get; set; }
    public bool UseDirectiveValue { get; set; }

    // These scalar settings were present in the existing Angular contract and
    // are kept relational as well; no JSON column is used for them.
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

    public long? LookupSourceId { get; set; }
    public LookupSource? LookupSource { get; set; }
    public bool LookupMultiple { get; set; }
    public string? PickerCode { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<SearchFieldOption> Options { get; set; } = new List<SearchFieldOption>();
}

public sealed class SearchFieldOption
{
    public long Id { get; set; }
    public long SearchFieldId { get; set; }
    public SearchField SearchField { get; set; } = null!;
    public string Text { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool Checked { get; set; }
    public bool? Disabled { get; set; }

    public DefaultValueKind ValueKind { get; set; }
    public string? StringValue { get; set; }
    public long? IntegerValue { get; set; }
    public decimal? DecimalValue { get; set; }
    public bool? BooleanValue { get; set; }
    public DateTime? DateTimeValue { get; set; }
}

public sealed class ContextMenuConfig
{
    public long Id { get; set; }
    public long FeatureId { get; set; }
    public Feature Feature { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public ICollection<ContextMenuAction> Actions { get; set; } = new List<ContextMenuAction>();
}

public sealed class ContextMenuAction
{
    public long Id { get; set; }
    public long ContextMenuConfigId { get; set; }
    public ContextMenuConfig ContextMenuConfig { get; set; } = null!;
    public long? FeatureExtensionId { get; set; }
    public FeatureExtension? FeatureExtension { get; set; }
    public string ActionCode { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }
}

// A successful seed is versioned per PSP. A new seed version can add structure
// without overwriting configuration that a PSP has customized.
public sealed class PspSeedState
{
    public long Id { get; set; }
    public long PspId { get; set; }
    public Psp Psp { get; set; } = null!;
    public string Version { get; set; } = null!;
    public DateTime AppliedAtUtc { get; set; }
}
