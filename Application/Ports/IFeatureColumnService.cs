using Configuration.Contracts.Models.Table;

namespace Configuration.Application.Ports;

public interface IFeatureColumnService
{
    IList<ColumnConfig> GetColumns(string featureKey);
}