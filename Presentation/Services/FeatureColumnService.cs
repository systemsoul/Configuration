using Intek_BackofficeConfig.Contracts.Provider;
using Intek_BackofficeConfig.Contracts.Models.Table;
using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Infrastructure.Adapters;
using Intek_BackofficeConfig.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace Intek_BackofficeConfig.Services;

public sealed class FeatureColumnService : IFeatureColumnService
{
    private readonly SettingOptions _options;
    private readonly IClientConfigurationResolver _resolver;

    public FeatureColumnService(
        IClientConfigurationResolver resolver,
        IOptions<SettingOptions> options)
    {
        _resolver = resolver;
        _options = options.Value;
    }

    public async Task<IList<ColumnConfig>> GetColumnsAsync(
        string featureKey,
        CancellationToken cancellationToken = default)
    {
        var matches = (await _resolver.ResolveAsync(_options.Client, cancellationToken))
            .SelectMany(module => module.Features.Select(feature => new { Module = module, Feature = feature }))
            .Where(x => string.Equals(x.Feature.FeatureCode, featureKey, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(x.Feature.FeatureName, featureKey, StringComparison.OrdinalIgnoreCase)
                        || string.Equals($"{x.Module.Code}:{x.Feature.FeatureCode}", featureKey,
                            StringComparison.OrdinalIgnoreCase))
            .Take(2)
            .ToList();

        if (matches.Count > 1)
            throw new InvalidOperationException(
                $"Feature key '{featureKey}' is ambiguous for PSP '{_options.Client}'. Use a module-qualified code.");
        if (matches.Count == 0)
            return new List<ColumnConfig>();

        return LegacyConfigurationDtoMapper.ToFeature(matches[0].Feature).ColumnConfigs ?? new List<ColumnConfig>();
    }
}
