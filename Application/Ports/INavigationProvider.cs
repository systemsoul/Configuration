using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Application.Ports;

public interface INavigationProvider
{
  public Navigation GetNavigation(string clientName);
}