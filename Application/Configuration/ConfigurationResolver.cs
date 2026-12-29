namespace Intek_BackofficeConfig.Application.Configuration;

public interface IConfigurationResolver
{
    Task<FeatureConfigurationDto> ResolveAsync(
        ResolveFeatureConfigurationRequest request,
        CancellationToken cancellationToken = default);
}
