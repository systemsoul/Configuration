using Intek_BackofficeConfig.Domain.Entities;
using ContextMenuAction = Intek_BackofficeConfig.Domain.Entities.ContextMenuAction;
using Feature = Intek_BackofficeConfig.Domain.Entities.Feature;
using FormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using FormField = Intek_BackofficeConfig.Domain.Entities.FormField;
using GridConfig = Intek_BackofficeConfig.Domain.Entities.GridConfig;
using SearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;

namespace Intek_BackofficeConfig.Application.Configuration;

public sealed class FeatureConfigurationAggregate
{
    public Feature Feature { get; init; } = null!;
    public FormConfig? FormConfig { get; init; }
    public GridConfig? GridConfig { get; init; }
    public SearchBoxConfig? SearchBoxConfig { get; init; }
    public ContextMenuConfig? ContextMenuConfig { get; init; }
    public IReadOnlyList<FeatureExtension> Extensions { get; init; } = Array.Empty<FeatureExtension>();
}

// Composer output is still an entity graph, but it is detached from EF query
// construction. DTO mapping happens only after all merge rules have passed.
public sealed class ComposedFeatureConfiguration
{
    public Feature Feature { get; init; } = null!;
    public FormConfig? FormConfig { get; init; }
    public GridConfig? GridConfig { get; init; }
    public SearchBoxConfig? SearchBoxConfig { get; init; }
    public ContextMenuConfig? ContextMenuConfig { get; init; }
    public List<FormGroup> Groups { get; init; } = new();
    public List<FormField> Fields { get; init; } = new();
    public List<GridColumn> Columns { get; init; } = new();
    public List<SearchField> SearchFields { get; init; } = new();
    public List<ContextMenuAction> Actions { get; init; } = new();
}

public class ConfigurationException : Exception
{
    public ConfigurationException(string message) : base(message)
    {
    }
}

public sealed class FeatureNotFoundException : ConfigurationException
{
    public FeatureNotFoundException(string featureCode)
        : base($"Feature '{featureCode}' was not found.")
    {
    }
}

public sealed class PspNotFoundException : ConfigurationException
{
    public PspNotFoundException(string pspCode)
        : base($"PSP '{pspCode}' was not found.")
    {
    }
}

public sealed class FeatureNotActiveException : ConfigurationException
{
    public FeatureNotActiveException(string featureCode)
        : base($"Feature '{featureCode}' or one of its parent records is not active.")
    {
    }
}

public sealed class AmbiguousFeatureConfigurationException : ConfigurationException
{
    public AmbiguousFeatureConfigurationException(string featureCode)
        : base($"Feature '{featureCode}' is ambiguous. Specify ModuleCode and/or PspCode.")
    {
    }
}

public sealed class ConfigurationCompositionException : ConfigurationException
{
    public ConfigurationCompositionException(string message) : base(message)
    {
    }
}
