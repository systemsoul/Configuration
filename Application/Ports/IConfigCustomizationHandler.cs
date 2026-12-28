using Configuration.Contracts.Models;
using Configuration.Contracts.Models.Customization;

namespace Configuration.Application.Ports;

public interface IConfigCustomizationHandler
{
    void Apply(
        Feature feature,
        FeatureCustomization customization);
}