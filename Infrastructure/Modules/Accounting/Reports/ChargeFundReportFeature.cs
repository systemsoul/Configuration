namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Reports;

public static class ChargeFundReportFeature
{
     public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Accounting:ChargeFundReport",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateFundName(),
                CreateDocumentId()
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
        Placeholder = "از تاریخ"
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateFundName() => new()
    {
        Key = "fund.title",
        Label = "نام صندوق",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };private static SearchBoxConfig CreateDocumentId() => new()
    {
        Key = "document.id",
        Label = "شماره سند",
        ComponentType = "number",
        UseDirectiveValue = false,
        FilterType = "number",
        Operator = "eq",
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
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "accountBalanceAmount",
            DisplayName = "مبلغ موجودی حساب",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "accountDebit",
            DisplayName = "مبلغ بدهی حساب",
            Pipe = "price"
        },new ColumnConfig
        {
            Key = "description",
            DisplayName = "توضیحات سند",
            
        },new ColumnConfig
        {
            Key = "memo",
            DisplayName = "شرح سند",
            
        },new ColumnConfig
        {
            Key = "currencyCode",
            DisplayName = "واحد ارزی",
            
        },
        new ColumnConfig
        {
            Key = "refDocumentID",
            DisplayName = "شماره مرجع سند",
            
        }
        ,new ColumnConfig
        {
            Key = "currency",
            Visibility = false,
            
        },
    };
}