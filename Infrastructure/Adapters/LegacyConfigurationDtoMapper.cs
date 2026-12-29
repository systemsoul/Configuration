using Intek_BackofficeConfig.Application.Configuration;
using System.Globalization;
using Intek_BackofficeConfig.Contracts.Models.Form;
using Intek_BackofficeConfig.Contracts.Models.Searchbox;
using LegacyAction = Intek_BackofficeConfig.Contracts.Models.Form.ContextMenuAction;
using LegacyColumn = Intek_BackofficeConfig.Contracts.Models.Table.ColumnConfig;
using LegacyConfig = Intek_BackofficeConfig.Contracts.Models.Config;
using LegacyFeature = Intek_BackofficeConfig.Contracts.Models.Feature;
using LegacyFormConfig = Intek_BackofficeConfig.Contracts.Models.Form.FormConfig;
using LegacyFormElement = Intek_BackofficeConfig.Contracts.Models.Form.FormElement;
using LegacyFormField = Intek_BackofficeConfig.Contracts.Models.Form.FormField;
using LegacyFormGroup = Intek_BackofficeConfig.Contracts.Models.Form.FormGroupConfig;
using LegacyModule = Intek_BackofficeConfig.Contracts.Models.Module;
using LegacySearchField = Intek_BackofficeConfig.Contracts.Models.Searchbox.SearchBoxConfig;
using LegacyValidator = Intek_BackofficeConfig.Contracts.Models.Form.Validator;
using FormLayoutType = Intek_BackofficeConfig.Domain.Entities.FormLayoutType;

namespace Intek_BackofficeConfig.Infrastructure.Adapters;

// Compatibility adapter for the existing /api/configs and /api/columns
// consumers. New consumers should use FeatureConfigurationDto directly.
public static class LegacyConfigurationDtoMapper
{
    public static LegacyConfig ToConfig(ClientConfigurationDto source)
    {
        return new LegacyConfig
        {
            ClientName = source.PspCode,
            Modules = source.Modules.Select(module => new LegacyModule
            {
                ModuleName = module.Code,
                Enabled = module.IsEnabled,
                Features = module.Features.Select(ToFeature).ToList()
            }).ToList()
        };
    }

    public static LegacyFeature ToFeature(FeatureConfigurationDto source)
    {
        return new LegacyFeature
        {
            FeatureName = source.FeatureCode,
            Enabled = source.IsEnabled,
            SearchBoxConfigs = source.SearchBoxConfig?.Fields.Select(MapSearch).ToList()
                               ?? new List<LegacySearchField>(),
            ColumnConfigs = source.GridConfig?.Columns.Select(MapColumn).ToList()
                            ?? new List<LegacyColumn>(),
            ContextMenuActions = source.ContextMenuConfig?.Actions.Select(action => new LegacyAction
            {
                ActionName = action.ActionCode
            }).ToList() ?? new List<LegacyAction>(),
            FormConfig = MapForm(source.FormConfig)
        };
    }

    private static LegacyFormConfig? MapForm(FormConfigDto? source)
    {
        if (source is null)
            return null;

        var elements = new List<LegacyFormElement>();
        foreach (var group in source.Groups.OrderBy(x => x.DisplayOrder))
        {
            elements.Add(new LegacyFormGroup(
                group.Code,
                group.Fields.OrderBy(x => x.DisplayOrder)
                    .Select(x => (LegacyFormElement)MapField(x))
                    .ToList()));
        }
        foreach (var field in source.Fields.OrderBy(x => x.DisplayOrder))
            elements.Add(MapField(field));

        return new LegacyFormConfig
        {
            Type = source.LayoutType == FormLayoutType.Grouped ? "group" : "simple",
            Elements = elements
        };
    }

    private static LegacyFormField MapField(FormFieldDto source)
    {
        return new LegacyFormField
        {
            Key = source.Key,
            ReadOnly = source.ReadOnly,
            DefaultValue = source.DefaultValue,
            Validators = source.Validators.Select(MapValidator).ToList()
        };
    }

