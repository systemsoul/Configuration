namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Reports;

/// <summary>
/// گزارش گردش حساب
/// </summary>
public static class AccountTurnoverReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "AccountTurnover",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateAccountNumber(),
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
        Operator = "gte",
        Placeholder = "از تاریخ"
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Operator = "lte",
        Placeholder = "تا تاریخ"
    };

    private static SearchBoxConfig CreateAccountNumber() => new()
    {
        Key = "accountNumber",
        Label = "شماره حساب",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره حساب",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "documentID",
            DisplayName = "شماره سند",
        },
        new ColumnConfig
        {
            Key = "documentTypeTitle",
            DisplayName = "نوع سند",
        },
        new ColumnConfig
        {
            Key = "persianTitle",
            DisplayName = "نام صاحب حساب",
        },
        new ColumnConfig
        {
            Key = "accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "balanceAmount",
            DisplayName = "موجودی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "credit",
            DisplayName = "بستانکار",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "debit",
            DisplayName = "بدهکار",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "fullDocumentDate",
            DisplayName = "تاریخ سند",
            Pipe = "date"
        },
    };
}
