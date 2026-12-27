namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Charge;

/// <summary>
/// گزارش سرجمع شارژ کارت
/// </summary>
public static class CardRechargeSummaryReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardRechargeSummary",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateAgency(),
                CreateCardGroup(),
                CreateSegment(),
                CreateCardType(),
                CreateCardPattern()
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromDate() => new()
    {
        Key = "fromDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "از تاریخ",
        Required =  true,
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        Required =  true,
        IsDateRange = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "agency",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardgroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "cardGroup",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segmentId",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        DependsOn = "cardgroupId",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS" },
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" },
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPatternId",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "cardPattern",
        RequireOneOfGroup = "group"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "chargeCount",
            DisplayName = "تعداد شارژ",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ شارژ",
            Pipe = "price"
        },
    };
}