namespace Intek_BackofficeConfig.Domain;

/// <summary>
/// شرکت ارائه‌دهنده خدمات پرداخت (PSP).
/// هر PSP نسخه مستقل نرم‌افزار و پایگاه داده مستقل دارد و اطلاعات PSPهای دیگر
/// در پایگاه داده آن وجود ندارد.
/// </summary>
public sealed class Psp
{
    public int Id { get; set; }

    /// <summary>نام نمایشی PSP</summary>
    public string Name { get; set; } = default!;

    /// <summary>کد یکتای PSP؛ مقدار route client در API فعلی همین مقدار است</summary>
    public string Code { get; set; } = default!;

    public string Logo { get; set; } = default!;

    public IList<PspService> PspServices { get; set; } = new List<PspService>();
}
