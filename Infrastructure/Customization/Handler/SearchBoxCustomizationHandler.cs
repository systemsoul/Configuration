using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;

namespace Intek_BackofficeConfig.Infrastructure.Customization.Handler;

public sealed class SearchBoxCustomizationHandler
    : IConfigCustomizationHandler
{
    public void Apply(
        Feature feature,
        FeatureCustomization customization)
    {
        if (feature.SearchBoxConfigs is null)
        {
            return;
        }

        var hiddenKeys = customization.HiddenSearchBoxKeys.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        feature.SearchBoxConfigs.RemoveAll(searchBox =>
            hiddenKeys.Contains(searchBox.Key));

        var requiredKeys = customization.RequiredSearchBoxKeys.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        foreach (var searchBox in feature.SearchBoxConfigs)
        {
            if (requiredKeys.Contains(searchBox.Key))
                searchBox.Required = true;
        }
    }
}
