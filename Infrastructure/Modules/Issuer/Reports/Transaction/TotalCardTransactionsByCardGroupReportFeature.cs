namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Transaction;

/// <summary>
/// گزارش سرجمع تراکنش به تفکیک گروه کارت
/// </summary>
public static class TotalCardTransactionsByCardGroupReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "TotalCardTransactionsByCardGroup",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromBusinessDate(),
                CreateToBusinessDate(),
                CreateFromCreatedOnDate(),
                CreateToCreatedOnDate(),
                CreateCardGroup(),
                CreateSegment(),
                CreateTransactionType(),
                CreateMTI(),
                CreateCardNo(),
               
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromBusinessDate() => new()
    {
        Key = "fromDate",
        Label = "از تاریخ (روز مالی)",
        ComponentType = "date",
        UseDirectiveValue = true,
        RequireOneOfGroup = "BusinessDateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToBusinessDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ (روز مالی)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        RequireOneOfGroup = "BusinessDateRangeFilter",
        IsDateRange = true,
        DateRangeStartControlName = "fromDate",
    };
    
    private static SearchBoxConfig CreateFromCreatedOnDate() => new()
    {
        Key = "fromCreateOnDate",
        Label = "از تاریخ (روز ایجاد)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "از تاریخ",
        RequireOneOfGroup = "CreatedOnDateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToCreatedOnDate() => new()
    {
        Key = "toCreateOnDate",
        Label = "تا تاریخ (روز ایجاد)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        RequireOneOfGroup = "CreatedOnDateRangeFilter",
        IsDateRange = true,
        DateRangeStartControlName = "fromCreateOnDate",
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateTransactionType() => new()
    {
        Key = "type",
        Label = "وضعیت تراکنش",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "وضعیت تراکنش را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "TXN_RESPONSE_TYPES" }
    };

    private static SearchBoxConfig CreateMTI() => new()
    {
        Key = "trMTI",
        Label = "تراکنش MTI",
        ComponentType = "number",
        UseDirectiveValue = true,
        Operator = "eq",
    };
    
    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        FilterType = "string",
        Operator = "eq",
        Placeholder = "شماره کارت"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segmentId",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS" }
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "sumAmount",
            DisplayName = "جمع مبلغ تراکنش",
            Pipe = "price",
        },
        new ColumnConfig
        {
            Key = "countTransaction",
            DisplayName = "تعداد تراکنش",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت",
        },
    };
}