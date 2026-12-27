namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Reports;

/// <summary>
/// گزارش تفضیلی
/// </summary>
public static class DocumentDetailReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "DocumentDetail",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateAccountNumber(),
                CreatePartyId(),
                CreateDocumentId(),
                CreateRefDocumentId(),
                CreateDocumentType(),
                CreateCRDB(),
                CreateCardType(),
                CreateCardGroup(),
                CreateRRN(),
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
        Key = "account.accountNumber",
        Label = "شماره حساب",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType="string",
        Placeholder = "شماره حساب",
    };

    private static SearchBoxConfig CreatePartyId() => new()
    {
        Key = "partyId",
        Label = "شماره مشتری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره مشتری",
    };

    private static SearchBoxConfig CreateDocumentId() => new()
    {
        Key = "documentID",
        Label = "شماره سند",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره سند",
    };

    private static SearchBoxConfig CreateRefDocumentId() => new()
    {
        Key = "refDocumentID",
        Label = "شماره سند اصلاحی",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره سند اصلاحی",
    };

    private static SearchBoxConfig CreateDocumentType() => new()
    {
        Key = "documentTypeObject.id",
        Label = "نوع سند",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع سند"
    };

    private static SearchBoxConfig CreateCRDB() => new()
    {
        Key = "crdb",
        Label = "نوع واریز برداشت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع واریز برداشت را انتخاب کنید"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع کارت"
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateRRN() => new()
    {
        Key = "rrn",
        Label = "شماره مرجع تراکنش",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره مرجع تراکنش"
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
            Key = "documentTypeObject.title",
            DisplayName = "نوع سند",
        },
        new ColumnConfig
        {
            Key = "refDocumentID",
            DisplayName = "شماره سند اصلاحی",
        },
        new ColumnConfig
        {
            Key = "documentDate",
            DisplayName = "تاریخ سند",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "account.accountName",
            DisplayName = "نام صاحب حساب",
        },
        new ColumnConfig
        {
            Key = "account.accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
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
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "documentDescription",
            DisplayName = "اطلاعات سند",
        },
        new ColumnConfig
        {
            Key = "memo",
            DisplayName = "توضیحات سند",
        },
    };
}
