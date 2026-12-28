using Configuration.Application.Configuration;
using Configuration.Contracts.Models;
using Microsoft.EntityFrameworkCore;
using ApiModule = Configuration.Contracts.Models.Module;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Database-backed replacement for the former in-memory PSP catalog.
/// </summary>
public sealed class DatabaseConfigurationCatalog : IConfigurationCatalog
{
    private readonly ConfigurationDbContext _dbContext;

    public DatabaseConfigurationCatalog(ConfigurationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public Config Get(string clientCode)
    {
        if (clientCode is null)
        {
            throw new InvalidOperationException("PSP '' is not registered.");
        }

        var normalizedCode = clientCode.ToUpperInvariant();
        var psp = _dbContext.Psps
            .AsNoTracking()
            .Include(item => item.PspServices)
                .ThenInclude(item => item.Modules)
                    .ThenInclude(item => item.Features)
                        .ThenInclude(item => item.Definition)
            .AsSplitQuery()
            .FirstOrDefault(item => item.Code.ToUpper() == normalizedCode)
            ?? throw new InvalidOperationException($"PSP '{clientCode}' is not registered.");

        var config = new Config { ClientName = psp.Code };
        foreach (var pspService in psp.PspServices.OrderBy(item => item.SortOrder))
        {
            foreach (var module in pspService.Modules.OrderBy(item => item.SortOrder))
            {
                var features = module.Features
                    .OrderBy(item => item.SortOrder)
                    .Select(item =>
                    {
                        var json = item.ConfigurationJson ?? item.Definition.ConfigurationJson;
                        if (string.IsNullOrWhiteSpace(json))
                        {
                            throw new InvalidOperationException(
                                $"Feature definition '{item.DefinitionId}' has no configuration.");
                        }
                        return ConfigurationJsonSerializer.DeserializeFeature(json);
                    })
                    .ToList();

                config.Modules.Add(new ApiModule
                {
                    ModuleName = module.Name,
                    Enabled = module.Enabled,
                    Features = features,
                });
            }
        }

        return config;
    }
}
