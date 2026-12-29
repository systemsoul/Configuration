using Intek_BackofficeConfig.Contracts.Models.Customization;

namespace Intek_BackofficeConfig.Contracts.Provider;


public interface ICustomizationGroupProvider
{
    IReadOnlyCollection<CustomizationGroup> GetGroupsForUser(string userId);
}