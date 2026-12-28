using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Contracts.Provider;

public interface INavigationProvider
{
  public Navigation GetNavigation(string clientName);
}