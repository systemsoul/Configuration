
namespace Configuration.Application.Ports;

using Configuration.Contracts.Models;

public interface IConfigProvider
{
    Config GetConfig(string clientName);

   
}