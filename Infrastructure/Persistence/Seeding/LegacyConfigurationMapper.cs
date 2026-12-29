using System.Globalization;
using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Contracts.Models.Form;
using Intek_BackofficeConfig.Domain.Entities;
using LegacyAction = Intek_BackofficeConfig.Contracts.Models.Form.ContextMenuAction;
using LegacyColumn = Intek_BackofficeConfig.Contracts.Models.Table.ColumnConfig;
using LegacyFeature = Intek_BackofficeConfig.Contracts.Models.Feature;
using LegacyFormConfig = Intek_BackofficeConfig.Contracts.Models.Form.FormConfig;
using LegacyFormField = Intek_BackofficeConfig.Contracts.Models.Form.FormField;
using LegacyFormGroup = Intek_BackofficeConfig.Contracts.Models.Form.FormGroupConfig;
using LegacySearchField = Intek_BackofficeConfig.Contracts.Models.Searchbox.SearchBoxConfig;
using LegacyValidator = Intek_BackofficeConfig.Contracts.Models.Form.Validator;
using DomainContextMenuAction = Intek_BackofficeConfig.Domain.Entities.ContextMenuAction;
using DomainContextMenuConfig = Intek_BackofficeConfig.Domain.Entities.ContextMenuConfig;
using DomainFeature = Intek_BackofficeConfig.Domain.Entities.Feature;
using DomainFormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using DomainFormField = Intek_BackofficeConfig.Domain.Entities.FormField;
using DomainFormFieldValidator = Intek_BackofficeConfig.Domain.Entities.FormFieldValidator;
using DomainFormGroup = Intek_BackofficeConfig.Domain.Entities.FormGroup;
using DomainGridConfig = Intek_BackofficeConfig.Domain.Entities.GridConfig;
using DomainSearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;
using DomainSearchField = Intek_BackofficeConfig.Domain.Entities.SearchField;

namespace Intek_BackofficeConfig.Infrastructure.Persistence.Seeding;

// Converts the existing in-memory contracts to relational entities. This is a
// one-time seed adapter; runtime resolution does not depend on these classes.
internal sealed class LegacyConfigurationMapper
{
    private readonly IReadOnlyDictionary<string, ValidatorType> _validatorTypes;
    private readonly IReadOnlyDictionary<string, LookupSource> _lookupSources;

    public LegacyConfigurationMapper(
        IReadOnlyDictionary<string, ValidatorType> validatorTypes,
        IReadOnlyDictionary<string, LookupSource> lookupSources)
    {
        _validatorTypes = validatorTypes;
        _lookupSources = lookupSources;
    }

    public DomainFormConfig MapForm(
        LegacyFormConfig source,
        DomainFeature feature,
        FeatureExtension? extension = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        var layout = source.Type?.ToLowerInvariant() switch
        {
            "simple" => FormLayoutType.Simple,
            "group" or "grouped" => FormLayoutType.Grouped,
            _ => throw new ConfigurationException($"Unknown form layout '{source.Type}'.")
        };

        var config = new DomainFormConfig
        {
            Feature = feature,
            FeatureId = feature.Id,
            LayoutType = layout,
            IsEnabled = true
        };

        var order = 0;
        foreach (var element in source.Elements)
        {
            switch (element)
            {
                case LegacyFormGroup group:
                    config.Groups.Add(MapGroup(group, config, extension, order++));
                    break;
                case LegacyFormField field:
                    config.Fields.Add(MapField(field, config, null, extension, order++));
                    break;
                default:
                    throw new ConfigurationException(
                        $"Unsupported FormElement '{element?.GetType().Name}' in Feature '{feature.Code}'.");
            }
        }

        EnsureUnique(config.Groups.Select(x => x.Code), $"FormGroup in '{feature.Code}'");
        EnsureUnique(config.Fields.Select(x => x.Key), $"FormField in '{feature.Code}'");
        ValidateFormLayout(config);
        return config;
    }

