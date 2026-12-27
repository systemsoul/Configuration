using ApiConfig = Intek_BackofficeConfig.Contracts.Models.Config;
using Domain = Intek_BackofficeConfig.Domain;

namespace Intek_BackofficeConfig.Application.Configuration;

/// <summary>
/// نتیجه resolver: گراف دامنه و DTO سازگار با API فعلی.
/// </summary>
public sealed class ResolvedConfiguration
{
    public ResolvedConfiguration(Domain.Psp psp, ApiConfig configuration)
    {
        Psp = psp ?? throw new ArgumentNullException(nameof(psp));
        Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public Domain.Psp Psp { get; }

    public ApiConfig Configuration { get; }

    /// <summary>نام کوتاه برای مصرف‌کنندگانی که از resolver استفاده می‌کنند</summary>
    public ApiConfig Config => Configuration;

    public IEnumerable<Domain.PspService> PspServices => Psp.PspServices;

    public IEnumerable<Domain.Module> Modules =>
        Psp.PspServices.SelectMany(ps => ps.Modules);
}
