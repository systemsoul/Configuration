namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Other;

/// <summary>
/// گزارش سود ناشی از رسوب
/// </summary>
public static class FloatBasedInterestReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "FloatBasedInterest",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateAsCardNo(),
                CreateToCardNo(),
                CreateAgency(),
                CreateCardType(),
                CreateCardGroup(),
                CreateSegment(),
                CreateMarket(),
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
        Required = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        Required = true,
        DateRangeStartControlName = "fromDate",
        
    };

    private static SearchBoxConfig CreateAsCardNo() => new()
    {
        Key = "fromPanNumber",
        Label = "از شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره کارت",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateToCardNo() => new()
    {
        Key = "toPanNumber",
        Label = "تا شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "شماره کارت",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "number",
        PickerKey = "agency",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES", Multiple = true },
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "cardGroup",
       RequireOneOfGroup = "group",
       FilterType = "number",
       
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segment",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        DependsOn = "cardGroupId",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS", Multiple = false }};

    private static SearchBoxConfig CreateMarket() => new()
    {
        Key = "terminalGroupId",
        Label = "مارکت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "مارکت",
        LookupItems = new LookupItem { SourceKey = "MARKETS" }
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "patterns",
        Label = "الگوی کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "CARD_PATTERNS", Multiple = true },
        RequireOneOfGroup = "group"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "agencyName",
            DisplayName = "نمایندگی",
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "patternTitle",
            DisplayName = "الگو",
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "sood",
            DisplayName = "درصد رسوب",
        },
        new ColumnConfig
        {
            Key = "deposit",
            DisplayName = "رسوب",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "سود",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "issueDate",
            DisplayName = "تاریخ صدور کارت",
            Pipe = "date"
        },
    };
}