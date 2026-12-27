namespace Intek_BackofficeConfig.Domain;

/// <summary>
/// سرویسی که یک PSP می‌تواند داشته باشد یا نداشته باشد.
/// </summary>
public sealed class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    /// <summary>کد یکتای سرویس، مثلاً Issuer یا Customers</summary>
    public string Code { get; set; } = default!;

    public IList<PspService> PspServices { get; set; } = new List<PspService>();
}
