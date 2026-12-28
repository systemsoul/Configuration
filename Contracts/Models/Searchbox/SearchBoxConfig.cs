namespace Intek_BackofficeConfig.Contracts.Models.Searchbox;

public sealed class SearchBoxConfig
{
    public string Key { get; init; } = default!;

    public string Label { get; init; } = default!;

    public string ComponentType { get; init; } = default!;

    public bool UseDirectiveValue { get; init; }

    public string? FilterType { get; init; }

    public string? Operator { get; init; }

    public string? CollectionOperator { get; init; }

    public string? CollectionField { get; init; }

    public string? ControlName { get; init; }

    public string? Placeholder { get; init; }

    public LookupItem? LookupItems { get; init; }

    public ButtonToggleItem? ButtonToggleItems { get; init; }

    public DialogContent? DialogContent { get; init; }

    public string? PickerKey { get; set; }

    /** فیلد همیشه اجباری باشد (منطق AND) */
    public bool? Required { get; set; }

    /**
     * نام گروه برای اعتبارسنجی شرطی (منطق OR).
     * اگر چند فیلد یک نام گروه مشترک داشته باشند، حداقل یکی باید پر باشد.
     * مثال: requireOneOfGroup: "contactInfo"
     */
    public string? RequireOneOfGroup { get; init; }

    public string? DependsOn { get; init; }

    public bool? IsDateRange { get; init; }
    public bool ShowTime { get; set; }
    
    
    /// <summary>
    /// اگر true باشد مقدار فیلتر به صورت آرایه ارسال می‌شود
    /// </summary>
    public bool AsArray { get; init; }
    
    /// <summary>
    /// نام کنترل «از تاریخ» که حداقل روز قابل انتخاب را در تقویم «تا تاریخ» تعیین می‌کند.
    /// این پراپرتی فقط روی فیلد «تا تاریخ» تنظیم می‌شود.
    /// مقدار آن باید برابر ControlName فیلد شروع باشد. اگر ControlName تعریف نشده،
    /// از Key فیلد شروع استفاده کنید. برای نمونه: "fromDate".
    /// </summary>
    public string? DateRangeStartControlName { get; init; }
    
    
}
