namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class VirtualMerchantTxnReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:VirtualMerchant:TxnReport",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromCreatedOnDate(),
                CreateToCreatedOnDate(),
                CreatePosConditionCode(),
                CreateTerminalNumber(),
                CreatePrCodeType(),
                CreateCardNo(),
                CreateTraceNo(),
                CreateRRN(),
                CreateResponseCode(),
                CreateTRMTI(),
                
                
            },
            ColumnConfigs = Columns()
        };
    }

 
    // private static SearchBoxConfig CreateFromDate() => new()
    // {
    //     Key = "fromDate",
    //     ControlName = "fromDate",
    //     Label = "از تاریخ",
    //     ComponentType = "date",
    //     UseDirectiveValue = false,
    //     Placeholder = "از تاریخ",
    //      IsDateRange = true,
    //     Required = true
    // };
    //
    // private static SearchBoxConfig CreateToDate() => new()
    // {
    //     Key = "toDate",
    //     ControlName = "toDate",
    //     Label = "تا تاریخ",
    //     ComponentType = "date",
    //     UseDirectiveValue = false,
    //     Placeholder = "تا تاریخ",
    //      IsDateRange = true,
    //     Required = true
    // };
    
    private static SearchBoxConfig CreateFromCreatedOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "fromCreatedOnDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        FilterType = "DateTime",
        IsDateRange = true,
        RequireOneOfGroup = "Date"
        
    };

    private static SearchBoxConfig CreateToCreatedOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "toCreatedOnDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        FilterType = "DateTime",
        IsDateRange = true,
        RequireOneOfGroup = "Date"
      
    };
    
    private static SearchBoxConfig CreatePosConditionCode() => new()
    {
        Key = "posConditionTitle",
        Label = "نوع پایانه",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };
    private static SearchBoxConfig CreateTerminalNumber() => new()
    {
        Key = "terminalNumber",
        Label = "شماره پایانه",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
    };
    private static SearchBoxConfig CreatePrCodeType() => new()
    {
        Key = "txnType",
        Label = "نوع تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };
    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "pan",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "شماره کارت",
    };

    

    private static SearchBoxConfig CreateTraceNo() => new()
    {
        Key = "traceNo",
        Label = "کد رهگیری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };
    private static SearchBoxConfig CreateRRN() => new()
    {
        Key = "rrn",
        Label = "شماره مرجع تراکنش",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };   private static SearchBoxConfig CreateResponseCode() => new()
    {
        Key = "responseCode",
        Label = "کد پاسخ",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };
    private static SearchBoxConfig CreateTRMTI() => new()
    {
        Key = "trMTI",
        Label = "وضعیت تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "trMTI",
            DisplayName = "ماهیت",
        },
        new ColumnConfig
        {
            Key = "posConditionTitle",
            DisplayName = "نوع پایانه",
        },new ColumnConfig
        {
            Key = "posCondition",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "token",
            DisplayName = "Token",
        },
        new ColumnConfig
        {
            Key = "addData1",
            DisplayName = "OrderID",
        },
        new ColumnConfig
        {
            Key = "terminalNumber",
            DisplayName = "َشماره پایانه",
        },
        new ColumnConfig
        {
            Key = "traceNo",
            DisplayName = "رهگیری 1",
        },
        new ColumnConfig
        {
            Key = "localDatetime",
            DisplayName = "زمان محلی",
        },
        new ColumnConfig
        {
            Key = "trAmount",
            DisplayName = "مبلغ",
        },
        new ColumnConfig
        {
            Key = "responseCode",
            DisplayName = "پاسخ",
        }, new ColumnConfig
        {
            Key = "isVerified",
            DisplayName = "تایید شده",
            Pipe = "yes-no"
        }, new ColumnConfig
        {
            Key = "isReversed",
            DisplayName = "برگشت خورده",
            Pipe = "yes-no"
        }, new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "شماره مرجع",
        },new ColumnConfig
        {
            Key = "ipAddress",
            DisplayName = "IP",
        },new ColumnConfig
        {
            Key = "customerAddress",
            DisplayName = "ClientIP",
        },new ColumnConfig
        {
            Key = "pan",
            DisplayName = "کارت",
        },new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
        },
    };
}