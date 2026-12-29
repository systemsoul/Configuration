using Intek_BackofficeConfig.Domain.Entities;
using ContextMenuAction = Intek_BackofficeConfig.Domain.Entities.ContextMenuAction;
using FormField = Intek_BackofficeConfig.Domain.Entities.FormField;

namespace Intek_BackofficeConfig.Application.Configuration;

public static class ConfigurationDtoMapper
{
    public static FeatureConfigurationDto ToDto(ComposedFeatureConfiguration composed)
    {
        ArgumentNullException.ThrowIfNull(composed);
        var feature = composed.Feature;

        return new FeatureConfigurationDto
        {
            PspCode = feature.Module.PspService.Psp.Code,
            ModuleCode = feature.Module.Code,
            FeatureCode = feature.Code,
            FeatureName = feature.Name,
            IsEnabled = feature.IsEnabled,
            FormConfig = MapForm(composed),
            GridConfig = MapGrid(composed),
            SearchBoxConfig = MapSearch(composed),
            ContextMenuConfig = MapContextMenu(composed)
        };
    }

    private static FormConfigDto? MapForm(ComposedFeatureConfiguration composed)
    {
        if (composed.FormConfig is null)
            return null;

        var groups = composed.Groups
            .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
            .Select(group => new FormGroupDto
            {
                Code = group.Code,
                Title = group.Title,
                DisplayOrder = group.DisplayOrder,
                IsEnabled = group.IsEnabled,
                Fields = composed.Fields
                    .Where(x => x.FormGroupId == group.Id)
                    .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                    .Select(MapField)
                    .ToList()
            })
            .ToList();

        return new FormConfigDto
        {
            LayoutType = composed.FormConfig.LayoutType,
            IsEnabled = composed.FormConfig.IsEnabled,
            Groups = groups,
            Fields = composed.Fields
                .Where(x => x.FormGroupId is null)
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Select(MapField)
                .ToList()
        };
    }

    private static FormFieldDto MapField(FormField field)
    {
        return new FormFieldDto
        {
            Key = field.Key,
            Label = field.Label,
            Placeholder = field.Placeholder,
            ComponentType = field.ComponentType,
            IsEnabled = field.IsEnabled,
            ReadOnly = field.ReadOnly,
            DisplayOrder = field.DisplayOrder,
            DefaultValueKind = field.DefaultValueKind,
            DefaultValue = ReadDefaultValue(field),
            Validators = field.Validators
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Select(MapValidator)
                .ToList(),
            LookupSourceCode = field.Lookup?.LookupSource?.Code,
            PickerCode = field.DataPicker?.PickerCode
        };
    }

    private static ValidatorDto MapValidator(FormFieldValidator validator)
    {
        return new ValidatorDto
        {
            Code = validator.ValidatorType.Code,
            ErrorMessage = validator.ErrorMessage,
            DisplayOrder = validator.DisplayOrder,
            Parameters = validator.Parameters
                .OrderBy(x => x.Sequence).ThenBy(x => x.Id)
                .Select(parameter => new ValidatorParameterDto
                {
                    Key = parameter.ParameterDefinition.Key,
                    DataType = parameter.DataType,
                    Sequence = parameter.Sequence,
                    Value = ReadParameterValue(parameter)
                })
                .ToList()
        };
    }

    private static GridConfigDto? MapGrid(ComposedFeatureConfiguration composed)
    {
        if (composed.GridConfig is null)
            return null;

        return new GridConfigDto
        {
            IsEnabled = composed.GridConfig.IsEnabled,
            Columns = composed.Columns.Select(column => new GridColumnDto
            {
                Key = column.Key,
                DisplayName = column.DisplayName,
                Type = column.Type,
                ExcludeFromTable = column.ExcludeFromTable,
                IsVisible = column.IsVisible,
                Pipe = column.Pipe,
                Direction = column.Direction,
                Sortable = column.Sortable,
                DisplayOrder = column.DisplayOrder
            }).ToList()
        };
    }

