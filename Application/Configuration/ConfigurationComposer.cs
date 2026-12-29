using Intek_BackofficeConfig.Domain.Entities;
using ContextMenuAction = Intek_BackofficeConfig.Domain.Entities.ContextMenuAction;
using Feature = Intek_BackofficeConfig.Domain.Entities.Feature;
using FormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using FormField = Intek_BackofficeConfig.Domain.Entities.FormField;
using SearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;

namespace Intek_BackofficeConfig.Application.Configuration;

public interface IConfigurationComposer
{
    ComposedFeatureConfiguration Compose(FeatureConfigurationAggregate aggregate);
}

public sealed class ConfigurationComposer : IConfigurationComposer
{
    private readonly IFeatureActivationChecker _activationChecker;

    public ConfigurationComposer(IFeatureActivationChecker activationChecker)
    {
        _activationChecker = activationChecker;
    }

    public ComposedFeatureConfiguration Compose(FeatureConfigurationAggregate aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        var feature = aggregate.Feature;
        if (!_activationChecker.IsFeatureActive(feature))
            throw new FeatureNotActiveException(feature.Code);

        var extensions = (aggregate.Extensions ?? Array.Empty<FeatureExtension>())
            .Where(x => x.TargetFeatureId == feature.Id)
            .Where(_activationChecker.IsExtensionActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToList();

        var extensionOrders = extensions.ToDictionary(x => x.Id, x => x.DisplayOrder);
        var composed = new ComposedFeatureConfiguration
        {
            Feature = feature,
            FormConfig = aggregate.FormConfig,
            GridConfig = aggregate.GridConfig,
            SearchBoxConfig = aggregate.SearchBoxConfig,
            ContextMenuConfig = aggregate.ContextMenuConfig
        };

        ComposeForm(aggregate, extensions, composed, extensionOrders);
        ComposeGrid(aggregate, extensions, composed, extensionOrders);
        ComposeSearch(aggregate, extensions, composed, extensionOrders);
        ComposeContextMenu(aggregate, extensions, composed, extensionOrders);

        EnsureUnique(composed.Groups.Select(x => x.Code), "FormGroup");
        EnsureUnique(composed.Fields.Select(x => x.Key), "FormField");
        EnsureUnique(composed.SearchFields.Select(x => x.Code ?? x.Key), "SearchField");
        EnsureUnique(composed.Actions.Select(x => x.ActionCode), "ContextMenuAction");

        ValidateFormStructure(composed);

        composed.Groups.Sort(CreateComparer<FormGroup>(
            x => x.DisplayOrder, x => x.FeatureExtensionId, x => x.Id, x => x.Code, extensionOrders));
        composed.Fields.Sort(CreateComparer<FormField>(
            x => x.DisplayOrder, x => x.FeatureExtensionId, x => x.Id, x => x.Key, extensionOrders));
        composed.Columns.Sort(CreateComparer<GridColumn>(
            x => x.DisplayOrder, x => x.FeatureExtensionId, x => x.Id, x => x.Key, extensionOrders));
        composed.SearchFields.Sort(CreateComparer<SearchField>(
            x => x.DisplayOrder, x => x.FeatureExtensionId, x => x.Id, x => x.Code ?? x.Key, extensionOrders));
        composed.Actions.Sort(CreateComparer<ContextMenuAction>(
            x => x.DisplayOrder, x => x.FeatureExtensionId, x => x.Id, x => x.ActionCode, extensionOrders));

        return composed;
    }

    private static void ComposeForm(
        FeatureConfigurationAggregate aggregate,
        IReadOnlyCollection<FeatureExtension> extensions,
        ComposedFeatureConfiguration composed,
        IReadOnlyDictionary<long, int> extensionOrders)
    {
        var form = aggregate.FormConfig;
        if (form is not null)
        {
            composed.Groups.AddRange(form.Groups.Where(x => x.FeatureExtensionId is null));
            composed.Fields.AddRange(form.Fields.Where(x => x.FeatureExtensionId is null));
        }

        // Groups are added first so an extension can add a field to either a
        // base group or a group contributed by another extension.
        foreach (var extension in extensions)
        {
            if (extension.FormGroups.Count == 0 && extension.FormFields.Count == 0)
                continue;
            EnsureFormOwner(form, extension, "form");

            foreach (var group in extension.FormGroups)
            {
                ValidateExtensionOwner(group.FormConfigId, group.FeatureExtensionId,
                    form!.Id, extension.Id, $"FormGroup '{group.Code}'");
                composed.Groups.Add(group);
            }
        }

        foreach (var extension in extensions)
        {
            if (extension.FormFields.Count == 0)
                continue;
            EnsureFormOwner(form, extension, "form");

            foreach (var field in extension.FormFields)
            {
                ValidateExtensionOwner(field.FormConfigId, field.FeatureExtensionId,
                    form!.Id, extension.Id, $"FormField '{field.Key}'");

                if (field.FormGroupId is long groupId
                    && composed.Groups.All(x => x.Id != groupId))
                {
                    throw new ConfigurationCompositionException(
                        $"FormField '{field.Key}' refers to missing FormGroup '{groupId}'.");
                }

                composed.Fields.Add(field);
            }
        }
    }

    private static void ComposeGrid(
        FeatureConfigurationAggregate aggregate,
        IReadOnlyCollection<FeatureExtension> extensions,
        ComposedFeatureConfiguration composed,
        IReadOnlyDictionary<long, int> extensionOrders)
    {
        var grid = aggregate.GridConfig;
        if (grid is not null)
            composed.Columns.AddRange(grid.Columns.Where(x => x.FeatureExtensionId is null));

        foreach (var extension in extensions)
        {
            if (extension.GridColumns.Count == 0)
                continue;
            if (grid is null)
                throw new ConfigurationCompositionException(
                    $"Extension '{extension.Id}' contributes GridColumn but Feature '{aggregate.Feature.Code}' has no GridConfig.");

            foreach (var column in extension.GridColumns)
            {
                ValidateExtensionOwner(column.GridConfigId, column.FeatureExtensionId,
                    grid.Id, extension.Id, $"GridColumn '{column.Key}'");
                composed.Columns.Add(column);
            }
        }
    }

    private static void ComposeSearch(
        FeatureConfigurationAggregate aggregate,
        IReadOnlyCollection<FeatureExtension> extensions,
        ComposedFeatureConfiguration composed,
        IReadOnlyDictionary<long, int> extensionOrders)
    {
        var search = aggregate.SearchBoxConfig;
        if (search is not null)
            composed.SearchFields.AddRange(search.Fields.Where(x => x.FeatureExtensionId is null));

        foreach (var extension in extensions)
        {
            if (extension.SearchFields.Count == 0)
                continue;
            if (search is null)
                throw new ConfigurationCompositionException(
                    $"Extension '{extension.Id}' contributes SearchField but Feature '{aggregate.Feature.Code}' has no SearchBoxConfig.");

            foreach (var field in extension.SearchFields)
            {
                ValidateExtensionOwner(field.SearchBoxConfigId, field.FeatureExtensionId,
                    search.Id, extension.Id, $"SearchField '{field.Key}'");
                composed.SearchFields.Add(field);
            }
        }
    }

    private static void ComposeContextMenu(
        FeatureConfigurationAggregate aggregate,
        IReadOnlyCollection<FeatureExtension> extensions,
        ComposedFeatureConfiguration composed,
        IReadOnlyDictionary<long, int> extensionOrders)
    {
        var menu = aggregate.ContextMenuConfig;
        if (menu is not null)
            composed.Actions.AddRange(menu.Actions.Where(x => x.FeatureExtensionId is null));

        foreach (var extension in extensions)
        {
            if (extension.ContextMenuActions.Count == 0)
                continue;
            if (menu is null)
                throw new ConfigurationCompositionException(
                    $"Extension '{extension.Id}' contributes an action but Feature '{aggregate.Feature.Code}' has no ContextMenuConfig.");

            foreach (var action in extension.ContextMenuActions)
            {
                ValidateExtensionOwner(action.ContextMenuConfigId, action.FeatureExtensionId,
                    menu.Id, extension.Id, $"ContextMenuAction '{action.ActionCode}'");
                composed.Actions.Add(action);
            }
        }
    }

    private static void EnsureFormOwner(
        FormConfig? form,
        FeatureExtension extension,
        string configurationName)
    {
        if (form is null)
            throw new ConfigurationCompositionException(
                $"Extension '{extension.Id}' contributes to {configurationName} but the target Feature has no FormConfig.");
    }

    private static void ValidateExtensionOwner(
        long actualConfigurationId,
        long? actualExtensionId,
        long expectedConfigurationId,
        long expectedExtensionId,
        string contributionName)
    {
        if (actualConfigurationId != expectedConfigurationId
            || actualExtensionId != expectedExtensionId)
        {
            throw new ConfigurationCompositionException(
                $"{contributionName} has an invalid Configuration or Extension owner.");
        }
    }

    private static void ValidateFormStructure(ComposedFeatureConfiguration composed)
    {
        var form = composed.FormConfig;
        if (form is null)
            return;

        if (form.LayoutType == FormLayoutType.Simple
            && (composed.Groups.Count > 0 || composed.Fields.Any(x => x.FormGroupId is not null)))
        {
            throw new ConfigurationCompositionException(
                $"Feature '{composed.Feature.Code}' uses Simple layout but contains groups.");
        }

        if (form.LayoutType == FormLayoutType.Grouped
            && composed.Groups.Count > 0
            && composed.Fields.Any(x => x.FormGroupId is null))
        {
            throw new ConfigurationCompositionException(
                $"Feature '{composed.Feature.Code}' mixes direct fields and groups in Grouped layout.");
        }

        foreach (var group in composed.Groups)
        {
            if (group.FormConfigId != form.Id)
                throw new ConfigurationCompositionException(
                    $"FormGroup '{group.Code}' belongs to a different FormConfig.");
        }

        foreach (var field in composed.Fields)
        {
            if (field.FormConfigId != form.Id)
                throw new ConfigurationCompositionException(
                    $"FormField '{field.Key}' belongs to a different FormConfig.");

            if (field.FormGroupId is long groupId)
            {
                var group = composed.Groups.FirstOrDefault(x => x.Id == groupId);
                if (group is null || group.FormConfigId != form.Id)
                    throw new ConfigurationCompositionException(
                        $"FormField '{field.Key}' refers to a group outside its FormConfig.");
            }

            if (field.Lookup is not null && field.DataPicker is not null)
                throw new ConfigurationCompositionException(
                    $"FormField '{field.Key}' cannot have both Lookup and DataPicker.");
        }
    }

    private static void EnsureUnique(IEnumerable<string> keys, string entityName)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var key in keys)
        {
            if (!seen.Add(key))
                throw new ConfigurationCompositionException(
                    $"Duplicate {entityName} key '{key}' after composing Base and Extensions.");
        }
    }

    private static Comparison<T> CreateComparer<T>(
        Func<T, int> displayOrder,
        Func<T, long?> extensionId,
        Func<T, long> id,
        Func<T, string> key,
        IReadOnlyDictionary<long, int> extensionOrders)
    {
        return (left, right) =>
        {
            var result = displayOrder(left).CompareTo(displayOrder(right));
            if (result != 0) return result;

            result = (extensionId(left) ?? 0).CompareTo(extensionId(right) ?? 0);
            if (result != 0) return result;

            var leftExtensionOrder = extensionId(left) is long leftId
                ? extensionOrders.GetValueOrDefault(leftId)
                : 0;
            var rightExtensionOrder = extensionId(right) is long rightId
                ? extensionOrders.GetValueOrDefault(rightId)
                : 0;
            result = leftExtensionOrder.CompareTo(rightExtensionOrder);
            if (result != 0) return result;

            result = id(left).CompareTo(id(right));
            if (result != 0) return result;

            return stringComparer(key(left), key(right));
        };
    }

    private static int stringComparer(string left, string right)
        => StringComparer.Ordinal.Compare(left, right);
}
