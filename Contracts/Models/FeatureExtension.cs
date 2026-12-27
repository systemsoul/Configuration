namespace Intek_BackofficeConfig.Contracts.Models;

/// <summary>
/// مفهوم ۲: Feature Extension.
/// یک فیچر می‌تواند تنظیمات مشخصی را به فیچر دیگری اضافه یا روی آن اعمال کند.
/// </summary>
public sealed class FeatureExtension
{
    /// <summary>فیچر مبدأ؛ در صورت خالی بودن از فیچر حامل extension استفاده می‌شود</summary>
    public string SourceFeatureKey { get; init; } = string.Empty;

    /// <summary>فیچر مقصد</summary>
    public string TargetFeatureKey { get; init; } = default!;

    public FeatureExtensionType Type { get; init; }

    /// <summary>بار داده متناسب با نوع extension</summary>
    public IList<object>? Payload { get; init; }
}

public enum FeatureExtensionType
{
    /// <summary>افزودن عنصر به FormConfig فیچر مقصد</summary>
    AddField,

    /// <summary>افزودن اکشن به ContextMenuActions فیچر مقصد</summary>
    AddContextAction,

    /// <summary>تغییر ولیدیتورهای یک فیلد در فیچر مقصد</summary>
    ModifyValidator
}
