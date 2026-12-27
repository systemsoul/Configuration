using Intek_BackofficeConfig.Configuration;

namespace Intek_BackofficeConfig.Modules;

/// <summary>
/// سازگار با کدهای قدیمی؛ logic ترکیب extensionها به ConfigurationResolver منتقل شده است.
/// </summary>
[Obsolete("Use IConfigurationResolver instead.")]
public class FeatureComposer
{
    public static void ApplyAffects(IList<Feature> features)
    {
        new ConfigurationResolver().ApplyExtensions(features);
    }
}