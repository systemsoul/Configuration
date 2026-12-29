namespace Intek_BackofficeConfig.Application.Configuration;

public interface IConfigurationCache
{
    bool TryGet(string key, out FeatureConfigurationDto? value);
    void Set(string key, FeatureConfigurationDto value);
    void InvalidateFeature(string pspCode, string moduleCode, string featureCode);
    void InvalidatePsp(string pspCode);
}

public static class ConfigurationCacheKey
{
    public static string BuildKey(string pspCode, string moduleCode, string featureCode)
        => $"psp:{pspCode}:module:{moduleCode}:feature-configuration:{featureCode}";
}
