using ApiConfig = Configuration.Contracts.Models.Config;

namespace Configuration.Application.Configuration;

/// <summary>
/// Reads a client's configuration composition from the persistence adapter.
/// The returned object is the same API contract used by the existing resolver.
/// </summary>
public interface IConfigurationCatalog
{
    ApiConfig Get(string clientCode);
}
