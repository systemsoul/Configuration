namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Transaction;

/// <summary>
/// گزارش تراکنش کارت - کل
/// </summary>
public static class CardTXNReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardTXN",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardGroup(),
                CreateCardPattern(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPatternId",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "cardPattern"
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
            Key = "terminalNo",
            DisplayName = "شماره پایانه"
        },
        new ColumnConfig
        {
            Key = "merchantNumber",
            DisplayName = "شماره پذیرنده"
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "RRN"
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "traceNo",
            DisplayName = "کد پیگیری"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ ورودی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "trAmount",
            DisplayName = "مبلغ خروجی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "responseCode",
            DisplayName = "کد پاسخ"
        },
        new ColumnConfig
        {
            Key = "trPrCode",
            DisplayName = "کد پردازش"
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "datetime"
        },
    };
}