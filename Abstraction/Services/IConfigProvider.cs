
namespace Intek_BackofficeConfig.Contracts.Provider;

using Intek_BackofficeConfig.Contracts.Models;

public interface IConfigProvider
{
    Config GetConfig(string clientName);

   
}