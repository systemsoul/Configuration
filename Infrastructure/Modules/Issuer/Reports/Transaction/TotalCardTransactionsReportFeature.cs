namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Transaction;

/// <summary>
/// گزارش سرجمع تراکنش های کارت
/// </summary>
public static class TotalCardTransactionsReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "TotalCardTransactions",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardNo(),
                CreateParentCardNo(),
                CreateCardGroup(),
                CreateCardType(),
                CreateCardPattern(),
                CreateAgency()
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
        Placeholder = "تا تاریخ",
        DateRangeStartControlName = "fromDate",
        
    };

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

    private static SearchBoxConfig CreateParentCardNo() => new()
    {
        Key = "parentCardNo",
        Label = "شماره کارت مادر",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره کارت مادر",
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

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPatternId",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        PickerKey = "cardPattern",
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
       PickerKey = "agency",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "parentCardNo",
            DisplayName = "شماره کارت مادر",
        },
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
            Key = "cardPatternTitle",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "agencyTitle",
            DisplayName = "نمایندگی",
        },
        new ColumnConfig
        {
            Key = "sumTrAmount",
            DisplayName = "جمع مبلغ تراکنش",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "transactionCount",
            DisplayName = "تعداد تراکنش",
        },
    };
}