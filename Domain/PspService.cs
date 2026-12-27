namespace Intek_BackofficeConfig.Domain;

/// <summary>
/// ارتباط یک PSP با یک Service و وضعیت فعال بودن آن برای این PSP.
/// </summary>
public sealed class PspService
{
    public int Id { get; set; }

    public Service Service { get; set; } = default!;

    public Psp Psp { get; set; } = default!;

    public bool IsEnabled { get; set; }

    public IList<global::Intek_BackofficeConfig.Domain.Module> Modules { get; set; } = new List<global::Intek_BackofficeConfig.Domain.Module>();
}
