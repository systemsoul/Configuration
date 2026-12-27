namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Cumulative;

public static class DepositTransactionBalanceByCardNoReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "DepositTransactionBalanceByCardNo",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardGroup(),
                CreateCardNo()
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
        Operator = "eq",
        Required = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        Operator = "eq",
        Required = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        PickerKey = "cardGroup",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "string",
        Placeholder = "شماره کارت",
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
            Key = "cardGroupId",
            DisplayName = "شناسه گروه کارت",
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
            Key = "totalDeposit",
            DisplayName = "مبلغ واریز شده(شارژ بک آفیس/وب سرویس)",
            Pipe = "price"
        },  new ColumnConfig
        {
            Key = "totalTransferAmount",
            DisplayName = "مبلغ واریز شده(انتقال به)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "totalTransaction",
            DisplayName = "جمع مبلغ تراکنش",
            Pipe = "price"
        },new ColumnConfig
        {
            Key = "totalReverseDocument",
            DisplayName = "جمع مبلغ سندهای برگشتی",
            Pipe = "price"
        },new ColumnConfig
        {
            Key = "totalFeeAmount",
            DisplayName = "جمع مبلغ کارمزد ها",
            Pipe = "price"
        },new ColumnConfig
        {
            Key = "totalTransactionBalanceFeeAmount",
            DisplayName = "جمع مبلغ کارمزد تراکنش مانده",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "balance",
            DisplayName = "مانده",
            Pipe = "price"
        },
    };
}
