namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Charge;

public static class InitialRechargeTransactionCardBalanceReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "InitialRechargeTransactionCardBalance",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardNo(),
                CreateCardGroup(),
                CreateCardTypeNature(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره کارت",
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
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateCardTypeNature() => new()
    {
        Key = "cardTypeNature",
        Label = "ماهیت کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "ماهیت کارت را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPE_NATURE" }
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
            Key = "persianName",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "persianFamily",
            DisplayName = "نام خانوادگی",
        },
        new ColumnConfig
        {
            Key = "mainAccountId",
            DisplayName = "شناسه حساب",
        },
        new ColumnConfig
        {
            Key = "balanceAmount",
            DisplayName = "موجودی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "debitAmount",
            DisplayName = "بدهی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "firstChargeAmount",
            DisplayName = "مبلغ اولین شارژ",
            Pipe = "price"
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
            Key = "cardType.title",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "createdon",
            DisplayName = "تاریخ صدور",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "cardExpireDate",
            DisplayName = "تاریخ انقضا",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "sumTrAmount",
            DisplayName = "جمع مبلغ تراکنش",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "sumChargeAmount",
            DisplayName = "جمع مبلغ شارژ شده",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "transactionCount",
            DisplayName = "تعداد تراکنش",
        },
    };
}