using Configuration.Contracts.Models.Navigations;

namespace Configuration.Application.Ports;

public interface INavigationProvider
{
  public Navigation GetNavigation(string clientName);
}