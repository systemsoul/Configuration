namespace Intek_BackofficeConfig.Application.Configuration;

public interface IClientConfigurationResolver
{
    Task<ClientConfigurationDto> ResolveAsync(
        string pspCode,
        CancellationToken cancellationToken = default);
}
