namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Issuance;

/// <summary>
/// گزارش سرجمع صدور کارت
/// </summary>
public static class CardIssuanceSummaryReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardIssuanceSummary",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardType(),
                CreateCardGroup(),
                CreateCardPattern(),
                CreateAgency(),
                CreateIndicatorId(),
                CreateAssignCreatedBy(),
                CreateAssignFromDate(),
                CreateAssignToDate(),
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
        IsDateRange = true,
        Required = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        IsDateRange = true,
        Required = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" }
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "groupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPatternId",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "cardPattern"
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        PickerKey = "agency"
    };

    private static SearchBoxConfig CreateIndicatorId() => new()
    {
        Key = "indicator",
        Label = "شماره اندیکاتور",
        ComponentType = "number",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره اندیکاتور"
    };

    private static SearchBoxConfig CreateAssignCreatedBy() => new()
    {
        Key = "assignCreatedBy",
        Label = "کاربر تخصیص دهنده",
        ComponentType = "text",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "کاربر تخصیص دهنده"
    };

    private static SearchBoxConfig CreateAssignFromDate() => new()
    {
        Key = "assignFromDate",
        Label = "از تاریخ تخصیص",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "از تاریخ تخصیص",
    };

    private static SearchBoxConfig CreateAssignToDate() => new()
    {
        Key = "assignToDate",
        Label = "تا تاریخ تخصیص",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ تخصیص",
        DateRangeStartControlName = "assignFromDate",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "cardType",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "patternTitle",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "customerGroup",
            DisplayName = "گروه کارت",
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
        new ColumnConfig
        {
            Key = "issueCount",
            DisplayName = "تعداد صدور",
        },
        new ColumnConfig
        {
            Key = "indicator",
            DisplayName = "اندیکاتور",
        },
        new ColumnConfig
        {
            Key = "requestTypeTitle",
            DisplayName = "نوع درخواست",
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "issueDate",
            DisplayName = "تاریخ صدور",
        },
        new ColumnConfig
        {
            Key = "assignCreatedBy",
            DisplayName = "کاربر تخصیص دهنده",
        },
        new ColumnConfig
        {
            Key = "assignCreatedOn",
            DisplayName = "تاریخ تخصیص",
        },
    };
}