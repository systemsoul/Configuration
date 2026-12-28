
using Configuration.Contracts.Models;

namespace Configuration.Application.Ports;

public interface IConfigProvider
{
    Config GetConfig(string clientName);

   
}