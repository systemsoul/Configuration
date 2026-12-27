
namespace Intek_BackofficeConfig.Application.Ports;

using Intek_BackofficeConfig.Contracts.Models;

public interface IConfigProvider
{
    Config GetConfig(string clientName);

   
}