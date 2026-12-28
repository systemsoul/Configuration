using System.Text.Json;
using Configuration.Domain.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Idempotently inserts the initial configuration data. Existing rows are never
/// overwritten, so application/database changes are not reset on startup.
/// </summary>
public sealed class ConfigurationDatabaseSeeder
{
    private readonly ConfigurationDbContext _dbContext;

    public ConfigurationDatabaseSeeder(ConfigurationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = ConfigurationSeedLoader.Current;

        // These sets are small (169 definitions and a handful of services), so
        // loading them once is simpler and avoids per-feature round trips.
        var definitions = (await _dbContext.FeatureDefinitions
                .ToListAsync(cancellationToken))
            .ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);
        var services = (await _dbContext.Services
                .ToListAsync(cancellationToken))
            .ToDictionary(item => item.Code, StringComparer.OrdinalIgnoreCase);
        var pspCodes = (await _dbContext.Psps
                .Select(item => item.Code)
                .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var navigationClients = (await _dbContext.Navigations
                .Select(item => item.ClientName)
                .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var seenDefinitionIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var seed in snapshot.FeatureDefinitions)
        {
            ValidateDefinition(seed);
            if (!seenDefinitionIds.Add(seed.Id))
            {
                throw new InvalidOperationException($"Duplicate feature definition '{seed.Id}' in the seed.");
            }

            if (definitions.ContainsKey(seed.Id))
            {
                continue;
            }

            var entity = new FeatureDefinitionEntity
            {
                Id = seed.Id,
                Key = seed.Key,
                Name = seed.Name,
                ServiceCode = seed.ServiceCode,
                ModuleName = seed.ModuleName,
                ConfigurationJson = RequiredJson(seed.Configuration, $"feature definition '{seed.Id}'"),
            };
            _dbContext.FeatureDefinitions.Add(entity);
            definitions.Add(entity.Id, entity);
        }

        foreach (var pspSeed in snapshot.Psps)
        {
            if (string.IsNullOrWhiteSpace(pspSeed.Code))
            {
                throw new InvalidOperationException("A PSP code is required in the seed.");
            }

            if (!pspCodes.Add(pspSeed.Code))
            {
                continue;
            }

            var psp = new PspEntity
            {
                Code = pspSeed.Code,
                Name = string.IsNullOrWhiteSpace(pspSeed.Name) ? pspSeed.Code : pspSeed.Name,
                Logo = pspSeed.Logo ?? string.Empty,
            };
            _dbContext.Psps.Add(psp);

            for (var serviceIndex = 0; serviceIndex < pspSeed.Services.Count; serviceIndex++)
            {
                var serviceSeed = pspSeed.Services[serviceIndex];
                if (!services.TryGetValue(serviceSeed.Code, out var service))
                {
                    service = new ServiceEntity
                    {
                        Code = serviceSeed.Code,
                        Name = string.IsNullOrWhiteSpace(serviceSeed.Name) ? serviceSeed.Code : serviceSeed.Name,
                    };
                    _dbContext.Services.Add(service);
                    services.Add(service.Code, service);
                }

                var pspService = new PspServiceEntity
                {
                    Psp = psp,
                    Service = service,
                    SortOrder = serviceIndex,
                };
                psp.PspServices.Add(pspService);
                service.PspServices.Add(pspService);

                for (var moduleIndex = 0; moduleIndex < serviceSeed.Modules.Count; moduleIndex++)
                {
                    var moduleSeed = serviceSeed.Modules[moduleIndex];
                    var module = new ConfigurationModuleEntity
                    {
                        PspService = pspService,
                        Name = moduleSeed.Name,
                        Enabled = moduleSeed.Enabled,
                        SortOrder = moduleIndex,
                    };
                    pspService.Modules.Add(module);

                    for (var featureIndex = 0; featureIndex < moduleSeed.Features.Count; featureIndex++)
                    {
                        var featureSeed = moduleSeed.Features[featureIndex];
                        if (!definitions.TryGetValue(featureSeed.DefinitionId, out var definition))
                        {
                            throw new InvalidOperationException(
                                $"Feature definition '{featureSeed.DefinitionId}' is missing from the seed.");
                        }

                        var assignment = new PspFeatureEntity
                        {
                            Module = module,
                            Definition = definition,
                            SortOrder = featureIndex,
                            ConfigurationJson = OptionalJson(featureSeed.Configuration),
                        };
                        module.Features.Add(assignment);
                        definition.Assignments.Add(assignment);
                    }
                }
            }
        }

        foreach (var navigationSeed in snapshot.Navigations)
        {
            if (string.IsNullOrWhiteSpace(navigationSeed.ClientName))
            {
                throw new InvalidOperationException("A navigation client name is required in the seed.");
            }

            if (!navigationClients.Add(navigationSeed.ClientName))
            {
                continue;
            }

            _dbContext.Navigations.Add(new NavigationEntity
            {
                ClientName = navigationSeed.ClientName,
                NavigationJson = RequiredJson(
                    navigationSeed.Navigation,
                    $"navigation '{navigationSeed.ClientName}'"),
            });
        }

        // EF Core wraps this single SaveChanges call in a transaction for a
        // relational provider, so a failed initial seed does not leave a partial
        // catalog behind.
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateDefinition(FeatureDefinitionSeed seed)
    {
        if (string.IsNullOrWhiteSpace(seed.Id))
        {
            throw new InvalidOperationException("A feature definition id is required in the seed.");
        }
    }

    private static string RequiredJson(JsonElement element, string description)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException($"Missing or invalid JSON configuration for {description}.");
        }
        return element.GetRawText();
    }

    private static string? OptionalJson(JsonElement? element)
    {
        if (element is null || element.Value.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
        {
            return null;
        }

        if (element.Value.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException("A PSP feature override must contain a JSON object.");
        }
        return element.Value.GetRawText();
    }
}
