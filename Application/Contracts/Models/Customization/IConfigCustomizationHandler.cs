using Intek_BackofficeConfig.Contracts.Models;
namespace Intek_BackofficeConfig.Contracts.Models.Customization;

public interface IConfigCustomizationHandler
{
    void Apply(
        Feature feature,
        FeatureCustomization customization);
}