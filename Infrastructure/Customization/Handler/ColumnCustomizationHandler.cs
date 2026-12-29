using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;

namespace Intek_BackofficeConfig.Infrastructure.Customization.Handler;

public sealed class ColumnCustomizationHandler
    : IConfigCustomizationHandler
{
    public void Apply(
        Feature feature,
        FeatureCustomization customization)
    {
        if (feature.ColumnConfigs is null ||
            customization.HiddenColumnKeys.Count == 0)
        {
            return;
        }

        var hiddenKeys = customization.HiddenColumnKeys.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        for (var i = feature.ColumnConfigs.Count - 1; i >= 0; i--)
        {
            if (hiddenKeys.Contains(feature.ColumnConfigs[i].Key))
            {
                feature.ColumnConfigs.RemoveAt(i);
            }
        }
    }
}