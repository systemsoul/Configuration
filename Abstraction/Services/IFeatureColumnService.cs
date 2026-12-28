namespace Intek_BackofficeConfig.Contracts.Provider;

public interface IFeatureColumnService
{
    IList<ColumnConfig> GetColumns(string featureKey);
}