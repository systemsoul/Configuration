using Configuration.Application.Configuration;
using Configuration.Domain;
using Microsoft.EntityFrameworkCore;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Resolves PSP/service metadata from the same database composition used by
/// <see cref="DatabaseConfigurationCatalog"/>.
/// </summary>
public sealed class DatabasePspMetadataProvider : IPspMetadataProvider
{
    private readonly ConfigurationDbContext _dbContext;

    public DatabasePspMetadataProvider(ConfigurationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public bool TryGetPsp(string code, out Psp? psp)
    {
        psp = null;
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        var normalizedCode = code.ToUpperInvariant();
        var entity = _dbContext.Psps
            .AsNoTracking()
            .FirstOrDefault(item => item.Code.ToUpper() == normalizedCode);
        if (entity is null)
        {
            return false;
        }

        psp = new Psp
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Logo = entity.Logo,
        };
        return true;
    }

    public bool TryGetService(string pspCode, string code, out Service? service)
    {
        service = null;
        if (string.IsNullOrWhiteSpace(pspCode) || string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        var normalizedPspCode = pspCode.ToUpperInvariant();
        var normalizedServiceCode = code.ToUpperInvariant();
        var belongsToPsp = _dbContext.PspServices
            .AsNoTracking()
            .Any(item => item.Psp.Code.ToUpper() == normalizedPspCode &&
                         item.Service.Code.ToUpper() == normalizedServiceCode);
        if (!belongsToPsp)
        {
            return false;
        }

        var entity = _dbContext.Services
            .AsNoTracking()
            .FirstOrDefault(item => item.Code.ToUpper() == normalizedServiceCode);
        if (entity is null)
        {
            return false;
        }

        service = new Service
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
        };
        return true;
    }

    public string ResolveServiceKey(string pspCode, string moduleName)
    {
        if (string.IsNullOrWhiteSpace(pspCode))
        {
            return moduleName;
        }

        var normalizedPspCode = pspCode.ToUpperInvariant();
        var normalizedModuleName = (moduleName ?? string.Empty).ToUpperInvariant();
        var serviceCode = _dbContext.PspServices
            .AsNoTracking()
            .Where(item => item.Psp.Code.ToUpper() == normalizedPspCode &&
                           item.Modules.Any(module => module.Name.ToUpper() == normalizedModuleName))
            .OrderBy(item => item.SortOrder)
            .Select(item => item.Service.Code)
            .FirstOrDefault();

        return serviceCode ?? moduleName!;
    }
}
