using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Contracts.Strategies;

public interface IClientNavigationStrategy
{
    string ClientName { get; }
    
    Navigation Build();
}