    public DomainFormGroup MapGroup(
        LegacyFormGroup source,
        DomainFormConfig config,
        FeatureExtension? extension,
        int displayOrder)
    {
        var group = new DomainFormGroup
        {
            FormConfig = config,
            FormConfigId = config.Id,
            FeatureExtension = extension,
            FeatureExtensionId = extension?.Id,
            Code = source.Key,
            DisplayOrder = displayOrder,
            IsEnabled = true
        };

        var order = 0;
        foreach (var child in source.Children)
        {
            if (child is not LegacyFormField field)
                throw new ConfigurationException(
                    $"FormGroup '{source.Key}' contains a nested group; nested groups are not supported.");

            var mapped = MapField(field, config, group, extension, order++);
            group.Fields.Add(mapped);
            // FormConfigId is mandatory on every field, including grouped ones.
            config.Fields.Add(mapped);
            extension?.FormFields.Add(mapped);
        }

        return group;
    }

    public DomainFormField MapField(
        LegacyFormField source,
        DomainFormConfig config,
        DomainFormGroup? group,
        FeatureExtension? extension,
        int displayOrder)
    {
        var field = new DomainFormField
        {
            FormConfig = config,
            FormConfigId = config.Id,
            FormGroup = group,
            FormGroupId = group?.Id,
            FeatureExtension = extension,
            FeatureExtensionId = extension?.Id,
            Key = source.Key,
            ComponentType = FormComponentType.Text,
            IsEnabled = true,
            ReadOnly = source.ReadOnly,
            DisplayOrder = displayOrder,
            DefaultValueKind = DefaultValueKind.Null
        };

        ApplyDefaultValue(field, source.DefaultValue);

        if (source.Validators is not null)
        {
            for (var index = 0; index < source.Validators.Count; index++)
                field.Validators.Add(MapValidator(source.Validators[index], field, index));
        }

        return field;
    }

    public DomainGridConfig? MapGrid(LegacyFeature source, DomainFeature feature)
    {
        if (source.ColumnConfigs is null || source.ColumnConfigs.Count == 0)
            return null;

        var config = new DomainGridConfig
        {
            Feature = feature,
            FeatureId = feature.Id,
            IsEnabled = true
        };

        for (var index = 0; index < source.ColumnConfigs.Count; index++)
        {
            var column = source.ColumnConfigs[index];
            config.Columns.Add(new GridColumn
            {
                GridConfig = config,
                GridConfigId = config.Id,
                Key = column.Key,
                DisplayName = column.DisplayName,
                Type = column.Type ?? "string",
                ExcludeFromTable = column.ExcludeFromTable ?? false,
                IsVisible = column.Visibility ?? true,
                Pipe = column.Pipe,
                Direction = column.Direction,
                Sortable = column.Sortable,
                DisplayOrder = column.Sort ?? index
            });
        }

        // GridColumn.Key is a legacy data-field key, not a row identity.
        // Repeated keys are preserved when their DisplayName/settings differ.
        EnsureRequired(config.Columns.Select(x => x.Key), $"GridColumn in '{source.FeatureName}'");
        return config;
    }

    public DomainSearchBoxConfig? MapSearch(LegacyFeature source, DomainFeature feature)
    {
        if (source.SearchBoxConfigs is null || source.SearchBoxConfigs.Count == 0)
            return null;

        var config = new DomainSearchBoxConfig
        {
            Feature = feature,
            FeatureId = feature.Id,
            IsEnabled = true
        };

        for (var index = 0; index < source.SearchBoxConfigs.Count; index++)
        {
            var search = source.SearchBoxConfigs[index];
            var field = MapSearchField(search, config, index);
            config.Fields.Add(field);
        }

        EnsureUnique(config.Fields.Select(x => x.Code ?? x.Key), $"SearchField in '{source.FeatureName}'");
        return config;
    }

    public DomainContextMenuAction MapAction(
        LegacyAction source,
        DomainContextMenuConfig config,
        FeatureExtension? extension,
        int displayOrder)
    {
        return new DomainContextMenuAction
        {
            ContextMenuConfig = config,
            ContextMenuConfigId = config.Id,
            FeatureExtension = extension,
            FeatureExtensionId = extension?.Id,
            ActionCode = source.ActionName,
            DisplayOrder = displayOrder,
            IsEnabled = true
        };
    }