    private static SearchBoxConfigDto? MapSearch(ComposedFeatureConfiguration composed)
    {
        if (composed.SearchBoxConfig is null)
            return null;

        return new SearchBoxConfigDto
        {
            IsEnabled = composed.SearchBoxConfig.IsEnabled,
            Fields = composed.SearchFields.Select(field => new SearchFieldDto
            {
                Code = field.Code ?? field.Key,
                Key = field.Key,
                Label = field.Label,
                ComponentType = field.ComponentType,
                Operator = field.Operator,
                Placeholder = field.Placeholder,
                UseDirectiveValue = field.UseDirectiveValue,
                FilterType = field.FilterType,
                CollectionOperator = field.CollectionOperator,
                CollectionField = field.CollectionField,
                ControlName = field.ControlName,
                Required = field.Required,
                RequireOneOfGroup = field.RequireOneOfGroup,
                DependsOn = field.DependsOn,
                IsDateRange = field.IsDateRange,
                ShowTime = field.ShowTime,
                AsArray = field.AsArray,
                DateRangeStartControlName = field.DateRangeStartControlName,
                LookupSourceCode = field.LookupSource?.Code,
                LookupMultiple = field.LookupMultiple,
                PickerCode = field.PickerCode,
                DisplayOrder = field.DisplayOrder,
                Options = field.Options
                    .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                    .Select(option => new SearchFieldOptionDto
                    {
                        Text = option.Text,
                        DisplayOrder = option.DisplayOrder,
                        Checked = option.Checked,
                        Disabled = option.Disabled,
                        ValueKind = option.ValueKind,
                        Value = ReadOptionValue(option)
                    })
                    .ToList()
            }).ToList()
        };
    }

    private static ContextMenuConfigDto? MapContextMenu(ComposedFeatureConfiguration composed)
    {
        if (composed.ContextMenuConfig is null)
            return null;

        return new ContextMenuConfigDto
        {
            IsEnabled = composed.ContextMenuConfig.IsEnabled,
            Actions = composed.Actions.Select(action => new ContextMenuActionDto
            {
                ActionCode = action.ActionCode,
                DisplayOrder = action.DisplayOrder,
                IsEnabled = action.IsEnabled
            }).ToList()
        };
    }

    private static object? ReadDefaultValue(FormField field)
    {
        return field.DefaultValueKind switch
        {
            DefaultValueKind.Null => null,
            DefaultValueKind.String => field.DefaultStringValue,
            DefaultValueKind.Integer => field.DefaultIntegerValue,
            DefaultValueKind.Decimal => field.DefaultDecimalValue,
            DefaultValueKind.Boolean => field.DefaultBooleanValue,
            DefaultValueKind.DateTime => field.DefaultDateTimeValue,
            _ => throw new InvalidOperationException($"Unknown default value kind '{field.DefaultValueKind}'.")
        };
    }

    private static object? ReadParameterValue(FormFieldValidatorParameter parameter)
    {
        return parameter.DataType switch
        {
            ValidatorParameterDataType.String => parameter.StringValue,
            ValidatorParameterDataType.Integer => parameter.IntegerValue,
            ValidatorParameterDataType.Decimal => parameter.DecimalValue,
            ValidatorParameterDataType.Boolean => parameter.BooleanValue,
            ValidatorParameterDataType.DateTime => parameter.DateTimeValue,
            _ => throw new InvalidOperationException($"Unknown validator parameter type '{parameter.DataType}'.")
        };
    }

    private static object? ReadOptionValue(SearchFieldOption option)
    {
        return option.ValueKind switch
        {
            DefaultValueKind.Null => null,
            DefaultValueKind.String => option.StringValue,
            DefaultValueKind.Integer => option.IntegerValue,
            DefaultValueKind.Decimal => option.DecimalValue,
            DefaultValueKind.Boolean => option.BooleanValue,
            DefaultValueKind.DateTime => option.DateTimeValue,
            _ => throw new InvalidOperationException($"Unknown option value kind '{option.ValueKind}'.")
        };
    }
}
