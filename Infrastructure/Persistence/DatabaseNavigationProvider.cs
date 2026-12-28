using Configuration.Application.Ports;
using Configuration.Contracts.Models.Navigations;
using Microsoft.EntityFrameworkCore;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Reads recursive navigation trees from SQL Server instead of client-specific
/// in-memory strategies.
/// </summary>
public sealed class DatabaseNavigationProvider : INavigationProvider
{
    private readonly ConfigurationDbContext _dbContext;

    public DatabaseNavigationProvider(ConfigurationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public Navigation GetNavigation(string clientName)
    {
        if (clientName is null)
        {
            throw new InvalidOperationException("Client '' not supported.");
        }

        var normalizedCode = clientName.ToUpperInvariant();
        var entity = _dbContext.Navigations
            .AsNoTracking()
            .FirstOrDefault(item => item.ClientName.ToUpper() == normalizedCode)
            ?? throw new InvalidOperationException($"Client '{clientName}' not supported.");

        return ConfigurationJsonSerializer.DeserializeNavigation(entity.NavigationJson);
    }
}