    public DomainContextMenuConfig? MapContextMenu(LegacyFeature source, DomainFeature feature)
    {
        if (source.ContextMenuActions is null || source.ContextMenuActions.Count == 0)
            return null;

        var config = new DomainContextMenuConfig
        {
            Feature = feature,
            FeatureId = feature.Id,
            IsEnabled = true
        };
        for (var index = 0; index < source.ContextMenuActions.Count; index++)
            config.Actions.Add(MapAction(source.ContextMenuActions[index], config, null, index));

        EnsureUnique(config.Actions.Select(x => x.ActionCode), $"ContextMenuAction in '{source.FeatureName}'");
        return config;
    }

    private DomainSearchField MapSearchField(
        LegacySearchField source,
        DomainSearchBoxConfig config,
        int displayOrder)
    {
        LookupSource? lookup = null;
        if (!string.IsNullOrWhiteSpace(source.LookupItems?.SourceKey))
        {
            var code = source.LookupItems.SourceKey;
            if (!_lookupSources.TryGetValue(code, out lookup))
                throw new ConfigurationException($"LookupSource '{code}' was not seeded.");
        }

        if (source.DialogContent is not null)
            throw new ConfigurationException(
                $"SearchField '{source.Key}' uses DialogContent, which requires a relational dialog model.");

        var field = new DomainSearchField
        {
            SearchBoxConfig = config,
            SearchBoxConfigId = config.Id,
            Code = string.IsNullOrWhiteSpace(source.ControlName) ? source.Key : source.ControlName,
            Key = source.Key,
            Label = source.Label ?? string.Empty,
            ComponentType = source.ComponentType ?? "text",
            Operator = source.Operator ?? string.Empty,
            Placeholder = source.Placeholder,
            UseDirectiveValue = source.UseDirectiveValue,
            FilterType = source.FilterType,
            CollectionOperator = source.CollectionOperator,
            CollectionField = source.CollectionField,
            ControlName = source.ControlName,
            Required = source.Required,
            RequireOneOfGroup = source.RequireOneOfGroup,
            DependsOn = source.DependsOn,
            IsDateRange = source.IsDateRange,
            ShowTime = source.ShowTime,
            AsArray = source.AsArray,
            DateRangeStartControlName = source.DateRangeStartControlName,
            LookupSource = lookup,
            LookupSourceId = lookup?.Id,
            LookupMultiple = source.LookupItems?.Multiple ?? false,
            PickerCode = source.PickerKey,
            DisplayOrder = displayOrder
        };

        if (source.ButtonToggleItems is not null)
        {
            for (var index = 0; index < source.ButtonToggleItems.Items.Count; index++)
            {
                var item = source.ButtonToggleItems.Items[index];
                var option = new SearchFieldOption
                {
                    SearchField = field,
                    SearchFieldId = field.Id,
                    Text = item.Text ?? string.Empty,
                    DisplayOrder = index,
                    Checked = item.Checked,
                    Disabled = item.Disabled,
                    ValueKind = DefaultValueKind.Null
                };
                ApplyOptionValue(option, item.Value);
                field.Options.Add(option);
            }
        }

        return field;
    }

