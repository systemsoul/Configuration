namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Transaction;

/// <summary>
/// گزارش تراکنش کارت
/// </summary>
public static class CardTransactionReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardTransaction",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateFromCreateDate(),
                CreateToCreateDate(),
                CreateCardType(),
                CreateCardNo(),
                CreateTrPrCode(),
                CreateRRN(),
                CreateMTI(),
                CreateCardGroup(),
                CreateTransactionType(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromDate() => new()
    {
        Key = "fromDate",
       
        Label = "از تاریخ (روز مالی)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Operator = "gte",
        Placeholder = "از تاریخ (روز مالی)",
        RequireOneOfGroup = "BusinessDateRangeFilter",
        IsDateRange = true,
        
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        
        Label = "تا تاریخ (روز مالی)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Operator = "lte",
        Placeholder = "تا تاریخ (روز مالی)",
        RequireOneOfGroup = "BusinessDateRangeFilter",
        IsDateRange = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateFromCreateDate() => new()
    {
        Key = "fromCreateOnDate",
        
        Label = "از تاریخ (روز ایجاد)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Operator = "gte",
        Placeholder = "از تاریخ (روز ایجاد)",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToCreateDate() => new()
    {
        Key = "toCreateOnDate",
        Label = "تا تاریخ (روز ایجاد)",
        ComponentType = "date",
        UseDirectiveValue = true,
        Operator = "lte",
        Placeholder = "تا تاریخ (روز ایجاد)",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true,
        DateRangeStartControlName = "fromCreateOnDate",
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" }
    };

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "pan",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره کارت"
    };

    private static SearchBoxConfig CreateTrPrCode() => new()
    {
        Key = "trPrCode",
        Label = "نوع تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع تراکنش را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "TRANSACTION_TYPES" }
    };

    private static SearchBoxConfig CreateRRN() => new()
    {
        Key = "rrn",
        Label = "RRN",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "RRN"
    };

    private static SearchBoxConfig CreateMTI() => new()
    {
        Key = "trMTI",
        Label = "MTI",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "MTI"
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

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
            Type = "number",
        },
        new ColumnConfig
        {
            Key = "pan",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
            Type = "number"
        },
          new ColumnConfig
        {
            Key = "agencyTitle",
            DisplayName = "نمایندگی",
            
        }, new ColumnConfig
        {
            Key = "agencyId",
            Visibility = false,
            
        },
        
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "trMTI",
            DisplayName = "ماهیت",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "txnTypeTitle",
            DisplayName = "نوع تراکنش",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "responseCode",
            DisplayName = "کد پاسخ"
        },
        new ColumnConfig
        {
            Key = "respPersianTitle",
            DisplayName = "پاسخ"
        },
        new ColumnConfig
        {
            Key = "responseSuccess",
            DisplayName = "وضعیت تراکنش",
            Pipe = "success-failed"
        },
        new ColumnConfig
        {
            Key = "posCondtionTitle",
            DisplayName = "نوع پایانه"
        },
        new ColumnConfig
        {
            Key = "terminalNo",
            DisplayName = "شماره پایانه"
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت"
        },
        new ColumnConfig
        {
            Key = "serverDateTime",
            DisplayName = "زمان سرور",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "localDateTime",
            DisplayName = "زمان محلی",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "businessDate",
            DisplayName = "روز مالی",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "acquirerIIN",
            DisplayName = "IIN فرستنده"
        },
        new ColumnConfig
        {
            Key = "issuerIIN",
            DisplayName = "IIN گیرنده"
        },
        new ColumnConfig
        {
            Key = "merchantName",
            DisplayName = "پذیرنده"
        },
        new ColumnConfig
        {
            Key = "traceNo",
            DisplayName = "کد پیگیری"
        },
        new ColumnConfig
        {
            Key = "authCode",
            DisplayName = "Auth Code"
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "RRN"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "docNo",
            DisplayName = "شماره سند"
        },
        new ColumnConfig
        {
            Key = "receivedAdditionalData",
            DisplayName = "Additional Data"
        },
        new ColumnConfig
        {
            Key = "txnType",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "posCondtionCode",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "revFlag",
            Visibility = false
        }
    };
}