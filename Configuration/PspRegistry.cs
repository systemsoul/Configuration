using Intek_BackofficeConfig.Domain;

namespace Intek_BackofficeConfig.Configuration;

/// <summary>
/// metadata موقت PSP و Service که از کاتالوگ ساخته می‌شود.
/// این کلاس repository یا database seam نیست؛ فقط تعریف‌های در-memory را در اختیار resolver می‌گذارد.
/// </summary>
public static class PspRegistry
{
    private static readonly IReadOnlyDictionary<string, Psp> Psps = CreatePsps();
    private static readonly IReadOnlyDictionary<string, Service> Services = CreateServices();

    public static bool TryGetPsp(string code, out Psp? psp)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            psp = null;
            return false;
        }

        var found = Psps.TryGetValue(code, out var definition);
        psp = found ? Clone(definition!) : null;
        return found;
    }

    public static bool TryGetService(string code, out Service? service)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            service = null;
            return false;
        }

        var found = Services.TryGetValue(code, out var definition);
        service = found ? Clone(definition!) : null;
        return found;
    }

    public static bool TryGetService(string pspCode, string code, out Service? service)
    {
        var psp = PspConfigurationCatalog.All.FirstOrDefault(item =>
            string.Equals(item.Code, pspCode, StringComparison.OrdinalIgnoreCase));

        if (psp is null || !psp.Services.Any(item =>
                string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase)))
        {
            service = null;
            return false;
        }

        return TryGetService(code, out service);
    }

    public static string ResolveServiceKey(string pspCode, string moduleName)
    {
        var psp = PspConfigurationCatalog.All.FirstOrDefault(item =>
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

    private static IReadOnlyDictionary<string, Psp> CreatePsps()
    {
        var result = new Dictionary<string, Psp>(StringComparer.OrdinalIgnoreCase);
        var id = 1;

        foreach (var definition in PspConfigurationCatalog.All)
        {
            result.Add(definition.Code, new Psp
            {
                Id = id++,
                // نام نمایشی و لوگو هنوز در منبع موجود نیستند؛ از داده ساختگی استفاده نمی‌کنیم.
                Code = definition.Code,
                Name = definition.Code,
                Logo = string.Empty,
            });
        }

        return result;
    }

    private static IReadOnlyDictionary<string, Service> CreateServices()
    {
        var result = new Dictionary<string, Service>(StringComparer.OrdinalIgnoreCase);

        foreach (var psp in PspConfigurationCatalog.All)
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
