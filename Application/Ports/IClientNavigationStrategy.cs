using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Application.Ports;

public interface IClientNavigationStrategy
{
    string ClientName { get; }
    
    Navigation Build();
}