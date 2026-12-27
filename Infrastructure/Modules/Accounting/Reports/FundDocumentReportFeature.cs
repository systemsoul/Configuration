namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Reports;

/// <summary>
/// گزارش اسناد صندوق
/// </summary>
public static class FundDocumentReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "FundDocument",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateFundName(),
                CreateDocumentId(),
                CreateDocumentType(),
                CreateCRDB()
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
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ"
    };

    private static SearchBoxConfig CreateFundName() => new()
    {
        Key = "fund.id",
        Label = "نام صندوق",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نام صندوق",
    };

    private static SearchBoxConfig CreateDocumentId() => new()
    {
        Key = "document.id",
        Label = "شماره سند",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره سند",
    };

    private static SearchBoxConfig CreateDocumentType() => new()
    {
        Key = "documentType.id",
        Label = "نوع سند",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع سند",
    };

    private static SearchBoxConfig CreateCRDB() => new()
    {
        Key = "crdb",
        Label = "نوع واریز برداشت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع واریز برداشت را انتخاب کنید",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "fundId",
            DisplayName = "شناسه صندوق",
        },
        new ColumnConfig
        {
            Key = "fund.title",
            DisplayName = "نام صندوق",
        },
        new ColumnConfig
        {
            Key = "document.id",
            DisplayName = "شناسه سند",
        },
        new ColumnConfig
        {
            Key = "documentDate",
            DisplayName = "تاریخ سند",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "documentTitle",
            DisplayName = "عنوان سند",
        },
        new ColumnConfig
        {
            Key = "docAmount",
            DisplayName = "مبلغ سند",
            Pipe = "price",
            Direction = "ltr",
        },
        new ColumnConfig
        {
            Key = "accountBalanceAmount",
            DisplayName = "مبلغ موجودی حساب",
        },
        new ColumnConfig
        {
            Key = "accountDebit",
            DisplayName = "مبلغ بدهی حساب",
        },
        new ColumnConfig
        {
            Key = "crdbTitle",
            DisplayName = "عنوان واریز/برداشت",
        },
        new ColumnConfig
        {
            Key = "description",
            DisplayName = "توضیحات سند",
        },
        new ColumnConfig
        {
            Key = "memo",
            DisplayName = "شرح سند",
        },
        new ColumnConfig
        {
            Key = "currencyCode",
            DisplayName = "واحد ارزی",
        },
        new ColumnConfig
        {
            Key = "refDocumentID",
            DisplayName = "شماره مرجع سند",
        },
    };
}