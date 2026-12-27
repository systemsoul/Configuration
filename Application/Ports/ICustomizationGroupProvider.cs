using Intek_BackofficeConfig.Contracts.Models.Customization;

namespace Intek_BackofficeConfig.Application.Ports;


public interface ICustomizationGroupProvider
{
    IReadOnlyCollection<CustomizationGroup> GetGroupsForUser(string userId);
}