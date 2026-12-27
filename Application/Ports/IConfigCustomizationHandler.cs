using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;

namespace Intek_BackofficeConfig.Application.Ports;

public interface IConfigCustomizationHandler
{
    void Apply(
        Feature feature,
        FeatureCustomization customization);
}