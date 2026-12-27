using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Domain;

namespace Intek_BackofficeConfig.Infrastructure.Configuration;

/// <summary>
/// In-memory PSP/service metadata adapter. It is not a database repository.
/// </summary>
public sealed class PspRegistry : IPspMetadataProvider
{
    private readonly IPspConfigurationCatalog _catalog;
    private readonly IReadOnlyDictionary<string, Psp> _psps;
    private readonly IReadOnlyDictionary<string, Service> _services;

    public PspRegistry(IPspConfigurationCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _psps = CreatePsps(catalog);
        _services = CreateServices(catalog);
    }

    public bool TryGetPsp(string code, out Psp? psp)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            psp = null;
            return false;
        }

        var found = _psps.TryGetValue(code, out var definition);
        psp = found ? Clone(definition!) : null;
        return found;
    }

    public bool TryGetService(string pspCode, string code, out Service? service)
    {
        var psp = _catalog.All.FirstOrDefault(item =>
            string.Equals(item.Code, pspCode, StringComparison.OrdinalIgnoreCase));

        if (psp is null || !psp.Services.Any(item =>
                string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase)))
        {
            service = null;
            return false;
        }

        return TryGetServiceMetadata(code, out service);
    }

    public string ResolveServiceKey(string pspCode, string moduleName)
    {
        var psp = _catalog.All.FirstOrDefault(item =>
            string.Equals(item.Code, pspCode, StringComparison.OrdinalIgnoreCase));

        if (psp is null)
        {
            return moduleName;
        }

        foreach (var service in psp.Services)
        {
            if (service.Modules.Any(module =>
                    string.Equals(module.Name, moduleName, StringComparison.OrdinalIgnoreCase)))
            {
                return service.Code;
            }
        }

        return moduleName;
    }

    private bool TryGetServiceMetadata(string code, out Service? service)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            service = null;
            return false;
        }

        var found = _services.TryGetValue(code, out var definition);
        service = found ? Clone(definition!) : null;
        return found;
    }

    private static IReadOnlyDictionary<string, Psp> CreatePsps(IPspConfigurationCatalog catalog)
    {
        var result = new Dictionary<string, Psp>(StringComparer.OrdinalIgnoreCase);
        var id = 1;

        foreach (var definition in catalog.All)
        {
            result.Add(definition.Code, new Psp
            {
                Id = id++,
                Code = definition.Code,
                Name = definition.Code,
                Logo = string.Empty,
            });
        }

        return result;
    }

    private static IReadOnlyDictionary<string, Service> CreateServices(IPspConfigurationCatalog catalog)
    {
        var result = new Dictionary<string, Service>(StringComparer.OrdinalIgnoreCase);

        foreach (var psp in catalog.All)
        {
            foreach (var service in psp.Services)
            {
                if (result.ContainsKey(service.Code))
                {
                    continue;
                }

                result.Add(service.Code, new Service
                {
                    Id = result.Count + 1,
                    Code = service.Code,
                    Name = service.Code,
                });
            }
        }

        return result;
    }

    private static Psp Clone(Psp source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Code = source.Code,
        Logo = source.Logo,
    };

    private static Service Clone(Service source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Code = source.Code,
    };
}
