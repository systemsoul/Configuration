namespace Intek_BackofficeConfig.Domain;

/// <summary>
/// ماژول متعلق به یک PspService؛ هر سرویس می‌تواند چند ماژول داشته باشد.
/// </summary>
public sealed class Module
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public PspService PspService { get; set; } = default!;

    public bool IsEnabled { get; set; }

    public IList<global::Intek_BackofficeConfig.Domain.Feature> Features { get; set; } = new List<global::Intek_BackofficeConfig.Domain.Feature>();
}
