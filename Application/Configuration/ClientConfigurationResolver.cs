using Microsoft.EntityFrameworkCore;
using Intek_BackofficeConfig.Infrastructure.Persistence;

namespace Intek_BackofficeConfig.Application.Configuration;

public interface IClientConfigurationResolver
{
    Task<ClientConfigurationDto> ResolveAsync(string pspCode, CancellationToken cancellationToken = default);
}

// Compatibility use-case for the existing client-wide endpoint. It uses the
// same resolver/composer as the single-feature API rather than maintaining a
// second composition implementation.
public sealed class ClientConfigurationResolver : IClientConfigurationResolver
{
    private readonly ConfigurationDbContext _db;
    private readonly IConfigurationResolver _featureResolver;

    public ClientConfigurationResolver(
        ConfigurationDbContext db,
        IConfigurationResolver featureResolver)
    {
        _db = db;
        _featureResolver = featureResolver;
    }

    public async Task<ClientConfigurationDto> ResolveAsync(
        string pspCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pspCode))
            throw new ArgumentException("PSP code is required.", nameof(pspCode));

        var psp = await _db.Psps.AsNoTracking()
            .Include(x => x.Services)
            .ThenInclude(x => x.Modules)
            .ThenInclude(x => x.Features)
            .SingleOrDefaultAsync(x => x.Code == pspCode, cancellationToken);
        if (psp is null)
            throw new PspNotFoundException(pspCode);

        var result = new ClientConfigurationDto { PspCode = psp.Code };
        foreach (var pspService in psp.Services)
        {
            foreach (var module in pspService.Modules)
            {
                var moduleDto = new ClientModuleDto
                {
                    Code = module.Code,
                    Name = module.Name,
                    IsEnabled = pspService.IsEnabled && module.IsEnabled
                };

                foreach (var feature in module.Features)
                {
                    // The legacy endpoint keeps its module shell, but inactive
                    // features are not returned as usable configuration.
                    if (!pspService.IsEnabled || !module.IsEnabled || !feature.IsEnabled)
                        continue;

                    moduleDto.Features.Add(await _featureResolver.ResolveAsync(
                        new ResolveFeatureConfigurationRequest(
                            feature.Code,
                            module.Code,
                            psp.Code,
                            feature.Id),
                        cancellationToken));
                }
                result.Modules.Add(moduleDto);
            }
        }

        return result;
    }
}
