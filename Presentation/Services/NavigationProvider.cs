using Intek_BackofficeConfig.Contracts.Strategies;
using Intek_BackofficeConfig.Contracts.Models.Navigations;
using INavigationProvider = Intek_BackofficeConfig.Contracts.Provider.INavigationProvider;

namespace Intek_BackofficeConfig.Services;

public class NavigationProvider : INavigationProvider

{
    private readonly IDictionary<string, IClientNavigationStrategy> _strategies;
    
    public NavigationProvider(IEnumerable<IClientNavigationStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(x => x.ClientName, StringComparer.OrdinalIgnoreCase);
    }
    
    public Navigation GetNavigation(string clientName)
    {
        return GetStrategy(clientName).Build();
    }
  

    private IClientNavigationStrategy GetStrategy(string clientName)
    {
        if (!_strategies.TryGetValue(clientName, out var strategy))
            throw new InvalidOperationException($"Client '{clientName}' not supported.");

        return strategy;
    }
}