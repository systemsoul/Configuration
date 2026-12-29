namespace Intek_BackofficeConfig.Contracts.Provider;

public interface IFeatureColumnService
{
    Task<IList<ColumnConfig>> GetColumnsAsync(
        string featureKey,
        CancellationToken cancellationToken = default);
}
