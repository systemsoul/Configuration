using Configuration.Contracts.Models.Navigations;

namespace Configuration.Application.Ports;

public interface IClientNavigationStrategy
{
    string ClientName { get; }
    
    Navigation Build();
}