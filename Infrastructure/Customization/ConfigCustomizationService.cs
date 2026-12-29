using Intek_BackofficeConfig.Contracts.Provider;
using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;

namespace Intek_BackofficeConfig.Infrastructure.Customization;

public sealed class ConfigCustomizationService : IConfigCustomizationService
{
    private readonly ICurrentUserProvider _currentUserProvider;
    private readonly ICustomizationGroupProvider _groupProvider;
    private readonly IEnumerable<IConfigCustomizationHandler> _handlers;

    public ConfigCustomizationService(
        ICurrentUserProvider currentUserProvider,
        ICustomizationGroupProvider groupProvider,
        IEnumerable<IConfigCustomizationHandler> handlers)
    {
        _currentUserProvider = currentUserProvider;
        _groupProvider = groupProvider;
        _handlers = handlers;
    }

    public void Customize(IEnumerable<Module> modules)
    {
        var userId = _currentUserProvider.GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return;

        var groups = _groupProvider.GetGroupsForUser(userId);

        if (groups.Count == 0)
            return;

        foreach (var feature in modules.SelectMany(module => module.Features))
        {
            foreach (var group in groups)
            {
                if (!group.Features.TryGetValue(
                        feature.FeatureName,
                        out var customization))
                {
                    continue;
                }

                foreach (var handler in _handlers)
                {
                    handler.Apply(feature, customization);
                }
            }
        }
    }
}