    private DomainFormFieldValidator MapValidator(
        LegacyValidator source,
        DomainFormField field,
        int displayOrder)
    {
        string code;
        IReadOnlyList<ParameterValue> parameters;

        switch (source)
        {
            case RequiredValidator:
                code = "required";
                parameters = Array.Empty<ParameterValue>();
                break;
            case PatternValidator pattern:
                code = "pattern";
                parameters = new[] { new ParameterValue("value", pattern.Value, 0) };
                break;
            case ExactLengthValidator exact:
                code = "exactLength";
                parameters = new[] { new ParameterValue("value", exact.Value, 0) };
                break;
            case AllowedLengthsValidator allowed:
                code = "allowedLengths";
                parameters = allowed.Values
                    .Select((value, index) => new ParameterValue("values", value, index))
                    .ToArray();
                break;
            case EmailValidator:
                code = "email";
                parameters = Array.Empty<ParameterValue>();
                break;
            case MinLengthValidator minLength:
                code = "minLength";
                parameters = new[] { new ParameterValue("value", minLength.Value, 0) };
                break;
            case MaxLengthValidator maxLength:
                code = "maxLength";
                parameters = new[] { new ParameterValue("value", maxLength.Value, 0) };
                break;
            case MinValidator min:
                code = "min";
                parameters = new[] { new ParameterValue("value", min.Value, 0) };
                break;
            case MaxValidator max:
                code = "max";
                parameters = new[] { new ParameterValue("value", max.Value, 0) };
                break;
            case PostalCodeValidator:
                code = "postalCode";
                parameters = Array.Empty<ParameterValue>();
                break;
            case MobileValidator:
                code = "mobile";
                parameters = Array.Empty<ParameterValue>();
                break;
            case MatchFieldValidator match:
                code = "match";
                parameters = new[] { new ParameterValue("value", match.Field, 0) };
                break;
            case CompareFieldValidator compare:
                code = "compare";
                parameters = new[]
                {
                    new ParameterValue("field", compare.Field, 0),
                    new ParameterValue("operator", compare.Operator, 0)
                };
                break;
            default:
                throw new ConfigurationException($"Unsupported validator '{source.GetType().Name}'.");
        }

        if (!_validatorTypes.TryGetValue(code, out var type))
            throw new ConfigurationException($"ValidatorType '{code}' was not seeded.");

        var validator = new FormFieldValidator
        {
            FormField = field,
            FormFieldId = field.Id,
            ValidatorType = type,
            ValidatorTypeId = type.Id,
            ErrorMessage = source.ErrorMessage,
            DisplayOrder = displayOrder
        };

        var counts = parameters.GroupBy(x => x.Key).ToDictionary(x => x.Key, x => x.Count());
        foreach (var required in type.Parameters.Where(x => x.IsRequired))
        {
            if (!counts.ContainsKey(required.Key))
                throw new ConfigurationException(
                    $"Validator '{code}' on field '{field.Key}' misses required parameter '{required.Key}'.");
        }

        foreach (var parameter in parameters)
        {
            var definition = type.Parameters.SingleOrDefault(x => x.Key == parameter.Key)
                             ?? throw new ConfigurationException(
                                 $"Parameter '{parameter.Key}' is not defined for Validator '{code}'.");
            if (!definition.AllowMultiple && counts[parameter.Key] > 1)
                throw new ConfigurationException(
                    $"Parameter '{parameter.Key}' of Validator '{code}' does not allow multiple values.");

            var mapped = CreateParameter(validator, definition, parameter.Value, parameter.Sequence);
            if (mapped is not null)
                validator.Parameters.Add(mapped);
        }

        return validator;
    }

    private static FormFieldValidatorParameter? CreateParameter(
        FormFieldValidator validator,
        ValidatorParameterDefinition definition,
        object? value,
        int sequence)
    {
        if (value is null)
        {
            if (definition.IsRequired)
                throw new ConfigurationException(
                    $"Required parameter '{definition.Key}' cannot be null.");
            return null;
        }

        var parameter = new FormFieldValidatorParameter
        {
            FormFieldValidator = validator,
            FormFieldValidatorId = validator.Id,
            ParameterDefinition = definition,
            ValidatorParameterDefinitionId = definition.Id,
            Sequence = sequence,
            DataType = definition.DataType
        };

        try
        {
            switch (definition.DataType)
            {
                case ValidatorParameterDataType.String:
                    if (value is not string text)
                        throw new ConfigurationException("A String parameter requires a string value.");
                    parameter.StringValue = text;
                    break;
                case ValidatorParameterDataType.Integer:
                    parameter.IntegerValue = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                    break;
                case ValidatorParameterDataType.Decimal:
                    parameter.DecimalValue = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                    break;
                case ValidatorParameterDataType.Boolean:
                    if (value is not bool boolean)
                        throw new ConfigurationException("A Boolean parameter requires a Boolean value.");
                    parameter.BooleanValue = boolean;
                    break;
                case ValidatorParameterDataType.DateTime:
                    if (value is not DateTime dateTime)
                        throw new ConfigurationException("A DateTime parameter requires a DateTime value.");
                    parameter.DateTimeValue = dateTime;
                    break;
                default:
                    throw new ConfigurationException($"Unknown parameter type '{definition.DataType}'.");
            }
        }
        catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
        {
            throw new ConfigurationException(
                $"Parameter '{definition.Key}' has a value incompatible with {definition.DataType}.");
        }

        return parameter;
    }

