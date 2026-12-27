using Intek_BackofficeConfig.Contracts.Models.Table;

namespace Intek_BackofficeConfig.Application.Ports;

public interface IFeatureColumnService
{
    IList<ColumnConfig> GetColumns(string featureKey);
}