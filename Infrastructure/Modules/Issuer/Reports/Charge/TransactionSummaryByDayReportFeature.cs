namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Charge;

/// <summary>
/// گزارش سرجمع تراکنش به تفکیک روز
/// </summary>
public static class TransactionSummaryByDayReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "TransactionSummaryByDay",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardGroup(),
               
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
        RequireOneOfGroup = "group",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        RequireOneOfGroup = "group",
        IsDateRange = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardGroup",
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

    private static SearchBoxConfig CreateCRDB() => new()
    {
        Key = "crdb",
        Label = "نوع واریز برداشت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "نوع واریز برداشت را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "CRDB" }
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "sumAmount",
            DisplayName = "جمع مبلغ تراکنش",
            Pipe = "price"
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
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "date"
        }
    };
}