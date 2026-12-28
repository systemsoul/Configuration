using Configuration.Contracts.Models.Customization;

namespace Configuration.Application.Ports;


public interface ICustomizationGroupProvider
{
    IReadOnlyCollection<CustomizationGroup> GetGroupsForUser(string userId);
}