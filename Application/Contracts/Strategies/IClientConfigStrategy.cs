using Intek_BackofficeConfig.Contracts.Models;
namespace Intek_BackofficeConfig.Contracts.Strategies;

public interface IClientConfigStrategy
{
    string ClientName { get; }
    Config Build();
}