    private static LegacyValidator MapValidator(ValidatorDto source)
    {
        var parameters = source.Parameters
            .GroupBy(x => x.Key, StringComparer.Ordinal)
            .ToDictionary(x => x.Key, x => x.OrderBy(p => p.Sequence).ToList(), StringComparer.Ordinal);

        object? Value(string key) => parameters.TryGetValue(key, out var values) ? values[0].Value : null;
        int Integer(string key) => Convert.ToInt32(Value(key), CultureInfo.InvariantCulture);
        string Text(string key) => Convert.ToString(Value(key), CultureInfo.InvariantCulture) ?? string.Empty;

        LegacyValidator validator = source.Code switch
        {
            "required" => new RequiredValidator(),
            "pattern" => new PatternValidator { Value = Text("value") },
            "exactLength" or "exact-length" => new ExactLengthValidator { Value = Integer("value") },
            "allowedLengths" or "allowed-lengths" => new AllowedLengthsValidator
            {
                Values = parameters.TryGetValue("values", out var values)
                    ? values.Select(x => Convert.ToInt32(x.Value, CultureInfo.InvariantCulture)).ToList()
                    : new List<int>()
            },
            "email" => new EmailValidator(),
            "minLength" or "min-length" => new MinLengthValidator { Value = Integer("value") },
            "maxLength" or "max-length" => new MaxLengthValidator { Value = Integer("value") },
            "min" => new MinValidator { Value = Integer("value") },
            "max" => new MaxValidator { Value = Integer("value") },
            "postalCode" or "postal-code" => new PostalCodeValidator(),
            "mobile" => new MobileValidator(),
            "match" => new MatchFieldValidator { Field = Text("value") },
            "compare" => new CompareFieldValidator { Field = Text("field"), Operator = Text("operator") },
            _ => throw new ConfigurationException($"Validator '{source.Code}' has no legacy representation.")
        };
        validator.ErrorMessage = source.ErrorMessage;
        return validator;
    }

    private static LegacyColumn MapColumn(GridColumnDto source)
    {
        return new LegacyColumn
        {
            Key = source.Key,
            Type = source.Type,
            DisplayName = source.DisplayName,
            Sortable = source.Sortable,
            Pipe = source.Pipe,
            Direction = source.Direction,
            Visibility = source.IsVisible,
            Sort = source.DisplayOrder,
            ExcludeFromTable = source.ExcludeFromTable
        };
    }

    private static LegacySearchField MapSearch(SearchFieldDto source)
    {
        return new LegacySearchField
        {
            Key = source.Key,
            Label = source.Label,
            ComponentType = source.ComponentType,
            UseDirectiveValue = source.UseDirectiveValue,
            FilterType = source.FilterType,
            Operator = string.IsNullOrEmpty(source.Operator) ? null : source.Operator,
            CollectionOperator = source.CollectionOperator,
            CollectionField = source.CollectionField,
            ControlName = source.ControlName,
            Placeholder = source.Placeholder,
            LookupItems = source.LookupSourceCode is null
                ? null
                : new LookupItem { SourceKey = source.LookupSourceCode, Multiple = source.LookupMultiple },
            ButtonToggleItems = source.Options.Count == 0
                ? null
                : new ButtonToggleItem
                {
                    Items = source.Options.Select(option => new ButtonToggle
                    {
                        Text = option.Text,
                        Value = option.Value,
                        Checked = option.Checked,
                        Disabled = option.Disabled
                    }).ToList()
                },
            PickerKey = source.PickerCode,
            Required = source.Required,
            RequireOneOfGroup = source.RequireOneOfGroup,
            DependsOn = source.DependsOn,
            IsDateRange = source.IsDateRange,
            ShowTime = source.ShowTime,
            AsArray = source.AsArray,
            DateRangeStartControlName = source.DateRangeStartControlName
        };
    }
}
