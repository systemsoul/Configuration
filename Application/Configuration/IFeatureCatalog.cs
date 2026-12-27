namespace Intek_BackofficeConfig.Application.Configuration;

/// <summary>
/// Application port for feature definitions and their configuration factories.
/// </summary>
public interface IFeatureCatalog
{
    IReadOnlyDictionary<string, FeatureDefinition> All { get; }

    FeatureDefinition Get(string id);
}
