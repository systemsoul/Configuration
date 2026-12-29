namespace Intek_BackofficeConfig.Contracts.Provider;

using Intek_BackofficeConfig.Contracts.Models;

public interface IConfigProvider
{
    Task<Config> GetConfigAsync(string clientName, CancellationToken cancellationToken = default);
}
