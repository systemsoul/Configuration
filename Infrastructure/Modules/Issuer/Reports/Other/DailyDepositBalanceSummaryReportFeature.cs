namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Other;

/// <summary>
/// گزارش سرجمع رسوب روزانه
/// </summary>
public static class DailyDepositBalanceSummaryReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "DailyDepositBalanceSummary",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardType(),
                CreateAgency(),
                CreateCardGroup(),
                CreateSegment(),
                CreateProfitRate(),
                CreateTerminalGroup()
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
        Required = true,
        IsDateRange = true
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
        IsDateRange = true
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES", Multiple = false }
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "number",
        PickerKey = "agency"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segment",
        Label = "سگمنت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        PickerKey = "segment"
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupIds",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "in",
        FilterType = "number",
        PickerKey = "cardGroup",
        AsArray = true
    };

    private static SearchBoxConfig CreateProfitRate() => new()
    {
        Key = "profitRate",
        Label = "درصد سود رسوب",
        ComponentType = "text",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "number",
        Placeholder = "درصد سود رسوب"
    };

    private static SearchBoxConfig CreateTerminalGroup() => new()
    {
        Key = "terminalGroupId",
        Label = "گروه پایانه",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "number",
        PickerKey = "market"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "cardTypeId",
            DisplayName = "شناسه نوع کارت",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroupId",
            DisplayName = "شناسه گروه کارت",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "balanceAmount",
            DisplayName = "مبلغ رسوب",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "profitAmount",
            DisplayName = "مبلغ سود رسوب",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "externalId",
            DisplayName = "شناسه خارجی",
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفصیل",
        },
        new ColumnConfig
        {
            Key = "segmentId",
            DisplayName = "شناسه سگمنت",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "terminalGroupId",
            DisplayName = "شناسه گروه پایانه",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "terminalGroupTitle",
            DisplayName = "گروه پایانه",
        },
        new ColumnConfig
        {
            Key = "agencyCode",
            DisplayName = "کد نمایندگی",
        },
        new ColumnConfig
        {
            Key = "agencyName",
            DisplayName = "نام نمایندگی",
        },
       
    };
}