    private static void ApplyDefaultValue(DomainFormField field, object? value)
    {
        if (value is null)
        {
            field.DefaultValueKind = DefaultValueKind.Null;
            return;
        }

        switch (value)
        {
            case string text:
                field.DefaultValueKind = DefaultValueKind.String;
                field.DefaultStringValue = text;
                break;
            case bool boolean:
                field.DefaultValueKind = DefaultValueKind.Boolean;
                field.DefaultBooleanValue = boolean;
                break;
            case DateTime dateTime:
                field.DefaultValueKind = DefaultValueKind.DateTime;
                field.DefaultDateTimeValue = dateTime;
                break;
            case decimal or double or float:
                field.DefaultValueKind = DefaultValueKind.Decimal;
                field.DefaultDecimalValue = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                break;
            case sbyte or byte or short or ushort or int or uint or long:
                field.DefaultValueKind = DefaultValueKind.Integer;
                field.DefaultIntegerValue = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                break;
            default:
                throw new ConfigurationException(
                    $"DefaultValue for field '{field.Key}' is not a supported scalar; object/collection values require a relational model.");
        }
    }

    private static void ApplyOptionValue(SearchFieldOption option, object? value)
    {
        if (value is null)
        {
            option.ValueKind = DefaultValueKind.Null;
            return;
        }

        switch (value)
        {
            case string text:
                option.ValueKind = DefaultValueKind.String;
                option.StringValue = text;
                break;
            case bool boolean:
                option.ValueKind = DefaultValueKind.Boolean;
                option.BooleanValue = boolean;
                break;
            case DateTime dateTime:
                option.ValueKind = DefaultValueKind.DateTime;
                option.DateTimeValue = dateTime;
                break;
            case decimal or double or float:
                option.ValueKind = DefaultValueKind.Decimal;
                option.DecimalValue = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                break;
            case sbyte or byte or short or ushort or int or uint or long:
                option.ValueKind = DefaultValueKind.Integer;
                option.IntegerValue = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                break;
            default:
                throw new ConfigurationException("Search option values must be scalar.");
        }
    }

    internal static void ValidateFormLayout(DomainFormConfig config)
    {
        var hasGroups = config.Groups.Count > 0;
        var hasDirectFields = config.Fields.Any(x => x.FormGroup is null && x.FormGroupId is null);
        var hasGroupedFields = config.Fields.Any(x => x.FormGroup is not null || x.FormGroupId is not null);

        if (config.LayoutType == FormLayoutType.Simple && (hasGroups || hasGroupedFields))
            throw new ConfigurationException("A Simple form cannot contain groups or grouped fields.");
        if (config.LayoutType == FormLayoutType.Grouped && hasGroups && hasDirectFields)
            throw new ConfigurationException("A Grouped form cannot mix direct fields and groups.");
        if (config.LayoutType is not (FormLayoutType.Simple or FormLayoutType.Grouped))
            throw new ConfigurationException($"Unknown form layout '{config.LayoutType}'.");
    }

    private static void EnsureRequired(IEnumerable<string> keys, string owner)
    {
        foreach (var key in keys)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ConfigurationException($"A required key is missing in {owner}.");
        }
    }

    private static void EnsureUnique(IEnumerable<string> keys, string owner)
    {
        var materialized = keys.ToList();
        EnsureRequired(materialized, owner);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in materialized)
        {
            if (!seen.Add(key))
                throw new ConfigurationException($"Duplicate key '{key}' in {owner}.");
        }
    }

    private sealed record ParameterValue(string Key, object? Value, int Sequence);
}
