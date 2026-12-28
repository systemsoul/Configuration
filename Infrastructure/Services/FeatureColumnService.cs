using Configuration.Application.Ports;
using Configuration.Contracts.Models.Table;
using Configuration.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace Configuration.Infrastructure.Services;

public sealed class FeatureColumnService : IFeatureColumnService
{
    private readonly SettingOptions _options;
    private readonly IConfigProvider _configProvider;

    public FeatureColumnService(
        IConfigProvider configProvider,
        IOptions<SettingOptions> options)
    {
        _configProvider = configProvider;
        _options = options.Value;
    }

    public IList<ColumnConfig> GetColumns(string featureKey)
    {
        var config = _configProvider.GetConfig(_options.Client);

        var feature = config.Modules
            .SelectMany(m => m.Features)
            .FirstOrDefault(f => f.FeatureName.Equals(featureKey, StringComparison.OrdinalIgnoreCase));

        if (feature is null)
            return new List<ColumnConfig>();

        return feature.ColumnConfigs ?? new List<ColumnConfig>();
    }
}
