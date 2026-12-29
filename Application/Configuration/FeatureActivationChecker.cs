using Intek_BackofficeConfig.Domain.Entities;
using Feature = Intek_BackofficeConfig.Domain.Entities.Feature;

namespace Intek_BackofficeConfig.Application.Configuration;

public interface IFeatureActivationChecker
{
    bool IsFeatureActive(Feature feature);
    bool IsExtensionActive(FeatureExtension extension);
}

public sealed class FeatureActivationChecker : IFeatureActivationChecker
{
    public bool IsFeatureActive(Feature feature)
    {
        ArgumentNullException.ThrowIfNull(feature);

        return feature.IsEnabled
               && feature.Module.IsEnabled
               && feature.Module.PspService.IsEnabled;
    }

    public bool IsExtensionActive(FeatureExtension extension)
    {
        ArgumentNullException.ThrowIfNull(extension);

        return extension.IsEnabled
               && extension.SourceFeatureId != extension.TargetFeatureId
               && extension.SourceFeature.Module.PspService.PspId == extension.TargetFeature.Module.PspService.PspId
               && IsFeatureActive(extension.SourceFeature)
               && IsFeatureActive(extension.TargetFeature);
    }
}
