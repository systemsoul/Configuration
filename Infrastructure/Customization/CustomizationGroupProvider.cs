using Microsoft.Extensions.Options;
using Configuration.Application.Customization.Options;
using Configuration.Application.Ports;
using Configuration.Contracts.Models.Customization;

namespace Configuration.Infrastructure.Customization;

public sealed class CustomizationGroupProvider : ICustomizationGroupProvider
{
    private readonly IOptionsMonitor<CustomizationGroupsOptions> _options;

    public CustomizationGroupProvider(
        IOptionsMonitor<CustomizationGroupsOptions> options)
    {
        _options = options;
    }

    public IReadOnlyCollection<CustomizationGroup> GetGroupsForUser(
        string userId)
    {
        return _options.CurrentValue.Groups
            .Where(group => group.UserIds.Contains(
                userId,
                StringComparer.OrdinalIgnoreCase))
            .Select(group => new CustomizationGroup
            {
                Name = group.Name,
                UserIds = group.UserIds,

                Features = group.Features.ToDictionary(
                    item => item.Key,
                    item => new FeatureCustomization
                    {
                        RequiredSearchBoxKeys = item.Value.RequiredSearchBoxKeys,
                        HiddenSearchBoxKeys = item.Value.HiddenSearchBoxKeys,
                        HiddenColumnKeys = item.Value.HiddenColumnKeys
                    },
                    StringComparer.OrdinalIgnoreCase)
            })
            .ToArray();
    }
}
